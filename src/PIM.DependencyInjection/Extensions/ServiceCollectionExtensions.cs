using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PIM.Core.Abstractions;
using PIM.Core.Constants;
using PIM.Data;
using PIM.DependencyInjection.Catalog;
using PIM.DependencyInjection.Countries;
using PIM.DependencyInjection.Stakeholders;
using PIM.Models.Stakeholders.Parties;
using PIM.Models.Stakeholders.Parties.DTO;
using PIM.Services.Entities.Validation;
using PIM.Web.Models;
using Regira.Entities.DependencyInjection.Extensions;
using Regira.Entities.DependencyInjection.Validators;
using Regira.Entities.Mapping.Mapster;
using Regira.System.Hosting.Background.DependencyInjection;

namespace PIM.DependencyInjection.Extensions;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddPimServices(IConfiguration config, PimAppTypes pimAppType)
        {
            var sqlServerConnectionString = config["ConnectionStrings:SqlServer:PIM"];
            var sqliteConnectionString = config["ConnectionStrings:Sqlite:PIM"];

            services
                .AddHttpContextAccessor()
                // AppContexts
                .AddScoped<IAppContext>(_ => new PimAppContext { AppType = pimAppType })
                .AddScoped<ICultureContext, CultureContext>()
                .AddScoped<IUserContext, UserContext>()
                // DbContext
                .AddDbContext<PimDbContext>(options =>
                {
                    // Primer/normalizer/auto-truncate interceptors + the UTC date convention are auto-wired by
                    // UseEntities<PimDbContext>().UseDefaults() below (same context type → the wiring applies).
                    var dbBuilder = !string.IsNullOrWhiteSpace(sqlServerConnectionString)
                        ? options.UseSqlServer(sqlServerConnectionString, db => db.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery))
                        : options.UseSqlite(sqliteConnectionString, db => db.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery));
                    dbBuilder
                        .ConfigureWarnings(w => w
                            .Ignore(CoreEventId.NavigationBaseIncludeIgnored)
                            // Product/Party/Facet are IArchivable aggregate parents with required dependents
                            // (ProductComponent, PartyRelationship, FacetLink, ...). Archiving a parent taking its
                            // children along is the intent, and none of those dependents is separately registered,
                            // so no list can report a count its own page does not contain.
                            .Ignore(CoreEventId.PossibleIncorrectRequiredNavigationWithQueryFilterInteractionWarning));
                })
                .AddEntityServices(config);
            return services;
        }

        public IServiceCollection AddEntityServices(IConfiguration config)
        {
            services
                // Background work the reactors below queue (product search content)
                .UseBackgroundQueue()
                .UseEntities<PimDbContext>(options =>
                {
                    options.UseDefaults();
                    // no default page size: a request without one gets every row, up to the library's maximum of 1,000
                    options.SetPageSize();
                    // every entity with a start and an end date (parties)
                    options.AddValidator<StartEndDateValidator>();
                    options.UseMapsterMapping(cfg =>
                    {
                        cfg.ForType<Party, PartyDto>()
                            .MapWith(src => (src as Person) != null
                                ? (src as Person).Adapt<PersonDto>()!
                                : (src as Organization).Adapt<OrganizationDto>()!);
                        cfg.ForType<PartyInputDto, Party>()
                            .MapWith(src => (src as PersonInputDto) != null
                                ? (src as PersonInputDto).Adapt<Person>()!
                                : (src as OrganizationInputDto).Adapt<Organization>()!);
                    });
                })
                .AddCountries()
                .AddCatalog()
                .AddStakeholders();

            return services;
        }
    }
}