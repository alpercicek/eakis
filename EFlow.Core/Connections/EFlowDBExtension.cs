using Microsoft.Extensions.DependencyInjection;
using NHibernate.Cfg;
using NHibernate.Mapping.ByCode;
using NHibernate.Cfg.MappingSchema;
using NHibernate.Dialect;
using Microsoft.Extensions.Configuration;
using System.Collections;
using System;
using System.Collections.Generic;
using FluentNHibernate.Cfg.Db;
using FluentNHibernate.Cfg;

namespace EFlow.DBConnector
{
    public static class EFlowConnection
    {
        public static IServiceCollection AddNHibernate(this IServiceCollection services, IConfiguration cfg, IEnumerable<Type> types)
        {
            string connectionString = cfg.GetConnectionString("DefaultConnection");

            //var mapper = new ModelMapper();
            //mapper.AddMappings(types);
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

            var configuration = Fluently.Configure()
                .Database(MsSqlConfiguration.MsSql2012.ConnectionString(connectionString).ShowSql())
                .Mappings(m => m.FluentMappings.AddFromAssemblyOf<Users>())
                .ExposeConfiguration(cfg => new SchemaExport(cfg).Create(false, false));

            var sessionFactory = configuration.BuildSessionFactory();
            
            services.AddSingleton(sessionFactory);
            services.AddScoped(factory => sessionFactory.OpenSession());
            
            //all repository pattern register
            // Assembly.GetExecutingAssembly().GetTypes().Where(x => x.Name.Contains("Repository") && x.FullName != "EFlow.DBConnector.IEFlowDBRepository").ToList()
            //.ForEach((repository) =>
            //{
            //    services.AddScoped(typeof(IEFlowDBRepository<>), repository);
            //});

            return services;
        }
    }
}