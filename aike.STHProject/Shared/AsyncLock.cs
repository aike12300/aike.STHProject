using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace aike.STHProject.Shared
{

    /// <summary>
    /// 超轻量异步/同步两用锁（基于 SemaphoreSlim，零第三方依赖）。
    /// </summary>
    public sealed class AsyncLock : IDisposable
    {
        private readonly SemaphoreSlim _sem  = new SemaphoreSlim(1, 1);

        #region 异步用法：using(await LockAsync(...))
        /// <summary>
        /// 异步获取锁，返回 IDisposable，在 using 语句退出时自动释放。
        /// </summary>
        public async Task<IDisposable> LockAsync(CancellationToken token = default)
        {
            await _sem.WaitAsync(token).ConfigureAwait(false);
            return new Releaser(_sem);
        }

        private sealed class Releaser : IDisposable
        {
            private readonly SemaphoreSlim _s;
            public Releaser(SemaphoreSlim s) => _s = s;
            public void Dispose() => _s.Release();
        }
        #endregion

        #region 同步用法：using(Lock())
        /// <summary>
        /// 阻塞获取锁，返回 IDisposable，退出 using 时自动释放。
        /// </summary>
        public IDisposable Lock()
        {
            _sem.Wait();
            return new Releaser(_sem);
        }
        #endregion

        #region 传统同步用法：Enter / Leave

        /// <summary>
        /// 阻塞直到获得锁。
        /// </summary>
        public void Enter() => _sem.Wait();

        /// <summary>
        /// 释放锁。
        /// </summary>
        public void Leave() => _sem.Release();

        /// <summary>
        /// 是否有线程正在等待锁。
        /// </summary>
        public bool IsWaiting => _sem.CurrentCount == 0;
        #endregion

        #region 传统异步用法：WaitAsync

        /// <summary>
        /// 异步等待锁（无 using 语法糖时可用）。
        /// </summary>
        public Task WaitAsync(CancellationToken token = default) => _sem.WaitAsync(token);
        #endregion

        public void Dispose() => _sem.Dispose();
    }

}
