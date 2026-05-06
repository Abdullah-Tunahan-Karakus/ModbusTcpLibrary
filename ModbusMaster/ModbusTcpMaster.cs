using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ModbusTcpKutuphanesi.Connection;
using ModbusTcpKutuphanesi.ModbusFrame;
using System.Threading;

namespace ModbusTcpKutuphanesi.ModbusMaster
{
    public class ModbusTcpMaster
    { 
        //Aynı anda sadece 1 işlem yapmayı sınırlar yazma komutu yollandıysa aynı anda okuma yaptırmaz bloklar
        private readonly SemaphoreSlim _asyncLock = new SemaphoreSlim(1,1);

        private readonly TcpConnectionManager _connectionManager;
        private ushort _transactionId = 1;

        public ModbusTcpMaster()
        {
            _connectionManager = new TcpConnectionManager();
        }

        public bool IsConnected => _connectionManager.IsConnected;
        public async Task ConnectAsync (string ipAddress,int port=502)
        {
            await _connectionManager.ConnectAsync(ipAddress, port);
        }
        public void Disconnect()
        {
            _connectionManager.Disconnect();
        }

        public async Task<int[]> ReadHoldingRegistersAsync(byte unitId, int address, int quantity)
        {
            if (!IsConnected || _connectionManager.Stream == null)
                throw new InvalidOperationException("Bağlantı yok! Lütfen önce cihaza bağlanın.");
            //İçri girmesi için izin alma kısmı
            await _asyncLock.WaitAsync();
            try
            {

                int startAddress = address;
                if (address >= 40001) startAddress = address - 40001;

                byte[] requestFrame = Function03.CreateRequest(_transactionId, unitId, startAddress, quantity);

                await _connectionManager.Stream.WriteAsync(requestFrame, 0, requestFrame.Length);
                _transactionId++;

                byte[] responseBuffer = new byte[256];
                int bytesRead = await _connectionManager.Stream.ReadAsync(responseBuffer, 0, responseBuffer.Length);

                if (bytesRead >= 9 && responseBuffer[7] == 0x03)
                {
                    int[] registers = new int[quantity];
                    int dataIndex = 9;
                    for (int i = 0; i < quantity; i++)
                    {
                        registers[i] = (responseBuffer[dataIndex] << 8 | responseBuffer[dataIndex + 1]);
                        dataIndex += 2;
                    }
                    return registers;
                }
                else
                {
                    throw new Exception("Plc Okuyamadı ya da hatalı verı gonderdı.");
                }
            }
            finally
            {
                //İşlemin bittiğini ve klidi açılabilir
                _asyncLock.Release();
            }
            
        }

        public async Task<bool> WriteSingleRegistersAsync(byte unitId, int address, int value)
        {

            if (!IsConnected || _connectionManager.Stream == null)
                throw new InvalidOperationException("Bağlantı yok! Önce cihaza bağlanın.");
            await _asyncLock.WaitAsync();
            try
            {
                int startAddress = address;
                if (address >= 40001) startAddress = address - 40001;

                byte[] requestFrame = Function06.CreateRequest(_transactionId, unitId, startAddress, value);

                await _connectionManager.Stream.WriteAsync(requestFrame, 0, requestFrame.Length);
                _transactionId++;

                byte[] responseBuffer = new byte[256];
                int bytesRead = await _connectionManager.Stream.ReadAsync(responseBuffer, 0, responseBuffer.Length);

                if (bytesRead >= 12 && responseBuffer[7] == 0x06)
                {
                    return true;
                }
                else
                {
                    throw new Exception("Plc Yazma işlemini redetti");
                }
            }
            finally
            {
                _asyncLock.Release();
            }
        }

        public async Task<bool> WriteMultipleRegistersAsync(byte unitId, int address, int[] values )
        {
            if (!IsConnected || _connectionManager.Stream == null)
                throw new InvalidOperationException("Bağlantı yok! lütfen bağlantıyı sağlayınız.");
            await _asyncLock.WaitAsync();
            try
            {
                int startAddress = address >= 40001 ? address - 40001 : address;

                byte[] requestFrame = Function16.CreateRequest(_transactionId, unitId, startAddress, values);

                await _connectionManager.Stream.WriteAsync(requestFrame, 0, requestFrame.Length);
                _transactionId++;

                byte[] responseBuffer = new byte[256];
                int bytesRead = await _connectionManager.Stream.ReadAsync(responseBuffer, 0, responseBuffer.Length);

                if (bytesRead >= 12 && responseBuffer[7] == 0x10)
                {
                    return true;
                }
                else
                {
                    throw new Exception("Plc çoklu yazma başarısız tekrar deneyın");
                }
            }
            finally
            {
                _asyncLock.Release();
            }
        }


        ///<summary>
        ///SÜREKLİ VERİ OKUNCAK KISIM
        ///</summary>
        //Döngüyü arka planda güvenle durdurabilmek için token tanımlaması
        private CancellationTokenSource? _pollingTokenSource;

        //Kutuphane verı okudugunda veya hata aldıgında arayuze  haber vercek eventler
        public event EventHandler<int[]>? OnDataReceived;
        public event EventHandler<string>? OnPollingError;

        public void StartCyclicRead(byte unitId, int address, int quantity, int intervalMs = 1000)
        {
            if (_pollingTokenSource != null)
                return;

            _pollingTokenSource = new CancellationTokenSource();
            CancellationToken token = _pollingTokenSource.Token;

            Task.Run(async () =>
            {
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        if (IsConnected)
                        {
                            int[] result = await ReadHoldingRegistersAsync(unitId, address, quantity);

                            OnDataReceived?.Invoke(this, result);
                        }
                    }
                    catch (Exception ex)
                    {
                        OnPollingError?.Invoke(this, $"Döngüsel Okuma Hatası: {ex.Message}");
                    }
                    try
                    {
                        await Task.Delay(intervalMs, token);
                    }
                    catch (TaskCanceledException)
                    {
                        break;
                    }
                }
            }, token);
        }

        //Dongüyü Güvenli durdurma
        public void StopCyclicRead()
        {
            if(_pollingTokenSource != null)
            {
                _pollingTokenSource.Cancel();//Donguyu durdurur
                _pollingTokenSource.Dispose(); //Belleği temizler thredleri
                _pollingTokenSource = null;
            }
        }
    }
}
