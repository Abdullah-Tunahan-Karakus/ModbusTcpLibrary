using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace ModbusTcpKutuphanesi.ModbusFrame
{
    public static class Function06
    {
        public static byte[] CreateRequest(ushort transactionId, byte unitId, int adres, int value)
        {
            byte[] frame = new byte[12];

            frame[0] = (byte)(transactionId >> 8);
            frame[1] = (byte)(transactionId & 0xFF);
            frame[2] = 0x00;
            frame[3] = 0x00;
            frame[4] = 0x00;
            frame[5] = 0x06;

            frame[6] = unitId;
            frame[7] = 0x06;

            frame[8] = (byte)(adres >> 8);
            frame[9] = (byte)(adres & 0xFF);

            frame[10] = (byte)(value >> 8);
            frame[11] = (byte)(value & 0xFF);
            
            return frame;
        }
    }
}
