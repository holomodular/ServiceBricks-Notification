using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ServiceBricks.Notification.EntityFrameworkCore;
using ServiceBricks.Storage.EntityFrameworkCore;

namespace ServiceBricks.Notification.Cosmos
{
    /// <summary>
    /// Extensions to add the ServiceBricks Notification Cosmos module to the service collection.
    /// </summary>
    public static partial class ServiceCollectionExtensions
    {
        /// <summary>
        /// Add the ServiceBricks Notification Cosmos module to the service collection.
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        /// <returns></returns>
        public static IServiceCollection AddServiceBricksNotificationCosmos(this IServiceCollection services, IConfiguration configuration)
        {
            // AI: Add the parent module
            services.AddServiceBricksNotificationEntityFrameworkCore(configuration);

            // AI: Remove the EFC rule since we are using a different models
            NotificationEntityFrameworkCoreModuleAddRule.UnRegister(BusinessRuleRegistry.Instance);

            // AI: Add this module to the ModuleRegistry
            ModuleRegistry.Instance.Register(NotificationCosmosModule.Instance);

            // AI: Add module business rules
            NotificationCosmosModuleAddRule.Register(BusinessRuleRegistry.Instance);

            // AI: Async creation should use parent module, in case of parent module rules
            EntityFrameworkCoreDatabaseEnsureCreatedAsyncRule<NotificationModule, NotificationCosmosContext>.Register(BusinessRuleRegistry.Instance);

            // AI: Set the module started async
            ModuleSetStartedAsyncRule<NotificationCosmosModule>.Register(BusinessRuleRegistry.Instance);            

            return services;
        }
    }
}