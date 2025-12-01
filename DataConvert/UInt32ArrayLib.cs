using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataConverter
{
    public class UInt32ArrayLib
    {
        public static uint[] ConvertToUint32Array(byte[] values, Endian32 endian = Endian32.ABCD)
        {
            if (values == null || values.Length == 0 || values.Length % 4 != 0)
                return Array.Empty<uint>();
            int len = values.Length / 4;
            uint[] result = new uint[len];
            for (int i = 0; i < len; i++)
            {

                byte a = values[4 * i];
                byte b = values[4 * i + 1];
                byte c = values[4 * i + 2];
                byte d = values[4 * i + 3];

                switch (endian)
                {
                    case Endian32.ABCD:
                        result[i] = (uint)(a << 24 | b << 16 | c << 8 | d);
                        break;
                    case Endian32.CDAB:
                        result[i] = (uint)(c << 24 | d << 16 | a << 8 | b);
                        break;
                    case Endian32.BADC:
                        result[i] = (uint)(b << 24 | a << 16 | d << 8 | c);
                        break;
                    case Endian32.DCBA:
                        result[i] = (uint)(d << 24 | c << 16 | b << 8 | a);
                        break;
                    default:
                        break;
                }
            }
            return result;
        }

    }
}
