using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using FluentNHibernate.Cfg.Db;
using FluentNHibernate.Cfg;
using NHibernate.Tool.hbm2ddl;
using EFlow.Domain.Map;

namespace EFlow.Infrastructure.Database
{
    public static class EFlowConnectionExtension
    {
        public static IServiceCollection AddNHibernate(this IServiceCollection services, IConfiguration cfg)
        {
            string connectionString = cfg.GetConnectionString("DefaultConnection");

            #region Model mapper
            //var mapper = new ModelMapper();
            //mapper.AddMappings(typeof(UsersMap).Assembly.GetExportedTypes());
            //HbmMapping domainMapping = mapper.CompileMappingForAllExplicitlyAddedEntities();

            //var configuration = new Configuration();
            //configuration.DataBaseIntegration(c =>
            //{
            //    c.Dialect<MsSql2012Dialect>();
            //    c.ConnectionString = connectionString;
            //    c.KeywordsAutoImport = Hbm2DDLKeyWords.AutoQuote;
            //    c.SchemaAction = SchemaAutoAction.Validate;
            //    c.LogFormattedSql = true;
            //    c.LogSqlInConsole = true;
            //});

            //configuration.AddMapping(domainMapping);
            #endregion
            var configuration = Fluently.Configure()
                .Database(MsSqlConfiguration.MsSql2012.ConnectionString(connectionString).ShowSql())
                .Mappings(m => m.FluentMappings.AddFromAssemblyOf<UsersMap>()
                                               .AddFromAssemblyOf<PackageMap>()
                                               .AddFromAssemblyOf<DiagramGroupMap>()
                                               .AddFromAssemblyOf<MailGroupMap>()
                                               .AddFromAssemblyOf<DiagramMap>())
                .ExposeConfiguration(cfg => new SchemaExport(cfg).Create(false, false));

            var sessionFactory = configuration.BuildSessionFactory();
            
            services.AddSingleton(sessionFactory);
            services.AddScoped(factory => sessionFactory.OpenSession());
            
            return services;
        }
    }
}