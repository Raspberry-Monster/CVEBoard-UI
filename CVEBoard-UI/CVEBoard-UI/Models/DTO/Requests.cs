using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace CVEBoard_UI.Models.DTO
{
    public record AffectedVersionRequest(string versionExpression);
    public record ChangePasswordRequest(string oldPassword, string newPassword);
    public record ProjectDependencyRequest(long id, string version);
    public record DependencyRequest(string name, string description);
    public record ProjectRequest(string name, string description);
    public record SetAffectedVersionsRequest(List<AffectedVersionRequest> affectedVersions);
    public record UpdateUserInfoRequest(string nickName);
    public record UserLoginRequest(string userName, string password);
    public record UserRegisterRequest(string userName, string nickName, string password);
    public record VulnerabilityRequest(long componentId, string cveId, string title, string description, string severity);
}
