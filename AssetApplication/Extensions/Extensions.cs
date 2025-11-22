using FluentValidation;

using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Rebus.Auditing.Messages;
using Rebus.Config;
using Rebus.Retry.Simple;
using Rebus.Routing.TypeBased;
using SharedApplication;

namespace DefinitionsApplication
{
    public static class Extensions
    {
        public static IServiceCollection AddDefinitionsApplication(this IServiceCollection services, IConfiguration config)
        {
            services.AddSharedApplication(config);
            services.AddRebus(
    rebus => rebus
        .Routing(r => r.TypeBased().MapAssemblyOf<AssemblyReference>("DefinitionsModuleBrokerQueue"))
        .Transport(t => t.UseRabbitMq("amqp://guest:123321123@localhost:5672/DefinitionsModuleHost", "DefinitionsModuleBrokerQueue"))
        .Options(t => t.SimpleRetryStrategy(errorQueueAddress: "errorQueueAddress"))
        .Options(t => t.EnableMessageAuditing(auditQueue: "auditQueue"))
        .Sagas(s => s.StoreInSqlServer(config.GetConnectionString("Database"), "Sagas", "SagaIndexes")));


            
            services.AutoRegisterHandlersFromAssemblyOf<AssemblyReference>();
            // MediatR
            services.AddMediatR(typeof(AssemblyReference).Assembly);
            // fluent validtions
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            services.AddValidatorsFromAssembly(typeof(AssemblyReference).Assembly);





            return services;
        }


    }
}
