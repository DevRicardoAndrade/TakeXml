using Microsoft.AspNetCore.Mvc;
using TakeXml.Application.UseCases.XmlFiles;

namespace TakeXml.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class XmlFileController : AbstractController
    {
        [HttpGet("pendings")]
        public async Task<IActionResult> ListPendings([FromServices] ListPendingXmlFilesUseCase handler)
        {
            var data = await handler.ExecuteAsync();
            return Success(data, "Xmls Pendentes");
        }
    }
}
