using API.Models;
using API.Models.Params;
using API.Models.Views;

namespace API.IServices
{
    public interface IFidusiaRoyaService
    {

        public Task<bool> StatusAhuRoya(Principal UserCurrent, ParamRoya Param, CancellationToken cancellationToken = default);


        public Task<bool> StatusAhuRoyaFail(Principal UserCurrent, ParamRoya Param, CancellationToken cancellationToken = default);
    }
}
