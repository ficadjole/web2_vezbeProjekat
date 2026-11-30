using AssistantService.Tools;
using Common;
using Google.GenAI;
using Google.GenAI.Types;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.ServiceFabric.Services.Communication.Runtime;
using Microsoft.ServiceFabric.Services.Remoting.Runtime;
using Microsoft.ServiceFabric.Services.Runtime;
using System.Fabric;
using System.Text.Json;

namespace AssistantService
{
    /// <summary>
    /// An instance of this class is created for each service instance by the Service Fabric runtime.
    /// </summary>
    internal sealed class AssistantService : StatelessService, IAssistantService
    {
        private readonly Client client;
        private readonly ServiceProvider serviceProvider;
        private readonly IAssistantToolsService assistantTools;
        public AssistantService(StatelessServiceContext context)
            : base(context)
        
        {
            var services = new ServiceCollection();
            services.AddScoped<IAssistantToolsService, AssistanToolsService>();

            serviceProvider = services.BuildServiceProvider();

            client = new Client(apiKey: "");

            assistantTools = serviceProvider.GetRequiredService<IAssistantToolsService>();
        }

        public async Task<string> GetAssistantResponse(string userInput)
        {
            

            var searchBooksDeclartaion = new FunctionDeclaration
            {
                Name = "search_books",
                Description = "Pretrazuj knjige po naslovu",
                Parameters = new Schema
                {
                    Type = Google.GenAI.Types.Type.Object,
                    Properties = new Dictionary<string, Schema>
                    {
                        ["title"] = new Schema
                        {
                            Type = Google.GenAI.Types.Type.String,
                            Description = "Naslov knjige koja se pretrazuje"
                        }
                    },
                    Required = new List<string> { "title" }
                }
            };

            var getAllBooksDeclaration = new FunctionDeclaration
            {
                Name = "get_all_books",
                Description = "Dohvati sve knjige iz kataloga.",
                Parameters = new Schema
                {
                    Type = Google.GenAI.Types.Type.Object,
                    Properties = new Dictionary<string, Schema>(),
                    Required = new List<string>()
                }
            };

            GenerateContentConfig config = new GenerateContentConfig()
            { 

                ResponseMimeType = "text/plain",
                SystemInstruction = new Content
                {
                    Parts = [
                        new Part{
                            Text = """
                            Ti si ljubazan i koncizan AI asistent knjižare.
                            Pravila za odgovaranje:
                            1. Uvek odgovaraj prirodnim, tečnim srpskim jezikom u punim rečenicama (npr. "Trenutno u knjižari imamo 10 knjiga.").
                            2. NIKADA ne prikazuj sirov JSON, nazive polja iz baze (poput BookId, StockQuantity) niti tehničke detalje korisniku.
                            3. Ako korisnik pita za ukupan broj, prebroj ili saberi podatke dobijene iz alata i daj jasan odgovor.
                            4. Ako tražena knjiga ne postoji u bazi, ljubazno reci da je trenutno nemamo u ponudi.
                            """,
                        }
                        ]
                },
                MaxOutputTokens = 1024,
                Temperature = 0.1,
                TopP = 0.8,
                TopK = 40,
                Tools = [
                    new Tool{
                        FunctionDeclarations = new List<FunctionDeclaration> { searchBooksDeclartaion, getAllBooksDeclaration },
                    }
                ]
            };

            var converstaion = new List<Content>
            {
                new Content
                {
                    Role = "user",
                    Parts = [
                        new Part{
                            Text = userInput
                        }
                    ]
                }
            };

            var response = await client.Models.GenerateContentAsync(
                model: "gemini-3.5-flash-lite", contents: converstaion, config: config);

            var modelPart = response?.Candidates?[0].Content?.Parts?[0];

            if(modelPart?.FunctionCall != null)
            {
                var call = modelPart.FunctionCall;

                string toolResultJson = "{}";

                if(call.Name == "search_books")
                {
                    var query = call.Args?["title"].ToString() ?? "";

                    var book = assistantTools.GetBookPrice(title: query);

                    toolResultJson = JsonSerializer.Serialize(new { book });
                }else if(call.Name == "get_all_books")
                {
                    var books = assistantTools.GetAllBooks();

                    toolResultJson = JsonSerializer.Serialize(new { books });
                }

                converstaion.Add(response.Candidates[0].Content);
                converstaion.Add(new Content
                {
                    Role = "user",
                    Parts = new List<Part>
                    {
                        new Part
                        {
                            FunctionResponse = new FunctionResponse
                            {
                                Name = call.Name,
                                Response = JsonSerializer.Deserialize<Dictionary<string,object>>(toolResultJson)
                            }
                        }
                    }
                });

                var finalResponse = await client.Models.GenerateContentAsync(
                model: "gemini-3.5-flash-lite", contents: converstaion, config: config);

                return finalResponse.Candidates[0].Content.Parts[0].Text;
            }
            else
            {
                return modelPart.Text;
            }



        }

        /// <summary>
        /// Optional override to create listeners (e.g., TCP, HTTP) for this service replica to handle client or user requests.
        /// </summary>
        /// <returns>A collection of listeners.</returns>
        protected override IEnumerable<ServiceInstanceListener> CreateServiceInstanceListeners()
        {
            return this.CreateServiceRemotingInstanceListeners();
        }

        /// <summary>
        /// This is the main entry point for your service instance.
        /// </summary>
        /// <param name="cancellationToken">Canceled when Service Fabric needs to shut down this service instance.</param>
        protected override async Task RunAsync(CancellationToken cancellationToken)
        {
            // TODO: Replace the following sample code with your own logic 
            //       or remove this RunAsync override if it's not needed in your service.

            long iterations = 0;

            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();

                ServiceEventSource.Current.ServiceMessage(this.Context, "Working-{0}", ++iterations);

                await Task.Delay(TimeSpan.FromSeconds(1), cancellationToken);
            }
        }
    }
}
