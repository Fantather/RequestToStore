using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdpClientProj.Enums;

namespace UdpClientProj.MessageClass
{
    internal class NetMessage
    {
        public MessageType Command { get; set; }
        public string JsonPayLoad { get; set; }

        public NetMessage(MessageType command, string jsonPayLoad)
        {
            Command = command;
            JsonPayLoad = jsonPayLoad;
        }
    }
}
