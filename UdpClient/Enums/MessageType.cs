using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UdpClientProj.Enums
{

    // Показывает что за вид данных содержится в NetMessage и помогает серверу определить, что делать с пакетом данных
    internal enum MessageType
    {
        // От клиента к серверу
        PingRequest,
        RequestProductsInfo,

        // От сервера к клиенту
        PingResponse,
        ProductsInfoResponse
    }
}
