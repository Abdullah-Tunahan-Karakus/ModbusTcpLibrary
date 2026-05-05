using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModbusTcpKutuphanesi.ModbusFrame
{
    public static class Function03
    {
        public static byte[] CreateRequest(ushort transactionId, byte unitId, int adres, int piece)
        {
            byte[] frame = new byte[12];

            //Transaction ID (2 Byte) - Sorgu numarası
            frame[0] = (byte)(transactionId >> 8);
            frame[1] = (byte)(transactionId &0xFF);
            //Protocol ID (2 byte) - Modbus TCP  her zaman 0x0000
            frame[2] = 0x00;
            frame[3] = 0x00;
            //Length (2 byte) - bu byttan sonra kac byt daha var (Unıt ID + PDU = 6 byte)
            frame[4] = 0x00;
            frame[5] = 0x06;

            frame[6] = unitId; //Slave/Unit ID (1 byte)
            frame[7] = 0x03;  //Function Code (1 byte) - 03 okuma komutu
            //Başlangıc adresi (2 byte)
            frame[8] = (byte)(adres >> 8);
            frame[9] = (byte)(adres &0xFF);
            //okuncak Register Adedi (2 byte)
            frame[10] = (byte)(piece >> 8);
            frame[11] = (byte)(piece &0xFF);
            
            return frame; // paketi paketledik, kargoya hazır
        }
    }
}
