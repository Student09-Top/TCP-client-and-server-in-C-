//Client TCP
using System;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Text.Json.Nodes;
namespace SimpleMessagingApp.Client
{
    class Prog
    {
        static void Client_TCP(string[] arg)
        {
            try
            {
                //Задаём адрес и порт сервера к которому 
                string serverIp = "192.168.0.134";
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
    }
}