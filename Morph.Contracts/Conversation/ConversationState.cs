using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Morph.Contracts.Conversation
{
    public class ConversationState
    {
        public int Id { get; set; }
        public long ChatId { get; set; }

        public string DialogId { get; set; }

        public int Step { get; set; }

        public string Cache { get; set; }
    }
}
