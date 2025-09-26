using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace BssYazilim.OnMuhasebe.CommonDtos
{
    public class CodeParameterDto: IDurum,IEntityDto
    {
        public bool Durum { get; set; }
    }
}
