using Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace AssistantService.Tools
{
    public interface IAssistantToolsService
    {
        Task<IEnumerable<Book>> GetAllBooks();

        Task<Book> GetBookPrice(string title);


    }
}
