using Microsoft.AspNetCore.Mvc;
using TakeXml.Application.Services.Upload;

namespace TakeXml.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UploadController : AbstractController
    {
        private readonly UploadService _uploadService;
        private readonly ILogger<UploadController> _logger;

        public UploadController(UploadService uploadService, ILogger<UploadController> logger)
        {
            _uploadService = uploadService;
            _logger = logger;
        }

        [HttpPost("xml")]
        public async Task<IActionResult> UploadXml([FromForm] List<IFormFile> xmls)
        {
            if(xmls is null || xmls.Count == 0)
            {
                return ClientError("Não foram informados arquivos válidos! Formatos Válidos [*.xml]");
            }
            try
            {
                await _uploadService.Upload(xmls);
                return Ok();
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Erro ao tentar salvar arquivos XML");
                return ServerError("Erro ao tentar salvar arquivos XML");
            }
            
        }

        [HttpDelete("xml/{id:int}")]
        public async Task<IActionResult> DeleteXml(int id)
        {
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetUploadedFiles()
        {
            return Ok();
        }


    }
}
