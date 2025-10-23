using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using UdpClientProj.ConnectionClasses;
using UdpClientProj.Controller;
using UdpClientProj.Enums;
using UdpClientProj.Enums.ProductsEnum;
using UdpClientProj.MessageClass;
using UdpClientProj.ProductClass;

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
        private UdpClientController _controller = new UdpClientController();
        public Form1()
        {
            InitializeComponent();
        }

        private async void connectByIpButton_Click_Async(object sender, EventArgs e)
        {
            try
            {
                await _controller.PingServerAsync(ServerIpTextBox.Text, 50000);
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
                List<Product> productsList = await _controller.RequestProductFromServer(productsListBox.SelectedItems, ServerIpTextBox.Text);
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

        // Заполняет productsResultTextBox
        private void ShowProductList(List<Product> products)
        {
            foreach (Product product in products)
            {
                productInfoRichTextBox.AppendText($"{product.Name}\n" + $"Цена: {product.Price}\n" + "\n");
            }
        }

        // Вызывается сразу после срабатывания конструктора и заполняет productsListBox элементами enum Products
        private void Form1_Load(object sender, EventArgs e)
        {
            productsListBox.DataSource = Enum.GetValues<ProductsType>();
        }
    }
}
