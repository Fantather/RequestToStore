using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using System.Threading.Tasks;
using UdpClientProj.ConnectionClass;
using UdpClientProj.ProductClass;
using UdpClientProj.ProductsEnum;

// Завдання 1
// Створіть серверний додаток за допомогою, якого можна дізнаватися ціни на комп'ютерні комплектуючі

// Типовий приклад роботи:
// клієнтський додаток підключається до сервера;
// клієнтський додаток надсилає запит про ціну конкретної запчастини(наприклад, ціна на процесор);
// сервер повертає відповідь;
// клієнт може надіслати новий запит або відключитися.

// Одночасно до сервера може бути підключена велика кількість клієнтів. Використовуйте UDP сокети для розв'язання цього завдання.

// Завдання 2
// Додайте до першого завдання обмеження за кількістю запитів для конкретного клієнта за певний проміжок часу
// Наприклад, клієнт не може надіслати більше, ніж 10 запитів за годину

// Завдання 3
// Додайте до першого завдання обмеження за кількістю одночасно підключених клієнтів
// Якщо якийсь клієнт не активний протягом 10 хвилин, його має бути відключено

// Завдання 4
// Додайте віконний інтерфейс для керування сервером
// Також додайте віконний інтерфейс для керування клієнтом

// Завдання 5
// Додайте механізм логування в сервер
// Цей механізм має зберігати інформацію про клієнтів, їхні запити, час з'єднання тощо



namespace UdpClientProj
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void connectByIpButton_Click_Async(object sender, EventArgs e)
        {
            try
            {
                await PingServerAsync(ServerIpTextBox.Text, 50000);
                MessageBox.Show("Сервер ответил");
            }
            catch (SocketException ex)
            {
                MessageBox.Show("Ошибка сети: " + ex.Message);
            }
            catch (JsonException ex)
            {
                MessageBox.Show("Неверный ответ от сервера: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка отправки: " + ex.Message);
            }
        }

        private async void requestDataFromServerButton_Click_Async(object sender, EventArgs e)
        {
            try
            {
                List<Product> productsList = await RequestProductFromServer();
                ShowProductList(productsList);
            }
            catch (SocketException ex)
            {
                MessageBox.Show("Ошибка сети: " + ex.Message);
            }
            catch (JsonException ex)
            {
                MessageBox.Show("Пришли не верные данные от сервера: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка отправки: " + ex.Message);
            }
        }

        // Отправляет серверу объект PingRequest и ожидает объект PingResponse в ответ
        // Ожидает в течении 10 секунд, иначе будет брошена ошибка SocketException
        private async Task PingServerAsync(string host, int port)
        {
            UdpClient client = new(host, port);
            byte[] ping = JsonSerializer.SerializeToUtf8Bytes(new PingRequest());
            await client.SendAsync(ping, ping.Length);

            byte[] reseivedBytes = await WaitRequestFromServer(client);
            JsonSerializer.Deserialize<PingResponse>(reseivedBytes);
        }

        // Копирует выбранные enum Products из productsListBox, сохраняет их в List и отправляет на сервер
        // Ожидает 10 секунд List из объектов Product, соответсвующих запросу и возвращает его
        private async Task<List<Product>> RequestProductFromServer()
        {
            List<Products> requestringProducts = new List<Products>();
            foreach (Products product in productsListBox.SelectedItems)
            {
                requestringProducts.Add(product);
            }

            using UdpClient client = new(ServerIpTextBox.Text, 50000);
            byte[] data = JsonSerializer.SerializeToUtf8Bytes(requestringProducts);
            await client.SendAsync(data, data.Length);


            byte[] reseivedBytes = await WaitRequestFromServer(client);
            return JsonSerializer.Deserialize<List<Product>>(reseivedBytes);
        }

        // Ожидает ответа сервера и переданное количество милисекунд и возвращает полученные байты наружу
        private async Task<byte[]> WaitRequestFromServer(UdpClient client, int timeout = 10000)
        {
            client.Client.ReceiveTimeout = timeout;

            IPEndPoint remoteEP = new(IPAddress.Any, 0);
            return await Task.Run(() => client.Receive(ref remoteEP));
        }

        // Заполняет productsResultTextBox
        private void ShowProductList(List<Product> products)
        {
            foreach (Product product in products)
            {
                productsResultTextBox.Text += $"{product.Name}\n" + $"Цена: {product.Price}\n" + "\n";
            }
        }

        // Вызывается сразу после срабатывания конструктора и заполняет productsListBox элементами enum Products
        private void Form1_Load(object sender, EventArgs e)
        {
            productsListBox.DataSource = Enum.GetValues<Products>();
        }
    }
}
