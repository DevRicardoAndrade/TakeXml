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
                var xmlsFiles = await _uploadService.UploadAsync(xmls);
                return Ok(xmlsFiles);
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

        [HttpGet("pendings")]
        public async Task<IActionResult> GetPendingFiles()
        {
            try
            {
                var pendingFiles = await _uploadService.ListPendingsAsync();
                return Ok(pendingFiles);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Erro ao tentar salvar arquivos XML");
                return ServerError("Erro ao tentar salvar arquivos XML");
            }
        }


    }
}
