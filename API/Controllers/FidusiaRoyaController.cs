using API.IServices;
using API.Model;
using API.Models.Params;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FidusiaRoyaController(
        IFidusiaRoyaService fidusiaRoyaService
     ) : BaseController
    {

        private readonly IFidusiaRoyaService _fidusiaRoyaService = fidusiaRoyaService;


        [HttpPost("StatusAhuRoya")]
        public async Task<ActionResult> StatusAhu(ParamRoya param, CancellationToken cancellationToken)
        {
            try
            {
                if (param == null)
                {
                    return BadRequest("Parameters data is null.");
                }

                var result = await _fidusiaRoyaService.StatusAhuRoya(CurrentUser, param, cancellationToken);

                if (result)
                {
                    return Ok(JsonConvert.SerializeObject(new ResponseModel(ResponseCode.OK, "Success", 0, string.Empty), Formatting.Indented));
                }
                else
                {
                    return BadRequest("Failed Update Documents");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost("RejectedAhuRoya")]
        public async Task<ActionResult> RejectedAhu(ParamRoya param, CancellationToken cancellationToken)
        {
            try
            {
                if (param == null)
                {
                    return BadRequest("Parameters data is null.");
                }

                var result = await _fidusiaRoyaService.StatusAhuRoyaFail(CurrentUser, param, cancellationToken);

                if (result)
                {
                    return Ok(JsonConvert.SerializeObject(new ResponseModel(ResponseCode.OK, "Success", 0, string.Empty), Formatting.Indented));
                }
                else
                {
                    return BadRequest("Failed Update Documents");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


    }
}
