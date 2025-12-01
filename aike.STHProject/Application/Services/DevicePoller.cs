using DataConverter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using aike.STHProject.Core.Models;
using aike.STHProject.Core.Enums;
using aike.STHProject.Core.Interface;
using System.Diagnostics;
using aike.STHProject.Shared;


namespace aike.STHProject.Application.Services
{
    /// <summary>
    /// 读设备数据轮询器，并放入队列
    /// </summary>
    public class DevicePoller : IDevicePoller
    {
        /// <summary>
        /// 初始化轮询器
        /// </summary>
        /// <param name="service"></param>
        public DevicePoller(IDeviceService deviceservice, ILogger logger, ITagManager tagManager, IRegisterMap registerMap)
        {
            Logger = logger;
            DeviceService = deviceservice;
            TagManager = tagManager;
            RegisterMap = registerMap;
        }

        private IRegisterMap RegisterMap { get; }
        private ITagManager TagManager { get; }
        private ILogger Logger { get; }
        private IDeviceService DeviceService { get; }
        private List<CancellationTokenSource> PollerCTSs { get; } = new List<CancellationTokenSource>();
        private List<Task> PollerTasks { get; } = new List<Task>();
        private object Lock { get; } = new object();

        //改成 null，StartAsync 里再 new
        private Channel<bool[]> CoilChannel { get; set; }
        private Channel<bool[]> InputChannel { get; set; }
        private Channel<ushort[]> InputRegisterChannel { get; set; }
        private Channel<ushort[]> HoldingRegisterChannel { get; set; }

        /// <summary>
        /// 轮询器运行状态
        /// </summary>
        public bool IsPollering => _lifePhase == (int)PollerLifePhase.Running;

        private volatile int _lifePhase = (int)PollerLifePhase.Idle;
        public PollerLifePhase LifePhase => (PollerLifePhase)_lifePhase;
        private byte SlaveAddress => ConfigService.RootConfig.SerialPortConfig.SlaveAddress;

        Coil Coil => ConfigService.RootConfig.PollerHostConfig.Coil;
        Input Input => ConfigService.RootConfig.PollerHostConfig.Input;
        HoldingRegister HoldingRegister => ConfigService.RootConfig.PollerHostConfig.HoldingRegister;
        InputRegister InputRegister => ConfigService.RootConfig.PollerHostConfig.InputRegister;

        private long _coilReadCount = 0;
        private long _inputReadCount = 0;
        private long _holdingRegisterReadCount = 0;
        private long _inputRegisterReadCount = 0;

        private long _coilErrorCount = 0;
        private long _inputErrorCount = 0;
        private long _holdingRegisterErrorCount = 0;
        private long _inputRegisterErrorCount = 0;

        private long _coilReadSlowCount = 0;
        private long _inputReadSlowCount = 0;
        private long _holdingRegisterReadSlowCount = 0;
        private long _inputRegisterReadSlowCount = 0;

        private long _coilTotalReadTimeMS = 0;
        private long _inputTotalReadTimeMS = 0;
        private long _holdingRegisterTotalReadTimeMS = 0;
        private long _inputRegisterTotalReadTimeMS = 0;

        private long _coilReadTimeMS = 0;
        private long _inputReadTImeMS = 0;
        private long _holdingRegisterReadTimeMS = 0;
        private long _inputRegisterReadTimeMS = 0;

        public event Action<PollerStatatics> PollerStataticsUpdated;

        /// <summary>
        /// 启动轮询器
        /// </summary>
        /// <returns></returns>
        public void StartAsync()
        {
            // 非空闲，直接丢弃
            if (Interlocked.CompareExchange(ref _lifePhase, (int)PollerLifePhase.Starting, (int)PollerLifePhase.Idle) != (int)PollerLifePhase.Idle) return;

            //点火即走
            _ = Task.Run(async () =>
            {
                try
                {
                    //先等旧任务完全归零（保险闸）
                    while (true)
                    {
                        lock (Lock)
                            if (PollerTasks.Count == 0) break;
                        await Task.Delay(20);

                    }
                    //每次启动全新 Channel
                    lock (Lock)
                    {
                        CoilChannel = Channel.CreateUnbounded<bool[]>();
                        InputChannel = Channel.CreateUnbounded<bool[]>();
                        HoldingRegisterChannel = Channel.CreateUnbounded<ushort[]>();
                        InputRegisterChannel = Channel.CreateUnbounded<ushort[]>();

                    }
                    // 启动四个子系统
                    await Task.WhenAll(StartCoilsAsync(), StartInputsAsync(), StartHoldingRegistersAsync(), StartInputRegistersAsync());

                }
                catch (OperationCanceledException)
                {
                    Logger.Info(LogType.Poller, "轮询已正常停止");
                }
                catch (Exception ex)
                {

                    Logger.Error(LogType.Poller, $"轮询异常退出：{ex}");
                }
                finally
                {
                    // 无论成功还是异常，都把相位归位
                    Interlocked.Exchange(ref _lifePhase, (int)PollerLifePhase.Idle);
                }
            });

            //正式切换到“运行”
            Interlocked.Exchange(ref _lifePhase, (int)PollerLifePhase.Running);


        }



        /// <summary>
        /// 启动线圈读任务
        /// </summary>
        /// <returns></returns>
        public Task StartCoilsAsync()
        {
            var cts = new CancellationTokenSource();
            lock (Lock) PollerCTSs.Add(cts);

            Logger.Info(LogType.Coil, "Coil轮询已启动！");

            var produceTask = Task.Run(() => ProduceCoilsAsync(cts.Token));
            var consumeTask = Task.Run(() => ConsumeCoilsAsync(cts.Token));
            lock (Lock) { PollerTasks.AddRange(new[] { produceTask, consumeTask }); }
            return Task.WhenAll(produceTask, consumeTask);

        }

        /// <summary>
        /// 启动输入线圈读任务
        /// </summary>
        /// <returns></returns>
        public Task StartInputsAsync()
        {
            var cts = new CancellationTokenSource();
            lock (Lock) PollerCTSs.Add(cts);

            Logger.Info(LogType.Input, "Input轮询已启动");

            var produceTask = Task.Run(() => ProduceInputsAsync(cts.Token));
            var consumeTask = Task.Run(() => ConsumeInputsAsync(cts.Token));
            lock (Lock) { PollerTasks.AddRange(new[] { produceTask, consumeTask }); }
            return Task.WhenAll(produceTask, consumeTask);
        }

        /// <summary>
        /// 启动保持寄存器读任务
        /// </summary>
        /// <returns></returns>
        public Task StartHoldingRegistersAsync()
        {
            var cts = new CancellationTokenSource();
            lock (Lock) PollerCTSs.Add(cts);

            Logger.Info(LogType.HoldingRegister, "HoldingRegister轮询已启动！");


            var produceTask = Task.Run(() => ProduceHoldingRegistersAsync(cts.Token));
            var consumeTask = Task.Run(() => ConsumeHoldingRegistersAsync(cts.Token));
            lock (Lock) { PollerTasks.AddRange(new[] { produceTask, consumeTask }); }

            return Task.WhenAll(produceTask, consumeTask);
        }

        /// <summary>
        /// 启动输入寄存器读任务
        /// </summary>
        /// <returns></returns>
        public Task StartInputRegistersAsync()
        {
            var cts = new CancellationTokenSource();
            lock (Lock) PollerCTSs.Add(cts);

            Logger.Info(LogType.InputRegister, "InputRegister轮询已启动！");


            var produceTask = Task.Run(() => ProduceInputRegistersAsync(cts.Token));
            var consumeTask = Task.Run(() => ConsumeInputRegistersAsync(cts.Token));
            lock (Lock) { PollerTasks.AddRange(new[] { produceTask, consumeTask }); }

            return Task.WhenAll(produceTask, consumeTask);
        }

        /// <summary>
        /// 停止轮询
        /// </summary>
        /// <returns></returns>
        public async Task StopAsync()
        {
            // 非运行态，直接丢弃
            if (Interlocked.CompareExchange(ref _lifePhase, (int)PollerLifePhase.Stopping, (int)PollerLifePhase.Running) != (int)PollerLifePhase.Running) return;
            try
            {
                // 1. 先取消所有令牌（停止生产者）
                lock (Lock) foreach (var cts in PollerCTSs) cts.Cancel();
                Logger.Debug(LogType.Poller, "已发送取消信号，等待生产者停止...");
                await Task.Delay(100).ConfigureAwait(false);

                // 2. 安全关闭 Channel（先标记完成，再处理异常）
                SafeCompleteChannel(CoilChannel);
                SafeCompleteChannel(InputChannel);
                SafeCompleteChannel(HoldingRegisterChannel);
                SafeCompleteChannel(InputRegisterChannel);

                // 3. 等所有任务干净退出（带超时）
                Task[] tasks;
                lock (Lock) tasks = PollerTasks.ToArray();
                if (tasks.Length > 0)
                {
                    var timeoutTask = Task.Delay(TimeSpan.FromSeconds(2));
                    var completeTask = await Task.WhenAny(Task.WhenAll(tasks), timeoutTask).ConfigureAwait(false);
                    if (completeTask == timeoutTask)
                        Logger.Warning(LogType.Poller, "停止轮询超时，强制清理！");
                }

            }
            catch (Exception ex)
            {

                Logger.Error(LogType.Poller, $"停止轮询时发生异常：{ex.Message}");
            }
            finally
            {
                //4. 清理资源
                CleanResourses();

                //5.回归空闲
                Interlocked.Exchange(ref _lifePhase, (int)PollerLifePhase.Idle);
            }



        }

        private void CleanResourses()
        {
            //清理资源
            lock (Lock)
            {
                foreach (var cts in PollerCTSs) cts.Dispose();//统一释放
                PollerCTSs.Clear();
                PollerTasks.Clear();

                //清理Channel引用
                CoilChannel = null;
                InputChannel = null;
                HoldingRegisterChannel = null;
                InputRegisterChannel = null;
            }
        }

        private void SafeCompleteChannel<T>(Channel<T> channel)
        {
            try
            {
                if (channel != null && !channel.Reader.Completion.IsCanceled)
                {
                    channel?.Writer?.TryComplete();
                    Logger.Debug(LogType.Poller, $"{nameof(channel)} Channel已安全关闭！");
                }
            }
            catch (Exception ex)
            {

                Logger.Warning(LogType.Poller, $"关闭{nameof(channel)} Channel 时发生异常：{ex.Message}");
            }
        }

        /// <summary>
        /// 释放轮询
        /// </summary>
        /// <returns></returns>
        //public async ValueTask DisposeAsync() => await StopAsync();


        /// <summary>
        /// 生产者-循环读取设备输出线圈状态并写入管道
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        private async Task ProduceCoilsAsync(CancellationToken token)
        {
            while (DeviceService.IsConnected && !token.IsCancellationRequested && !CoilChannel.Reader.Completion.IsCompleted)//两个条件同时满足才继续下一轮
            {
                try
                {
                    if (!DeviceService.IsConnected || CoilChannel.Reader.Completion.IsCompleted) break;
                    var stopwatch = Stopwatch.StartNew();
                    //读取设备状态
                    var result = await DeviceService.ReadCoilsAsync(SlaveAddress, Coil.StartAddress, Coil.Length).ConfigureAwait(false);
                    stopwatch.Stop();
                    _coilReadTimeMS = stopwatch.ElapsedMilliseconds;
                    Interlocked.Increment(ref _coilReadCount);
                    Interlocked.Add(ref _coilTotalReadTimeMS, _coilReadTimeMS);

                    if (!result.IsSuccess)
                    {
                        Interlocked.Increment(ref _coilErrorCount);
                        Logger.Error(LogType.Coil, result.Message);

                        continue;//跳过本次循环,继续下一轮
                    }

                    if (_coilReadTimeMS > Coil.Interval)
                    {
                        Interlocked.Increment(ref _coilReadSlowCount);
                        Logger.Warning(LogType.Coil, $"Coil读取缓慢：{_coilReadTimeMS}ms");
                    }


                    await CoilChannel.Writer.WriteAsync(result.Data, token);
                }
                catch (OperationCanceledException) when (token.IsCancellationRequested)
                {
                    //Logger.Info(LogType.Coil, "Coil生产者通道已取消令牌，生产者已退出！");
                    break;//正常取消
                }

                catch (Exception ex)
                {
                    Interlocked.Increment(ref _coilErrorCount);
                    Logger.Error(LogType.Coil, ex.Message);

                }
                finally
                {

                }
                await Task.Delay(Coil.Interval, token).ConfigureAwait(false);

                PollerStataticsUpdated?.Invoke(GetStatatics());
            }

            CoilChannel?.Writer.TryComplete();

        }

        /// <summary>
        /// 消费者-循环读取线圈数据
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        private async Task ConsumeCoilsAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    var coils = await CoilChannel.Reader.ReadAsync(token).ConfigureAwait(false);
                    //Logger.Info(LogType.Coil, "Coil:" + StringLib.ToString(coils, "TRUE", "FALSE"));
                    foreach (var block in RegisterMap.Blocks)
                    {
                        if (block.StartAddress != 00001) continue;

                        int offset = block.StartAddress - 00001;// 基地址
                        foreach (var map in block.Maps)
                        {
                            int index = map.RegisterAddress - 00001 - offset;
                            if (index < 0 || index >= coils.Length)
                            {
                                Logger.Warning(LogType.HoldingRegister, $"地址越界，跳过处理：{map.RegisterAddress}");
                                continue;
                            }
                            map.RecordTime = DateTime.Now;
                            map.RawValue = coils[index];
                            object engineeringValue = ConvertRaw(map.DataType, coils[index], map.Coefficient);
                            if (engineeringValue != null)
                                map.EngineeringValue = engineeringValue;
                            TagManager.SetTagValue(map.TagName, engineeringValue, coils[index]);

                        }

                    }

                }
                catch (OperationCanceledException) when (token.IsCancellationRequested)
                {
                    Logger.Info(LogType.Coil, "Coil消费者通道已取消令牌，消费者已退出！");
                    break;
                }
                catch (ChannelClosedException)
                {
                    //Logger.Info(LogType.Coil, "Coil消费者通道已关闭，消费者已退出！");
                    break;
                }
                catch (Exception ex)
                {
                    Logger.Error(LogType.Coil, $"消费者异常：{ex.GetType().Name} - {ex.Message}");
                    continue;// 想自动重启就这里 continue
                }
            }
        }

        /// <summary>
        /// 生产者-循环读取输入线圈状态并写入管道
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task ProduceInputsAsync(CancellationToken token)
        {
            while (DeviceService.IsConnected && !token.IsCancellationRequested)
            {
                try
                {
                    var stopwatch = System.Diagnostics.Stopwatch.StartNew();
                    //读取设备状态
                    var result = await DeviceService.ReadInputsAsync(SlaveAddress, Input.StartAddress, Input.Length).ConfigureAwait(false);
                    stopwatch.Stop();
                    _inputReadTImeMS = stopwatch.ElapsedMilliseconds;
                    Interlocked.Increment(ref _inputReadCount);
                    Interlocked.Add(ref _inputTotalReadTimeMS, _inputReadTImeMS);

                    if (!result.IsSuccess)
                    {
                        Interlocked.Increment(ref _inputErrorCount);
                        Logger.Error(LogType.Input, result.Message);
                        continue;
                    }

                    if (_inputReadTImeMS > Input.Interval)
                    {
                        Interlocked.Increment(ref _inputReadSlowCount);
                        Logger.Warning(LogType.Coil, $"Input读取缓慢：{_inputReadTImeMS}ms");
                    }
                    await InputChannel.Writer.WriteAsync(result.Data, token);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Interlocked.Increment(ref _inputErrorCount);
                    Logger.Error(LogType.Input, ex.Message);
                }

                await Task.Delay(Input.Interval, token).ConfigureAwait(false);
                PollerStataticsUpdated?.Invoke(GetStatatics());
            }
            InputChannel?.Writer.TryComplete();
        }

        /// <summary>
        /// 消费者-循环读取输入线圈数据
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        private async Task ConsumeInputsAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    var input = await InputChannel.Reader.ReadAsync(token).ConfigureAwait(false);
                    //Logger.Info(LogType.Input, "Input:" + StringLib.ToString(input, "TRUE", "FALSE"));
                    foreach (var block in RegisterMap.Blocks)
                    {
                        if (block.StartAddress != 10001) continue;

                        int offset = block.StartAddress - 10001;// 基地址
                        foreach (var map in block.Maps)
                        {
                            int index = map.RegisterAddress - 10001 - offset;
                            if (index < 0 || index >= input.Length)
                            {
                                Logger.Warning(LogType.HoldingRegister, $"地址越界，跳过处理：{map.RegisterAddress}");
                                continue;
                            }
                            map.RecordTime = DateTime.Now;
                            map.RawValue = input[index];
                            object engineeringValue = ConvertRaw(map.DataType, input[index], map.Coefficient);
                            if (engineeringValue != null)
                                map.EngineeringValue = engineeringValue;
                            TagManager.SetTagValue(map.TagName, engineeringValue, input[index]);

                        }

                    }

                }
                catch (OperationCanceledException) when (token.IsCancellationRequested)
                {
                    Logger.Info(LogType.Input, "Input消费者通道已取消令牌，消费者已退出！");
                    break;
                }
                catch (ChannelClosedException)
                {

                    break;
                }
                catch (Exception ex)
                {
                    Logger.Error(LogType.Input, $"消费者异常：{ex.GetType().Name} - {ex.Message}");
                    continue;// 想自动重启就这里 continue
                }
            }
        }

        /// <summary>
        /// 生产者-读取输入寄存器数据
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        private async Task ProduceInputRegistersAsync(CancellationToken token)
        {

            while (!token.IsCancellationRequested & DeviceService.IsConnected)
            {
                try
                {
                    var stopwatch = System.Diagnostics.Stopwatch.StartNew();
                    var result = await DeviceService.ReadInputRegistersAsync(SlaveAddress, InputRegister.StartAddress, InputRegister.Length);
                    stopwatch.Stop();
                    _inputRegisterReadTimeMS = stopwatch.ElapsedMilliseconds;
                    Interlocked.Increment(ref _inputRegisterReadCount);
                    Interlocked.Add(ref _inputRegisterTotalReadTimeMS, _inputRegisterReadTimeMS);

                    if (!result.IsSuccess)
                    {
                        Interlocked.Increment(ref _inputRegisterErrorCount);
                        Logger.Error(LogType.InputRegister, result.Message);
                        continue;
                    }
                    var data = BinaryConvert.ReadUInt16Array(result.Data);
                    if (_inputRegisterReadTimeMS > InputRegister.Interval)
                    {
                        Interlocked.Increment(ref _inputRegisterReadSlowCount);
                        Logger.Warning(LogType.Coil, $"InputRegister读取缓慢：{_inputRegisterReadTimeMS}ms");
                    }

                    await InputRegisterChannel.Writer.WriteAsync(data, token);
                }
                catch (OperationCanceledException)
                {
                    //任务取消时会抛出此异常，可以忽略
                    break;// 正常退出
                }
                catch (Exception ex)
                {
                    Logger.Error(LogType.InputRegister, ex.Message);
                    //continue;// 记录后继续下一轮
                }
                await Task.Delay(InputRegister.Interval, token); //每秒读取一次

                PollerStataticsUpdated?.Invoke(GetStatatics());
            }

            InputRegisterChannel?.Writer.Complete();
        }

        /// <summary>
        /// 消费者-消费输入寄存器数据
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        private async Task ConsumeInputRegistersAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    var data = await InputRegisterChannel.Reader.ReadAsync(token);
                    var scale = new AIScale(0, 32767, 0, 100);
                    var scaledValue = scale.ScaleValue(data[1]);

                    foreach (var block in RegisterMap.Blocks)
                    {
                        if (block.StartAddress != 30001) continue;

                        int offset = block.StartAddress - 30001;// 基地址
                        foreach (var map in block.Maps)
                        {
                            int index = map.RegisterAddress - 30001 - offset;
                            if (index < 0 || index >= data.Length)
                            {
                                Logger.Warning(LogType.HoldingRegister, $"地址越界，跳过处理：{map.RegisterAddress}");
                                continue;
                            }
                            map.RecordTime = DateTime.Now;
                            map.RawValue = data[index];
                            object engineeringValue = ConvertRaw(map.DataType, data[index], map.Coefficient);
                            if (engineeringValue != null)
                                map.EngineeringValue = engineeringValue;
                            TagManager.SetTagValue(map.TagName, engineeringValue, data[index]);


                        }

                    }
                }
                catch (OperationCanceledException) when (token.IsCancellationRequested)
                {
                    Logger.Info(LogType.InputRegister, "InputRegister消费者通道已取消令牌，消费者已退出！");
                    break;
                }
                catch (ChannelClosedException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Logger.Error(LogType.InputRegister, $"消费者异常：{ex.GetType().Name} - {ex.Message}");
                    continue;// 想自动重启就这里 continue
                }
            }
        }

        /// <summary>
        /// 生产者-读取保持寄存器数据
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        private async Task ProduceHoldingRegistersAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    var stopwatch = System.Diagnostics.Stopwatch.StartNew();
                    var result = await DeviceService.ReadHoldingRegistersAsync(SlaveAddress, HoldingRegister.StartAddress, HoldingRegister.Length);
                    stopwatch.Stop();
                    _holdingRegisterReadTimeMS = stopwatch.ElapsedMilliseconds;
                    Interlocked.Increment(ref _holdingRegisterReadCount);
                    Interlocked.Add(ref _holdingRegisterTotalReadTimeMS, _holdingRegisterReadTimeMS);

                    if (!result.IsSuccess)
                    {
                        Interlocked.Increment(ref _holdingRegisterErrorCount);
                        Logger.Error(LogType.HoldingRegister, result.Message);
                        continue;
                    }
                    ushort[] data = BinaryConvert.ReadUInt16Array(result.Data);
                    if (_holdingRegisterReadTimeMS > HoldingRegister.Interval)
                    {
                        Interlocked.Increment(ref _holdingRegisterReadSlowCount);
                        Logger.Warning(LogType.Coil, $"HoldingRegister读取缓慢：{_holdingRegisterReadTimeMS}ms");
                    }

                    await HoldingRegisterChannel.Writer.WriteAsync(data, token);
                }
                catch (OperationCanceledException)
                {
                    //任务取消时会抛出此异常，可以忽略
                    break;
                }
                catch (Exception ex)
                {
                    Logger.Error(LogType.HoldingRegister, ex.Message);
                }


                await Task.Delay(HoldingRegister.Interval, token); //每秒读取一次

                PollerStataticsUpdated?.Invoke(GetStatatics());
            }
            HoldingRegisterChannel?.Writer.Complete();
        }

        /// <summary>
        /// 消费者-消费保持寄存器数据
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        private async Task ConsumeHoldingRegistersAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    var data = await HoldingRegisterChannel.Reader.ReadAsync(token);

                    foreach (var block in RegisterMap.Blocks)
                    {
                        if (block.StartAddress != 40001) continue;

                        int offset = block.StartAddress - 40001;// 基地址
                        foreach (var map in block.Maps)
                        {
                            int index = map.RegisterAddress - 40001 - offset;
                            if (index < 0 || index >= data.Length)
                            {
                                Logger.Warning(LogType.HoldingRegister, $"地址越界，跳过处理：{map.RegisterAddress}");
                                continue;
                            }
                            map.RecordTime = DateTime.Now;
                            map.RawValue = data[index];
                            object engineeringValue = ConvertRaw(map.DataType, data[index], map.Coefficient);
                            if (engineeringValue != null)
                                map.EngineeringValue = engineeringValue;
                            TagManager.SetTagValue(map.TagName, engineeringValue, data[index]);

                        }

                    }

                }
                catch (OperationCanceledException) when (token.IsCancellationRequested)
                {
                    Logger.Info(LogType.HoldingRegister, "HoldingRegister消费者通道已取消令牌，消费者已退出！");
                    break;
                }
                catch (ChannelClosedException)
                {

                    break;
                }
                catch (Exception ex)
                {
                    Logger.Error(LogType.HoldingRegister, $"消费者异常：{ex.GetType().Name} - {ex.Message}");
                    continue;// 想自动重启就这里 continue
                }

            }
        }

        /// <summary>
        /// 数据转换
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="raw"></param>
        /// <param name="scale"></param>
        /// <returns></returns>
        private object ConvertRaw(string dataType, object raw, double scale)
        {
            switch (dataType)
            {
                case "UINT16": return raw;
                case "Float": return Convert.ToDouble(raw) * scale;
                case "Bool": return raw;
                default: return raw;
            }
        }

        /// <summary>
        /// 通用生产者：循环读取设备数据并写入指定通道
        /// </summary>
        /// <typeparam name="T">数据类型：bool[] / ushort[]</typeparam>
        /// <param name="channel">目标 Channel</param>
        /// <param name="readAsync">如何读取设备数据</param>
        /// <param name="interval">轮询间隔</param>
        /// <param name="token">取消令牌</param>
        private async Task ProduceAsync<T>(
            Channel<T> channel,
            Func<Task<ResultHelper<T>>> readAsync,
            int interval,
            CancellationToken token)
        {
            while (DeviceService.IsConnected && !token.IsCancellationRequested)
            {
                try
                {
                    var result = await readAsync().ConfigureAwait(false);
                    if (!result.IsSuccess)
                    {
                        Logger.Error((LogType)Enum.Parse(typeof(T), typeof(T).Name), result.Message);
                        continue;
                    }
                    await channel.Writer.WriteAsync(result.Data, token);
                }
                catch (OperationCanceledException) { break; }
                catch (Exception ex) { Logger.Error((LogType)Enum.Parse(typeof(T), typeof(T).Name), ex.Message); }

                await Task.Delay(interval, token);
            }
            channel.Writer.TryComplete();
        }

        /// <summary>
        /// 通用消费者：循环从通道拿数据并调用处理逻辑
        /// </summary>
        private async Task ConsumeAsync<T>(
            Channel<T> channel,
            Action<T> handle,
            CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    // 显式 ReadAsync + await
                    var data = await channel.Reader.ReadAsync(token).ConfigureAwait(false);
                    handle(data);
                }
                catch (OperationCanceledException) { break; }
                catch (ChannelClosedException) { break; }   // 生产者写完，正常退出
                catch (Exception ex)
                {
                    Logger.Error((LogType)Enum.Parse(typeof(T), typeof(T).Name), $"消费者异常：{ex.Message}");
                }
            }
        }

        public PollerStatatics GetStatatics()
        {
            return new PollerStatatics()
            {
                CoilReadCount = _coilReadCount,
                CoilErrorCount = _coilErrorCount,
                CoilReadSlowCount = _coilReadSlowCount,
                CoilSetReadTimeMS = Coil.Interval,
                CoilReadTimeMS = _coilReadTimeMS,
                CoilReadTimeAvarageMS = _coilTotalReadTimeMS / _coilReadCount,

                InputReadCount = _inputReadCount,
                InputErrorCount = _inputErrorCount,
                InputReadSlowCount = _inputReadSlowCount,
                InputSetReadTimeMS = Input.Interval,
                InputReadTimeMS = _inputReadTImeMS,
                InputReadTimeAvarageMS = _inputTotalReadTimeMS / _inputReadCount,

                HoldingRegisterReadCount = _holdingRegisterReadCount,
                HoldingRegisterErrorCount = _holdingRegisterErrorCount,
                HoldingRegisterReadSlowCount = _holdingRegisterReadSlowCount,
                HoldingRegisterSetReadTimeMS = HoldingRegister.Interval,
                HoildingRegisterReadTimeMS = _holdingRegisterReadTimeMS,
                HoldingRegisterReadTimeAvarageMS = _holdingRegisterTotalReadTimeMS / _holdingRegisterReadCount,

                InputRegisterReadCount = _inputRegisterReadCount,
                InputRegisterErrorCount = _inputRegisterErrorCount,
                InputRegisterReadSlowCount = _inputRegisterReadSlowCount,
                InputRegisterSetReadTimeMS = InputRegister.Interval,
                InputRegisterReadTimeMS = _inputRegisterReadTimeMS,
                InputRegsterReadTimeAvarageMS = _inputRegisterTotalReadTimeMS / _inputRegisterReadCount,

                CuurentPhase = LifePhase,
            };
        }

        public Task RestartAsync()
        {
            throw new NotImplementedException();
        }
    }
}
