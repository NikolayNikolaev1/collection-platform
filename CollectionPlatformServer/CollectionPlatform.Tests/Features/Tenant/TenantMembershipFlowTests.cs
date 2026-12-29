namespace CollectionPlatform.Tests.Features.Tenant;

using System.Net;
using System.Net.Http.Json;
using CollectionPlatform.Api.Features.Account;
using CollectionPlatform.Api.Features.Account.TenantInvitationList;
using CollectionPlatform.Api.Features.Tenant;
using CollectionPlatform.Api.Features.Tenant.TenantMembership;
using CollectionPlatform.Tests;

public sealed class TenantMembershipFlowTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory = factory;
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task MembershipFlow_InviteRespondListRoleUpdateAndLeave()
    {
        var ownerTokens = await AuthenticationTestHelpers.RegisterAsync(
            _client,
            AuthenticationTestHelpers.UniqueEmail());
        var memberEmail = AuthenticationTestHelpers.UniqueEmail();
        var memberTokens = await AuthenticationTestHelpers.RegisterAsync(_client, memberEmail);
        var tenant = await CreateTenantAsync(ownerTokens.AccessToken);

        using var inviteRequest = AuthenticationTestHelpers.Authorized(
            HttpMethod.Post,
            $"/api/tenants/{tenant.Id}/memberships",
            ownerTokens.AccessToken,
            new { email = memberEmail, role = "Member" });
        var inviteResponse = await _client.SendAsync(inviteRequest);
        Assert.Equal(HttpStatusCode.NoContent, inviteResponse.StatusCode);
        Assert.Equal(1, _factory.EmailSender.InviteCount(memberEmail));

        using var invitationsRequest = AuthenticationTestHelpers.Authorized(
            HttpMethod.Get,
            AccountRoutes.Invitations,
            memberTokens.AccessToken);
        var invitationsResponse = await _client.SendAsync(invitationsRequest);
        var invitations = await invitationsResponse.Content.ReadFromJsonAsync<List<TenantInvitationListResponse>>(AuthenticationTestHelpers.JsonOptions);
        Assert.NotNull(invitations);
        Assert.Contains(invitations, invitation => invitation.TenantId == tenant.Id);

        using var hiddenGet = AuthenticationTestHelpers.Authorized(
            HttpMethod.Get,
            $"/api/tenants/{tenant.Id}",
            memberTokens.AccessToken);
        var hiddenGetResponse = await _client.SendAsync(hiddenGet);
        Assert.Equal(HttpStatusCode.NotFound, hiddenGetResponse.StatusCode);

        using var respondRequest = AuthenticationTestHelpers.Authorized(
            HttpMethod.Post,
            $"/api/tenants/{tenant.Id}/memberships/respond",
            memberTokens.AccessToken,
            new { accepted = true });
        var respondResponse = await _client.SendAsync(respondRequest);
        Assert.Equal(HttpStatusCode.NoContent, respondResponse.StatusCode);

        using var listRequest = AuthenticationTestHelpers.Authorized(
            HttpMethod.Get,
            $"/api/tenants/{tenant.Id}/memberships",
            ownerTokens.AccessToken);
        var listResponse = await _client.SendAsync(listRequest);
        var members = await listResponse.Content.ReadFromJsonAsync<List<MembershipResponse>>(AuthenticationTestHelpers.JsonOptions);
        Assert.NotNull(members);
        Assert.Equal(2, members.Count);

        var member = members.Single(item => item.Email == memberEmail);
        using var roleRequest = AuthenticationTestHelpers.Authorized(
            HttpMethod.Put,
            $"/api/tenants/{tenant.Id}/memberships/{member.UserId}/role",
            ownerTokens.AccessToken,
            new { role = "Admin" });
        var roleResponse = await _client.SendAsync(roleRequest);
        Assert.Equal(HttpStatusCode.NoContent, roleResponse.StatusCode);

        using var leaveRequest = AuthenticationTestHelpers.Authorized(
            HttpMethod.Delete,
            $"/api/tenants/{tenant.Id}/memberships/{member.UserId}",
            memberTokens.AccessToken);
        var leaveResponse = await _client.SendAsync(leaveRequest);
        Assert.Equal(HttpStatusCode.NoContent, leaveResponse.StatusCode);

        using var reinviteRequest = AuthenticationTestHelpers.Authorized(
            HttpMethod.Post,
            $"/api/tenants/{tenant.Id}/memberships",
            ownerTokens.AccessToken,
            new { email = memberEmail, role = "Member" });
        var reinviteResponse = await _client.SendAsync(reinviteRequest);
        Assert.Equal(HttpStatusCode.NoContent, reinviteResponse.StatusCode);
    }

    [Fact]
    public async Task MembershipRemove_ReturnsForbidden_WhenOwnerTriesToLeave()
    {
        var ownerEmail = AuthenticationTestHelpers.UniqueEmail();
        var ownerTokens = await AuthenticationTestHelpers.RegisterAsync(_client, ownerEmail);
        var tenant = await CreateTenantAsync(ownerTokens.AccessToken);

        using var listRequest = AuthenticationTestHelpers.Authorized(
            HttpMethod.Get,
            $"/api/tenants/{tenant.Id}/memberships",
            ownerTokens.AccessToken);
        var listResponse = await _client.SendAsync(listRequest);
        var members = await listResponse.Content.ReadFromJsonAsync<List<MembershipResponse>>(AuthenticationTestHelpers.JsonOptions);
        Assert.NotNull(members);
        var owner = Assert.Single(members);

        using var leaveRequest = AuthenticationTestHelpers.Authorized(
            HttpMethod.Delete,
            $"/api/tenants/{tenant.Id}/memberships/{owner.UserId}",
            ownerTokens.AccessToken);
        var leaveResponse = await _client.SendAsync(leaveRequest);

        Assert.Equal(HttpStatusCode.Forbidden, leaveResponse.StatusCode);
    }

    [Fact]
    public async Task MembershipInvite_ReturnsNotFound_WhenEmailHasNoAccount()
    {
        var ownerTokens = await AuthenticationTestHelpers.RegisterAsync(
            _client,
            AuthenticationTestHelpers.UniqueEmail());
        var tenant = await CreateTenantAsync(ownerTokens.AccessToken);

        using var inviteRequest = AuthenticationTestHelpers.Authorized(
            HttpMethod.Post,
            $"/api/tenants/{tenant.Id}/memberships",
            ownerTokens.AccessToken,
            new { email = AuthenticationTestHelpers.UniqueEmail(), role = "Member" });
        var inviteResponse = await _client.SendAsync(inviteRequest);

        Assert.Equal(HttpStatusCode.NotFound, inviteResponse.StatusCode);
    }

    [Fact]
    public async Task TenantUpdate_ReturnsForbidden_WhenCallerIsMember()
    {
        var ownerTokens = await AuthenticationTestHelpers.RegisterAsync(
            _client,
            AuthenticationTestHelpers.UniqueEmail());
        var memberEmail = AuthenticationTestHelpers.UniqueEmail();
        var memberTokens = await AuthenticationTestHelpers.RegisterAsync(_client, memberEmail);
        var tenant = await CreateTenantAsync(ownerTokens.AccessToken);

        using var inviteRequest = AuthenticationTestHelpers.Authorized(
            HttpMethod.Post,
            $"/api/tenants/{tenant.Id}/memberships",
            ownerTokens.AccessToken,
            new { email = memberEmail, role = "Member" });
        await _client.SendAsync(inviteRequest);

        using var respondRequest = AuthenticationTestHelpers.Authorized(
            HttpMethod.Post,
            $"/api/tenants/{tenant.Id}/memberships/respond",
            memberTokens.AccessToken,
            new { accepted = true });
        await _client.SendAsync(respondRequest);

        using var updateRequest = AuthenticationTestHelpers.Authorized(
            HttpMethod.Put,
            $"/api/tenants/{tenant.Id}",
            memberTokens.AccessToken,
            new { name = AuthenticationTestHelpers.UniqueTenantName() });
        var updateResponse = await _client.SendAsync(updateRequest);

        Assert.Equal(HttpStatusCode.Forbidden, updateResponse.StatusCode);
    }

    [Fact]
    public async Task TenantDelete_RemovesTenant_WhenCallerIsOwner()
    {
        var ownerTokens = await AuthenticationTestHelpers.RegisterAsync(
            _client,
            AuthenticationTestHelpers.UniqueEmail());
        var tenant = await CreateTenantAsync(ownerTokens.AccessToken);

        using var deleteRequest = AuthenticationTestHelpers.Authorized(
            HttpMethod.Delete,
            $"/api/tenants/{tenant.Id}",
            ownerTokens.AccessToken);
        var deleteResponse = await _client.SendAsync(deleteRequest);
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        using var getRequest = AuthenticationTestHelpers.Authorized(
            HttpMethod.Get,
            $"/api/tenants/{tenant.Id}",
            ownerTokens.AccessToken);
        var getResponse = await _client.SendAsync(getRequest);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    private async Task<TenantResponse> CreateTenantAsync(string accessToken)
    {
        using var request = AuthenticationTestHelpers.Authorized(
            HttpMethod.Post,
            TenantRoutes.Create,
            accessToken,
            new { name = AuthenticationTestHelpers.UniqueTenantName() });
        var response = await _client.SendAsync(request);
        response.EnsureSuccessStatusCode();
        var tenant = await response.Content.ReadFromJsonAsync<TenantResponse>(AuthenticationTestHelpers.JsonOptions);
        Assert.NotNull(tenant);
        return tenant;
    }
}
