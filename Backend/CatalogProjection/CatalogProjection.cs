using System.Fabric;
using Microsoft.ServiceFabric.Services.Communication.Runtime;
using Microsoft.ServiceFabric.Services.Runtime;
using Microsoft.ServiceFabric.Services.Remoting.Runtime;
using Common;
using Microsoft.Extensions.DependencyInjection;
using CatalogProjection.DatabaseContext;
using Microsoft.EntityFrameworkCore;

namespace CatalogProjection
{
    /// <summary>
    /// An instance of this class is created for each service instance by the Service Fabric runtime.
    /// </summary>
    internal sealed class CatalogProjection : StatelessService, ICatalogProjection
    {

        private readonly IServiceProvider _serviceProvider;

        public CatalogProjection(StatelessServiceContext context)
            : base(context)
        {
        
            var services = new ServiceCollection();


            var config = context.CodePackageActivationContext.GetConfigurationPackageObject("Config").Settings;

            var data = config.Sections["MyConfigSection"].Parameters["sqlconnectionstring"].Value;

            services.AddDbContext<DbReadContext>(options =>
            {
                options.UseSqlServer(data);
            });

            _serviceProvider = services.BuildServiceProvider();

        }

        public async Task<IEnumerable<Book>> GetAllBooks()
        {
            using(var scope = _serviceProvider.CreateScope()){

                var context = scope.ServiceProvider.GetRequiredService<DbReadContext>();
                
                return context.Books.ToList().OrderBy(b => b.Id);
            }
        }

        public async Task<Book> GetBookPrice(string title)
        {
            using(var scope = _serviceProvider.CreateScope()){

                var context = scope.ServiceProvider.GetRequiredService<DbReadContext>();

                var result = context.Books.FirstOrDefault(b => b.Title == title);

                return result ?? new Book();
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
