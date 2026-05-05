# Modbus TCP Kütüphanesi (C# .NET)

Endüstriyel otomasyon ortamları (SCADA, HMI ve PLC Entegrasyonu) için tasarlanmış; temiz, asenkron ve güçlü bir C# Modbus TCP haberleşme kütüphanesi. Modern `.NET` mimarisi, katı Nesne Yönelimli Programlama (OOP) prensipleri ve "Separation of Concerns" (Sorumlulukların Ayrılması) kuralına sadık kalınarak geliştirilmiştir.

##  Temel Özellikler

* **Asenkron Mimari:** Gerçek dünya endüstriyel sahaları için `async/await` kullanılarak tasarlanmış, arayüzü (UI) kesinlikle kilitlemeyen yapı. Ağ gecikmelerinde SCADA panelinin donmasını engeller.
* **Temiz Kod (Clean Code) & Modülerlik:** Ağ bağlantı yönetimi, Modbus veri paketlerinin (Frame) dinamik oluşturulması ve haberleşme (Master) işlemleri arasında kesin bir mimari ayrım.
* **Desteklenen Modbus Fonksiyon Kodları:**
  * `FC 03` - Read Holding Registers (Veri Okuma)
  * `FC 06` - Write Single Register (Tekli Veri Yazma - Örn: Motor aç/kapat)
  * `FC 16` - Write Multiple Registers (Çoklu Veri Yazma - Reçete/Toplu parametre gönderimi)
* **Arayüz (UI) Uyumlu:** Modern kontrol panellerine kolayca entegre edilebilir (Tasarımında WPF ve WinForms ile tam uyum gözetilmiştir).

##  Proje Mimarisi (Klasör Yapısı)

Çekirdek kütüphane, bakımı kolay ve birbirinden bağımsız bileşenlere ayrılmıştır:
* `Connection/TcpConnectionManager.cs`: Güvenilir TCP/IP soket bağlantılarını, zaman aşımlarını ve ağ akışlarını yönetir.
* `ModbusFrame/`: MBAP Başlığı (Header) ve PDU (Protocol Data Unit) hex paketlerini dışarıdan gelen parametrelere göre dinamik olarak üreten statik üretim  sınıfları (`Function03.cs`, `Function06.cs`, `Function16.cs`).
* `ModbusMaster/ModbusTcpMaster.cs`: HMI entegrasyonu için temiz ve asenkron (Task tabanlı) metotlar sunan sınıf.

##  Hızlı Başlangıç & Kullanım Örneği

```csharp
using ModbusTcpKutuphanesi.ModbusMaster;

// 1. Modbus Master nesnesini oluştur
ModbusTcpMaster plc = new ModbusTcpMaster();

// 2. PLC'ye veya Simülatöre bağlan
plc.Connect("127.0.0.1", 502);

// 3. Asenkron Veri Okuma (Function 03)
// 40001 adresinden başlayarak 3 adet veri okur
int[] alinanVeriler = await plc.ReadHoldingRegistersAsync(unitId: 1, address: 40001, quantity: 3);

// 4. Asenkron Reçete Gönderimi / Toplu Yazma (Function 16)
// 40010 adresinden itibaren sırasıyla dizideki değerleri yazar
int[] receteVerileri = { 500, 150, 5 };
await plc.WriteMultipleRegistersAsync(unitId: 1, address: 40010, receteVerileri);
