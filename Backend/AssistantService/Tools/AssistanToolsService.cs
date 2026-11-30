using Common;
using Microsoft.ServiceFabric.Services.Remoting.Client;
using System;
using System.Collections.Generic;
using System.Fabric;
using System.Text;

namespace AssistantService.Tools
{
    public class AssistanToolsService : IAssistantToolsService
    {
         private readonly ICatalogProjection catalogProjection = ServiceProxy.Create<ICatalogProjection>(new Uri("fabric:/ProjekatVezbeWeb/CatalogProjection"));
        public async Task<IEnumerable<Book>> GetAllBooks()
        {
            return await catalogProjection.GetAllBooks();
        }

        public async Task<Book> GetBookPrice(string title)
        {
            return await catalogProjection.GetBookPrice(title);
        }
    }
}
