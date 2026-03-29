using System.Linq;
using System.Web;
using Autofac;
using Autofac.Integration.WebApi;
using System.Reflection;
using System.Web.Http;
using ItjobCafeApi.FeedsData.Infrastracture;
using ItjobCafeApi.FeedsData.Repositories;
using ItjobCafeApi.Providers;
using ItjobCafeApi.Providers.PaymentProvider;
using ItjobCafeApi.FeedsData.Repositories.PaymentRepository;

namespace ItjobCafeApi
{
    public class AutofacConfig
    {
        public static IContainer Container;

        public static void Initialize(HttpConfiguration config)
        {
            Initialize(config, RegisterServices(new ContainerBuilder()));
        }

        
        public static void Initialize(HttpConfiguration config, IContainer container)
        {
            config.DependencyResolver = new AutofacWebApiDependencyResolver(container);
        }

        private static IContainer RegisterServices(ContainerBuilder builder)
        {
            //Register your Web API controllers.  
            builder.RegisterApiControllers(Assembly.GetExecutingAssembly());
            #region Connection Factories         
                    builder.RegisterType<ConnectionFactory>()
                           .As<IConnectionFactory>()
                           .InstancePerRequest();
                    builder.RegisterType<logConnectionFactory>()
                          .As<ILogConnectonFactory>()
                          .InstancePerRequest();
                    builder.RegisterType<ItjobCafeConnectionFactory>()
                       .As<IItjobCafeConnectonFactory>()
                       .InstancePerRequest();
                    builder.RegisterType<Jobs4allConnectionFactory>()
                      .As<IJobs4allConnectionFactory>()
                      .InstancePerRequest();

                    builder.RegisterType<AlertServerConnectionFactory>()
                     .As<IAlertServerConnectionFactory>()
                     .InstancePerRequest();


            builder.RegisterType<GodaddyTserverConnectionString>()
                    .As<IGodaddyTserverConnectionString>()
                    .InstancePerRequest();
            #endregion
            builder.RegisterType<DashBoardRepository>()
                   .As<IDashBoardRepository>()
                   .InstancePerRequest();
            builder.RegisterType<DashBoardProvider>()
                  .As<IDashBoardProvider>()
                  .InstancePerRequest();
            builder.RegisterType<JobSearchRepository>()
                  .As<IJobSearchRepository>()
                  .InstancePerRequest();
            builder.RegisterType<JobSearchProvider>()
                     .As<IJobSearchProvider>()
                     .InstancePerRequest();
            builder.RegisterType<LoggerProvider>()
                    .As<ILoggerProvider>()
                    .InstancePerRequest();
            builder.RegisterType<JobSeekerProvider>()
                    .As<IJobSeekerProvider>()
                    .InstancePerRequest(); 
            builder.RegisterType<JobSeekerRepository>()
                .As<IJobSeekerRepository>()
                .InstancePerRequest();
            // Blogs Management
            builder.RegisterType<BlogAdminProvider>()
                   .As<IBlogAdminProvider>()
                   .InstancePerRequest();
            builder.RegisterType<BlogsAdminRepository>()
                .As<IBlogAdminRepository>()
                .InstancePerRequest();
            builder.RegisterType<GetAllArticlesRepository>()
             .As<IGetAllArticlesRepository>()
             .InstancePerRequest();

            builder.RegisterType<GetAllArticlesProvider>()
             .As<IGetAllArticlesProvider>()
             .InstancePerRequest();

            builder.RegisterType<GetArticleDetailsRepository>()
              .As<IGetArticlesDetailsRepository>()
              .InstancePerRequest();
            builder.RegisterType<GetIndividualArticleDetailsProvider>()
            .As<IGetArticlesDetailsProvider>()
            .InstancePerRequest();

            builder.RegisterType<UnsubScribeRepository>()
             .As<IUnsubScribeRepository>()
             .InstancePerRequest();
            builder.RegisterType<UnsubScribeProvider>()
            .As<IUnSubScribeProvider>()
            .InstancePerRequest();

            builder.RegisterType<ResumeSearchRepository>()
              .As<IResumeSearchRepository>().InstancePerRequest();

            builder.RegisterType<ResumeSearchProvider>()
                .As<IResumeSearchProvider>().InstancePerRequest();

            builder.RegisterType<ProfileSearchRepository>()
                .As<IProfileSearchRepository>()
                .InstancePerRequest();


            builder.RegisterType<ProfileSearchProvider>()
                .As<IProfileSearchProvider>()
                .InstancePerRequest();

            



            #region  Payment management


            builder.RegisterType<PaymentProvider>()
                 .As<IPaymentProvider>()
                 .InstancePerRequest();
            builder.RegisterType<PaymentRepository>()
                .As<IPaymentRepository>()
                .InstancePerRequest();

            #endregion

            #region Resume Management

            builder.RegisterType<ResumeManagementRepository>()
                   .As<IResumeManagementRepository>()
                   .InstancePerRequest();
                builder.RegisterType<ResumeManagementProvider>()
                       .As<IResumeManagementProvider>()
                       .InstancePerRequest();
            #endregion

            #region jobPost

            builder.RegisterType<JobPostRepository>()
                   .As<IJobPostRepository>()
                   .InstancePerRequest();
            builder.RegisterType<JobPostProvider>()
                   .As<IJobPostProvider>()
                   .InstancePerRequest();
            #endregion


            Container = builder.Build();
            return Container;
        }

    }
}