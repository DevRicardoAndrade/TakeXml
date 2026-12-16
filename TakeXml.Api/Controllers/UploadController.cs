using Microsoft.AspNetCore.Mvc;
using TakeXml.Application.Request;
using TakeXml.Application.UseCases.Upload;

namespace TakeXml.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UploadController : AbstractController
    {
        private readonly ILogger<UploadController> _logger;

        public UploadController(ILogger<UploadController> logger)
        {
            _logger = logger;
        }

        [HttpPost("xml")]
        public async Task<IActionResult> UploadXml([FromForm] List<IFormFile> files, [FromServices] UploadFilesUseCase handler)
        {
            if(files is null || files.Count == 0)
            {
                return ClientError("Não foram informados arquivos válidos! Formatos Válidos [*.xml]");
            }
            var streams = new List<Stream>();
            try
            {
                var xmlRequestFiles = files.Select(file =>
                {
                    var stream = file.OpenReadStream();
                    streams.Add(stream);
                    return new UploadXmlRequest(
                        file.FileName,
                        stream,
                        file.Length);
                    }
                    ).ToList();

                var xmlsFiles = await handler.ExecuteAsync(xmlRequestFiles);
                return Success(xmlsFiles, "Xmls importados com sucesso!");
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Erro ao tentar salvar arquivos XML");
                return ServerError("Erro ao tentar salvar arquivos XML");
            }
            finally
            {
                foreach (var stream in streams)
                    stream.Dispose();
            }

        }
    }
}
