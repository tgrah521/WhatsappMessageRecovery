using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsappMessageRecovery.Model
{
    public class Message
    {
        public string Text { get; set; }
        public DateTime Timestamp { get; set; }

        public long id { get; set; }

        public bool IsSentByMe { get; set; }

        public Message(string _Text, DateTime _TimeStamp) { Text = _Text; Timestamp = _TimeStamp; }
    }
}
