using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace BssYazilim.OnMuhasebe.Services
{
   public interface ICrudAppService<TGetOutputDto,TGetListOutputDto,in TGetListInput,in TCreateInput,in TUpdateInput>:
        IReadOnlyAppService<TGetOutputDto,TGetListOutputDto,Guid,TGetListInput>,
        ICreateAppService<TGetOutputDto,TCreateInput>,
        IUpdateAppService<TGetOutputDto,Guid,TUpdateInput>
    {

    }
    public interface ICrudAppService<TGetOutputDto, TGetListOutputDto, in TGetListInput, in TCreateInput, in TUpdateInput,in TGetCodeInput>:
        ICrudAppService<TGetOutputDto, TGetListOutputDto, TGetListInput, TCreateInput, TUpdateInput>,
        IDeleteAppService<Guid>,
        ICodeAppService<TGetCodeInput>
    {

    }
}
