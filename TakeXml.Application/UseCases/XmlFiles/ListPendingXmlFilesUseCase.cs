using TakeXml.Application.Interfaces.Repositories;
using TakeXml.Domain.Entities;
using TakeXml.Domain.Enums;

namespace TakeXml.Application.UseCases.XmlFiles
{
    public class ListPendingXmlFilesUseCase
    {
        private readonly IXmlFileRepository _respository;

        public ListPendingXmlFilesUseCase(IXmlFileRepository respository)
        {
            _respository = respository;
        }

        public async Task<List<XmlFile>> ExecuteAsync()
        {
            return await _respository.FindByStatusAsync(Status.PENDING);
        }
    }
}
