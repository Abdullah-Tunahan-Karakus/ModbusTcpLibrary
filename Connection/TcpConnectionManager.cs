using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;


namespace ModbusTcpKutuphanesi.Connection
{
    public class TcpConnectionManager
    {
        private TcpClient ? _tcpclient;
        private NetworkStream ? _networkStream;
        //Streamı dışar açma kısmı
        public NetworkStream ? Stream => _networkStream;
        //Dışardan Bağlantı durumunu kontrol etmek ıcın
        public bool IsConnected => _tcpclient != null && _tcpclient.Connected;

        //Task ve asenkron Bağlanma eklendi
        public async Task ConnectAsync(string ipAddress, int port = 502)
        {
            
            try
            {
                //Eğer zaten Bağlıysa önceki bağlantıyı temızleme çakışma olmasın
                if (IsConnected) 
                    Disconnect();
                _tcpclient = new TcpClient();
                _tcpclient.ReceiveTimeout = 2000;
                _tcpclient.SendTimeout = 2000;
                await _tcpclient.ConnectAsync(ipAddress, port);
                _networkStream= _tcpclient.GetStream();
                                
            }
            catch (Exception ex)
            {
                throw new Exception($"Cihaza bağlanılamadı ! IP: {ipAddress} , Port: {port}. Detay: {ex.Message}");
            }

        }

        public void Disconnect()
        {
            if (_networkStream != null)
            {
                _networkStream.Close();
                _networkStream = null;
            }
            if (_tcpclient != null)
            {
                _tcpclient.Close();
                _tcpclient = null;
            }
        }
    }
}
