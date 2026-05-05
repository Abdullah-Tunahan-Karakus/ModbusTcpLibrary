using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Loader;
using System.Text;
using System.Threading.Tasks;

namespace ModbusTcpKutuphanesi.ModbusFrame
{
    public static class Function16
    {
        public static byte[] CreateRequest(ushort transactionId, byte unitId, int address, int[] values)
        {
            int quantity = values.Length;
            byte byteCount = (byte)(quantity * 2);
            int payloadLength = 7 + byteCount;

            byte[] frame = new byte[6 + payloadLength];

            frame[0] = (byte)(transactionId >> 8);
            frame[1] = (byte)(transactionId & 0xFF);
            frame[2] = 0x00;
            frame[3] = 0x00;
            frame[4] = (byte)(payloadLength >> 8);
            frame[5] = (byte)(payloadLength & 0xFF);

            frame[6] = unitId;
            frame[7] = 0x10;

            frame[8] = (byte)(address >> 8);
            frame[9] = (byte)(address & 0xFF);

            frame[10] = (byte)(quantity >> 8);
            frame[11] = (byte)(quantity & 0xFF);

            frame[12] = byteCount;

            int index = 13;
            foreach (int val in values)
            {
                frame[index++] = (byte)(val >> 8);
                frame[index++] = (byte)(val & 0xFF);
            }
            return frame;
        }

    }
}
