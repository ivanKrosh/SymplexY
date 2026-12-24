using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Morph.Contracts.Service
{
    public class FacilityType
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public EmergencyLevel EmergencyLevel { get; set; }

        public int ParentId { get; set; }
    }
}
