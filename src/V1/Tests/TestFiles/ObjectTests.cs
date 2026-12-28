using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBricks.Notification;

namespace ServiceBricks.Xunit
{
    [Collection(Constants.SERVICEBRICKS_COLLECTION_NAME)]
    public class ObjectTests
    {
        public virtual ISystemManager SystemManager { get; set; }

        public ObjectTests()
        {
            SystemManager = ServiceBricksSystemManager.GetSystemManager(typeof(StartupInMemory));
        }

#pragma warning disable xUnit1013 // Public method should be marked as test
        public virtual async Task StartTestAsync()
#pragma warning restore xUnit1013 // Public method should be marked as test
        {
            // Start ServiceBricks Async
            if (SystemManager == null || SystemManager.ServiceProvider == null)
                throw new ArgumentNullException(nameof(SystemManager));
            await SystemManager.StartServiceBricksAsync(TestContext.Current.CancellationToken);
        }

#pragma warning disable xUnit1013 // Public method should be marked as test
        public virtual async Task StopTestAsync()
#pragma warning restore xUnit1013 // Public method should be marked as test
        {
        }

        [Fact]
        public virtual async Task NotificationSendTaskQueueWorkTests()
        {
            // Always call to start testing
            await StartTestAsync();

            var loggerFactory = SystemManager.ServiceProvider.GetRequiredService<ILoggerFactory>();
            var taskQueue = SystemManager.ServiceProvider.GetRequiredService<ITaskQueue>();

            var apiservice = SystemManager.ServiceProvider.GetRequiredService<INotifyMessageApiService>();

            var startdto = new NotifyMessageDto()
            {
                SenderType = SenderType.Email_TEXT,
                Body = "test",
                ToAddress = "test@servicebricks.com"
            };

            var respcreate = await apiservice.CreateAsync(startdto, TestContext.Current.CancellationToken);
            Assert.True(respcreate.Success);
            Assert.True(respcreate.Item != null);

            var respg = await apiservice.GetAsync(respcreate.Item.StorageKey, TestContext.Current.CancellationToken);
            Assert.True(respg.Success);
            Assert.True(respg.Item != null);

            // Let background queue start it
            SendNotificationTask.QueueWork(taskQueue);

            CancellationTokenSource cts = new CancellationTokenSource();
            cts.CancelAfter(5000);
            while (!cts.Token.IsCancellationRequested)
            {
                var respTest = await apiservice.GetAsync(respcreate.Item.StorageKey, TestContext.Current.CancellationToken);
                if (respTest.Item.IsComplete)
                    break;
            }

            respg = await apiservice.GetAsync(respcreate.Item.StorageKey, TestContext.Current.CancellationToken);

            Assert.True(respg.Item.IsComplete);

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task NotificationSendTaskTests()
        {
            // Always call to start testing
            await StartTestAsync();

            var loggerFactory = SystemManager.ServiceProvider.GetRequiredService<ILoggerFactory>();
            var taskQueue = SystemManager.ServiceProvider.GetRequiredService<ITaskQueue>();

            var apiservice = SystemManager.ServiceProvider.GetRequiredService<INotifyMessageApiService>();

            var startdto = new NotifyMessageDto()
            {
                SenderType = SenderType.Email_TEXT,
                Body = "test",
                ToAddress = "test@servicebricks.com"
            };

            var respcreate = await apiservice.CreateAsync(startdto, TestContext.Current.CancellationToken);
            Assert.True(respcreate.Success);
            Assert.True(respcreate.Item != null);

            var respg = await apiservice.GetAsync(respcreate.Item.StorageKey, TestContext.Current.CancellationToken);
            Assert.True(respg.Success);
            Assert.True(respg.Item != null);

            // Invoke the method
            SendNotificationTask.Worker worker = new SendNotificationTask.Worker(
                SystemManager.ServiceProvider.GetRequiredService<NotifyMessageWorkService>());
            await worker.DoWork(new SendNotificationTask.Detail(), CancellationToken.None);

            CancellationTokenSource cts = new CancellationTokenSource();
            cts.CancelAfter(5000);
            while (!cts.Token.IsCancellationRequested)
            {
                var respTest = await apiservice.GetAsync(respcreate.Item.StorageKey, TestContext.Current.CancellationToken);
                if (respTest.Item.IsComplete)
                    break;
            }

            respg = await apiservice.GetAsync(respcreate.Item.StorageKey, TestContext.Current.CancellationToken);

            Assert.True(respg.Item.IsComplete);

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task NotificationSendTimerTests()
        {
            // Always call to start testing
            await StartTestAsync();

            var loggerFactory = SystemManager.ServiceProvider.GetRequiredService<ILoggerFactory>();
            var taskQueue = SystemManager.ServiceProvider.GetRequiredService<ITaskQueue>();

            var apiservice = SystemManager.ServiceProvider.GetRequiredService<INotifyMessageApiService>();

            var startdto = new NotifyMessageDto()
            {
                SenderType = SenderType.Email_TEXT,
                Body = "test",
                ToAddress = "test@servicebricks.com"
            };

            var respcreate = await apiservice.CreateAsync(startdto, TestContext.Current.CancellationToken);
            Assert.True(respcreate.Success);
            Assert.True(respcreate.Item != null);

            var respg = await apiservice.GetAsync(respcreate.Item.StorageKey, TestContext.Current.CancellationToken);
            Assert.True(respg.Success);
            Assert.True(respg.Item != null);

            var sendOptions = new OptionsWrapper<SendOptions>(new SendOptions());
            var timer = new SendNotificationTimer(
                SystemManager.ServiceProvider,
                SystemManager.ServiceProvider.GetRequiredService<ILoggerFactory>(),
                sendOptions);

            await timer.StartAsync(CancellationToken.None);

            CancellationTokenSource cts = new CancellationTokenSource();
            cts.CancelAfter(5000);

            while (!cts.IsCancellationRequested)
            {
                var respTest = await apiservice.GetAsync(respcreate.Item.StorageKey, TestContext.Current.CancellationToken);
                if (respTest.Item.IsComplete)
                    break;
            }

            await timer.StopAsync(CancellationToken.None);

            respg = await apiservice.GetAsync(respcreate.Item.StorageKey, TestContext.Current.CancellationToken);

            Assert.True(respg.Item.IsComplete);

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task ExampleEmailProviderTests()
        {
            // Always call to start testing
            await StartTestAsync();

            var loggerFactory = SystemManager.ServiceProvider.GetRequiredService<ILoggerFactory>();

            ExampleEmailProvider provider = new ExampleEmailProvider(loggerFactory);

            await provider.SendEmailAsync(new NotifyMessageDto()
            {
                Body = "test",
                Subject = "test",
                ToAddress = "test@servicebricks.com,test2@servicebricks.com",
                CcAddress = "test3@servicebricks.com,test4@servicebricks.com",
                BccAddress = "test5@servicebricks.com,test6@servicebricks.com",
            });

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task ExampleSmsProviderTests()
        {
            // Always call to start testing
            await StartTestAsync();

            var loggerFactory = SystemManager.ServiceProvider.GetRequiredService<ILoggerFactory>();

            ExampleSmsProvider provider = new ExampleSmsProvider(loggerFactory);

            await provider.SendSmsAsync(new NotifyMessageDto()
            {
                Body = "test",
                ToAddress = "1234567890",
            });

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task SendNotificationProcessTests()
        {
            // Always call to start testing
            await StartTestAsync();

            var loggerFactory = SystemManager.ServiceProvider.GetRequiredService<ILoggerFactory>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            SendNotificationProcess process = new SendNotificationProcess(new NotifyMessageDto()
            {
                ToAddress = "test1@servicebricks.com,test2@servicebricks.com",
                CcAddress = "test3@servicebricks.com,test4@servicebricks.com",
                BccAddress = "test5@servicebricks.com,test6@servicebricks.com",
                Body = "test",
                BodyHtml = "test",
                Subject = "test",
                Priority = "low",
                IsHtml = true,
                SenderType = SenderType.Email_TEXT
            });

            var resp = await businessRuleService.ExecuteProcessAsync(process, TestContext.Current.CancellationToken);

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task AddNotificationTests()
        {
            // Always call to start testing
            await StartTestAsync();

            IServiceCollection services = new ServiceCollection();
            var config = new ConfigurationBuilder().Build();

            services.AddServiceBricks(config);
            services.AddServiceBricksNotification(config);

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task CreateApplicationEmailRuleTests()
        {
            // Always call to start testing
            await StartTestAsync();

            CreateApplicationEmailRule rule = new CreateApplicationEmailRule(
                SystemManager.ServiceProvider.GetRequiredService<INotifyMessageApiService>(),
                SystemManager.ServiceProvider.GetRequiredService<IMapper>(),
                SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>());

            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new CreateApplicationEmailBroadcast(new ApplicationEmailDto()
            {
                ToAddress = "test1@servicebricks.com,test2@servicebricks.com",
                CcAddress = "test3@servicebricks.com,test4@servicebricks.com",
                BccAddress = "test5@servicebricks.com,test6@servicebricks.com",
                Body = "test",
                BodyHtml = "test",
                Subject = "test",
                Priority = "normal",
                IsHtml = true,
            });

            rule.ExecuteRule(context);

            await rule.ExecuteRuleAsync(context);

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task CreateApplicationSmsRuleTests()
        {
            // Always call to start testing
            await StartTestAsync();

            CreateApplicationSmsRule rule = new CreateApplicationSmsRule(
                SystemManager.ServiceProvider.GetRequiredService<INotifyMessageApiService>(),
                SystemManager.ServiceProvider.GetRequiredService<IMapper>(),
                SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>());

            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new CreateApplicationSmsBroadcast(new ApplicationSmsDto()
            {
                Message = "test",
                PhoneNumber = "1234567890",
            });

            rule.ExecuteRule(context);

            await rule.ExecuteRuleAsync(context);

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual Task SmtpOptionsTests()
        {
            SmtpOptions options = new SmtpOptions()
            {
                EmailEnableSsl = false,
                EmailPassword = "test",
                EmailPort = 25,
                EmailServer = "test",
                EmailUsername = "test"
            };

            return Task.CompletedTask;
        }

        [Fact]
        public virtual Task ModuleTests()
        {
            NotificationModule module = new NotificationModule();

            var dep = module.DependentModules;
            var vi = module.ViewAssemblies;

            return Task.CompletedTask;
        }

        [Fact]
        public virtual Task AddNotificationClientTests()
        {
            IServiceCollection services = new ServiceCollection();
            IConfiguration config = new ConfigurationBuilder().Build();

            services.AddServiceBricksNotificationClient(config);
            return Task.CompletedTask;
        }

        [Fact]
        public virtual Task AddNotificationClientForServiceTests()
        {
            IServiceCollection services = new ServiceCollection();
            IConfiguration config = new ConfigurationBuilder().Build();

            services.AddServiceBricksNotificationClientForService(config);
            return Task.CompletedTask;
        }

        [Fact]
        public virtual async Task SmtpEmailProviderTests()
        {
            // Always call to start testing
            await StartTestAsync();

            var loggerFactory = SystemManager.ServiceProvider.GetRequiredService<ILoggerFactory>();

            var options = new OptionsWrapper<SmtpOptions>(new SmtpOptions()
            {
                EmailEnableSsl = false,
                EmailPassword = "test",
                EmailPort = 25,
                EmailServer = "test",
                EmailUsername = "test"
            });
            SmtpEmailProvider provider = new SmtpEmailProvider(
                loggerFactory,
                options);

            await provider.SendEmailAsync(new NotifyMessageDto()
            {
                ToAddress = "test1@servicebricks.com,test2@servicebricks.com",
                CcAddress = "test3@servicebricks.com,test4@servicebricks.com",
                BccAddress = "test5@servicebricks.com,test6@servicebricks.com",
                Body = "test",
                BodyHtml = "test",
                Subject = "test",
                Priority = "high",
                IsHtml = true,
            });

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual Task SenderTypeTests()
        {
            SenderType senderType = new SenderType();
            senderType.Name = "test";
            senderType.Key = "test";

            var list = SenderType.GetAll();
            Assert.True(list.Count == 2);

            return Task.CompletedTask;
        }
    }
}