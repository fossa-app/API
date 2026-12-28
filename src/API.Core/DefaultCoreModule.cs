using Autofac;
using Fossa.API.Core.Entities;
using Fossa.API.Core.Relationship;
using Fossa.API.Core.Services;
using Fossa.API.Core.Telemetry;
using Fossa.API.Core.TimeZone;
using TIKSN.Data;
using TIKSN.Data.BareEntityResolvers;
using TIKSN.Identity;

namespace Fossa.API.Core;

public class DefaultCoreModule : Module
{
#pragma warning disable MA0051 // Method is too long
  protected override void Load(ContainerBuilder builder)
#pragma warning restore MA0051 // Method is too long
  {
    RegisterIdentityGeneratorsAndBareEntityResolvers(builder);

    builder
      .RegisterType<SystemInitializer>()
      .AsImplementedInterfaces()
      .InstancePerLifetimeScope();

    builder
      .RegisterType<SystemPropertiesInitializer>()
      .AsImplementedInterfaces()
      .InstancePerLifetimeScope();

    builder
      .RegisterType<SystemLicenseInitializer>()
      .AsImplementedInterfaces()
      .InstancePerLifetimeScope();

    builder
      .RegisterType<CompanyLicenseInitializer>()
      .AsImplementedInterfaces()
      .InstancePerLifetimeScope();

    builder
      .RegisterType<SystemLicenseRetriever>()
      .AsImplementedInterfaces()
      .InstancePerLifetimeScope();

    builder
      .RegisterType<CompanyLicenseRetriever>()
      .AsImplementedInterfaces()
      .InstancePerLifetimeScope();

    builder
      .RegisterType<SystemLicenseMetricsRecorder>()
      .AsImplementedInterfaces()
      .SingleInstance();

    builder
      .RegisterType<CompanyLicenseMetricsRecorder>()
      .AsImplementedInterfaces()
      .SingleInstance();

    builder
      .RegisterType<CompanyLicenseCreator>()
      .AsImplementedInterfaces()
      .InstancePerLifetimeScope();

    builder
      .RegisterType<CertificateProvider>()
      .AsImplementedInterfaces()
      .InstancePerLifetimeScope();

    builder
      .RegisterType<RelationshipGraph>()
      .AsImplementedInterfaces()
      .InstancePerLifetimeScope();

    builder
      .RegisterType<DateTimeZoneProvider>()
      .AsImplementedInterfaces()
      .SingleInstance();

    builder
      .RegisterType<PostalCodeParser>()
      .AsImplementedInterfaces()
      .SingleInstance();
  }

  private static void RegisterIdentityGeneratorAndBareEntityResolver<TDataIdentity, TEntityIdentity, TDomainEntity>(ContainerBuilder builder)
     where TDomainEntity : ITenantEntity<TEntityIdentity, Guid>
    where TEntityIdentity : IEquatable<TEntityIdentity>
  {
    builder
      .RegisterType<MapperIdentityGenerator<TDataIdentity, TEntityIdentity>>()
      .AsImplementedInterfaces()
      .SingleInstance();

    builder
      .RegisterType<TenantBareEntityResolver<TDomainEntity, TEntityIdentity, Guid>>()
      .AsImplementedInterfaces()
      .InstancePerLifetimeScope();
  }

  private static void RegisterIdentityGeneratorsAndBareEntityResolvers(ContainerBuilder builder)
  {
    RegisterIdentityGeneratorAndBareEntityResolver<long, CompanyId, CompanyEntity>(builder);
    RegisterIdentityGeneratorAndBareEntityResolver<long, CompanySettingsId, CompanySettingsEntity>(builder);
    RegisterIdentityGeneratorAndBareEntityResolver<long, EmployeeId, EmployeeEntity>(builder);
    RegisterIdentityGeneratorAndBareEntityResolver<long, BranchId, BranchEntity>(builder);
    RegisterIdentityGeneratorAndBareEntityResolver<long, DepartmentId, DepartmentEntity>(builder);
  }
}
