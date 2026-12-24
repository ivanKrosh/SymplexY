using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Morph.Contracts.Identity
{
    public class ApplicationUser
    {
        public int Id { get; set; }

        public long TelegramId { get; set; }

        public string Name { get; set; }

        public string Surname { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public double Lon { get; set; }

        public double Lat { get; set; }

    }
}
