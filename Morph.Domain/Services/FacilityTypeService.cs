using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Morph.Contracts.Service;
using Morph.DataAccess.Abstractions.Repositories;
using Morph.Domain.Abstractions.Services;

namespace Morph.Domain.Services
{
    public class FacilityTypeService: IFacilityTypeService
    {
        private readonly IFacilityTypeRepository _facilityType;

        public FacilityTypeService(IFacilityTypeRepository facilityType)
        {
            _facilityType = facilityType;
        }

        public async Task<IEnumerable<FacilityType>> GetCore()
        {
            return await _facilityType.GetByParentId(0);
        }

        public async Task<IEnumerable<FacilityType>> GetByParentId(int parentId)
        {
            return await _facilityType.GetByParentId(parentId);
        }
    }
}
