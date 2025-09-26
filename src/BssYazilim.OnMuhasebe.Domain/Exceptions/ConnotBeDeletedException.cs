using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;

namespace BssYazilim.OnMuhasebe.Exceptions
{
    public class ConnotBeDeletedException: BusinessException
    {
        public ConnotBeDeletedException():base(OnMuhasebeDomainErrorCodes.ConnotBeDeleted)
        {
            
        }
    }
}
