using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DataConverter
{
    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Explicit)]
    public struct FloatUIntUnion
    {
        [System.Runtime.InteropServices.FieldOffset(0)]
        public float Float;
        [System.Runtime.InteropServices.FieldOffset(0)]
        public uint UInt;
        [System.Runtime.InteropServices.FieldOffset(0)]
        public int Int;
    }
    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Explicit)]
    public struct IntUint32Union
    {
        [FieldOffset(0)] public int Int;
        [FieldOffset(0)]public uint UInt;
    }
}
