//Server TCP
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Client
{
    internal class Program
    {
        #region Метод для вызова ТСР сервера и клиента 
        private const string SERVER_IP = "172.20.10.3";
        private const int PORT = 8080;

        static async Task TCP_Server(string[] args)
        {
            try
            {
                TcpClient tcpClient = new TcpClient();
                await tcpClient.ConnectAsync(SERVER_IP, PORT);
                Console.WriteLine("Вы подключились к серверу!"); // Сообщаем пользователю о успешном подключении

                // Запускаем отдельный поток для чтения сообщений от сервера
                Task readTask = Task.Run(async () =>
                {
                    StreamReader reader = new StreamReader(tcpClient.GetStream(), Encoding.UTF8);
                    // Получаем поток чтения данных от сервера
                    while (tcpClient.Connected)

                    {
                        string message = await reader.ReadLineAsync(); // Читаем следующую строку от сервера асинхронно
                        if (message != null) // Если получили валидное сообщение
                        {
                            Console.WriteLine(message); // Выводим сообщение на консоль
                        }
                    }
                });

                // Запускаем отдельный поток для отправки сообщений на сервер
                Task writeTask = Task.Run(async () =>
                {
                    StreamWriter writer = new StreamWriter(tcpClient.GetStream(), Encoding.UTF8); // Получаем поток записи данных на сервер
                    while (true) // Бесконечный цикл обработки ввода
                    {
                        string input = Console.ReadLine(); // Получаем строку, введенную пользователем
                        await writer.WriteLineAsync(input); // Отправляем её на сервер асинхронно
                        await writer.FlushAsync(); // Немедленно отправляем сообщение
                    }
                });

                // Ожидаем завершения обоих потоков (хотя этот пункт теоретически никогда не выполнится, так как программа работает бесконечно)
                await Task.WhenAll(readTask, writeTask);
            }
            catch (Exception ex) // Обрабатываем возможные исключения
            {
                Console.WriteLine(ex.Message); // Выводим ошибку на консоль
            }       
            try
            {
                //Задаём адрес и порт сервера к которому 
                string serverIp = "172.20.10.3";
                int serverPort = 8080;
                //Создаём объект TCP клиент для установления соединения  с сервером
                using (var clientSocket = new TcpClient(serverIp, serverPort))
                {
                    Console.WriteLine("Подключение установлено!");
                    //Сообщение которое хотим отправить серверу
                    string messageToSend = Console.ReadLine();
                    byte[] data = Encoding.UTF8.GetBytes(messageToSend);
                    NetworkStream stream = clientSocket.GetStream();
                    stream.Write(data, 0, data.Length);
                    //Ждем ответ от сервака 
                    byte[] reciveBuffer = new byte[1024];
                    //Читай нигер ответ 
                    int receivedBytesCount = stream.Read(reciveBuffer, 0, reciveBuffer.Length);
                    //Преобразуем байты в строку 
                    string responseFromServer = Encoding.UTF8.GetString(reciveBuffer, 0, receivedBytesCount);
                    Console.WriteLine($"От сервака пришло сообщение: {responseFromServer}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
        #endregion

        #region Метод для вызова UDP клиента
        public static void Run_ClientUDP()
            {
            Console.WriteLine("UDP-сервер");
            Console.WriteLine("Введите порт для прослушивания: ");
           int  port = Convert.ToInt32(Console.ReadLine());
            //Создаём сокет для прослушивания входщих UDP пакетов 
            using (UdpClient udpServer = new UdpClient(port))
            {
                while (true)
                {
                    //Получаем адрес и сообщение 
                    IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
                    byte[] reciveBytes = udpServer.Receive(ref remoteEP);
                    string receiveMassage = Encoding.UTF8.GetString(reciveBytes);
                    Console.WriteLine($"Принято сообщение от {remoteEP.Address}: {receiveMassage}");

                }
            }
            Console.WriteLine("UDP-КЛИЕНТ");
            Console.Write("Введите IP адрес сервера: ");
            string adres = Console.ReadLine();
            Console.Write("Введите порт сервера: ");
            port = Convert.ToInt32(Console.ReadLine());
            //Создаём сокет UDP протокола
            using (UdpClient uDP_Client = new UdpClient())
            {
                while (true)
                {
                    Console.Write("Введите сообщение для отправки next для выхода: ");
                    string input = Console.ReadLine();
                    if (input.Equals("next"))
                    {
                        break;
                    }
                    //Преабразуем строку в байты в UTF8
                    byte[] sendBytes = Encoding.UTF8.GetBytes(input);
                    //Отправляем сообщение 
                    uDP_Client.Send(sendBytes, sendBytes.Length, new IPEndPoint(IPAddress.Parse(adres), port));
                    Console.WriteLine("Сообщение отправлено!");
                }
            }
       
            
        }
        #endregion
        static void Main(string[] args)
        {
            bool pravda = true;
            do
            {
                Console.WriteLine("1.Вызов ТСР сервера и клиента\n" +
               "2.Вызов UDP клиента и сервера\n" +
               "0.Выход...");
                int choise = Convert.ToInt32(Console.ReadLine());
                switch (choise)
                {
                    case 1:
                        TCP_Server(args);
                        break;
                    case 2:
                        Run_ClientUDP();
                        break;
                    case 0:
                        pravda = false;
                        break;
                }

            } while (pravda);
        }
    }
}
