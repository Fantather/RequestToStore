using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using UdpClientProj.ConnectionClasses;
using UdpClientProj.Enums;
using UdpClientProj.Enums.ProductsEnum;
using UdpClientProj.MessageClass;
using UdpClientProj.ProductClass;

namespace UdpClientProj.Controller
{
    internal class UdpClientController
    {
        // Отправляет серверу приветственное сообщение, что бы проверить соединение
        // Упаковывает объект PingRequest в объект NetMessage и ожидает такой же NetMessage в котором будет объект PingResponse
        // Ожидает ответа от сервера в течении 10 секунд
        // Если во время всего выполнения не произошло ни одного исключения, значит удалось получить ответ от сервера
        public async Task PingServerAsync(string host, int port)
        {
            using UdpClient client = new(host, port);
            await SendNetMessageAsync(client, MessageType.PingRequest, new PingRequest());

            await WaitResponseFromServerAsync<PingResponse>(client);
        }

        // Запрашивает у сервера информацию о выбранных продуктах
        // Принимает enum для серверных команд и IP сервера
        // Сначала в метод передаётся IEnumerable из списка выбранных продуктов, этот список должен хранить в себе значения enum Products
        // Превращаем полученный IEnumberable итератор в List<Products> и отправляем его на сервер, упаковывая в NetMessage
        // Ожидаем обратно тоже объект NetMessage в который упакован список с информацией о продуктах, который мы запрашивали (List<Product>)
        // Ожидаем в течении десяти секунд
        public async Task<List<Product>> RequestProductFromServer(System.Collections.IEnumerable selectedItems, string serverIp)
        {
            using UdpClient client = new(serverIp, 50000);

            List<ProductsType> requestringProducts = selectedItems.Cast<ProductsType>().ToList();

            await SendNetMessageAsync(client, MessageType.RequestProductsInfo, requestringProducts);

            return await WaitResponseFromServerAsync<List<Product>>(client);
        }

        // Принимает UdpClient через который будет отправлено сообщение серверу
        // Принимает Команду для сервера и объект который нужно отправить
        // Всё это заворачивается в NetMessage и отправляется
        private async Task SendNetMessageAsync<T>(UdpClient client, MessageType command, T payLoadObject)
        {
            string jsonPayLoad = JsonSerializer.Serialize(payLoadObject);
            NetMessage netMessage = new NetMessage(command, jsonPayLoad);
            byte[] data = JsonSerializer.SerializeToUtf8Bytes(netMessage);
            await client.SendAsync(data);
        }


        // Ожидает ответа от сервера
        // Принимает UdpClient на который сервер должен прислать ответ и время ожидания ответа
        // В начале метода запускается таймер в CTS, который вызовет OperationCanceledException, если время истечёт
        // Возвращает объект, который хранится в NetMessage
        private async Task<T> WaitResponseFromServerAsync<T>(UdpClient client, int timeout = 10000)
        {
            using CancellationTokenSource cts = new CancellationTokenSource(timeout);

            try
            {
                UdpReceiveResult result = await client.ReceiveAsync(cts.Token);
                byte[] payLoadBytes = result.Buffer;
                return UnpackageNetMessage<T>(payLoadBytes);
            }
            catch (OperationCanceledException)
            {
                throw new SocketException(10060);
            }
        }

        // Распаковывает полученный от сервера NetMessage
        // Принимает полученные от сервера байты
        // Преобразует их в Json строку и десериализует её
        // Извлекает Json строку что хранится в NetMessage и её тоже десериализует
        // Возвращает извлечённый объект наружу
        private T UnpackageNetMessage<T>(byte[] payLoadBytes)
        {
            string jsonPayLoad = Encoding.UTF8.GetString(payLoadBytes);
            NetMessage? netMessage = JsonSerializer.Deserialize<NetMessage>(jsonPayLoad);
            if (netMessage is null)
                throw new JsonException($"Не удалось десериализовать полезную нагрузку в тип {typeof(T).Name}. Результат был null");

            T? payLoadObject = JsonSerializer.Deserialize<T>(netMessage.JsonPayLoad);
            if (payLoadObject is null)
                throw new JsonException($"Не удалось десериализовать полезную нагрузку в тип {typeof(T).Name}. Результат был null");

            return payLoadObject;
        }
    }
}
