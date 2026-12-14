using TIKSN.Data;

namespace Fossa.API.Core.Entities;

public record CompanySettingsEntity(
    CompanySettingsId ID,
    Guid TenantID,
    CompanyId CompanyId,
    ColorSchemeId ColorSchemeId) : ITenantEntity<CompanySettingsId, Guid>;
