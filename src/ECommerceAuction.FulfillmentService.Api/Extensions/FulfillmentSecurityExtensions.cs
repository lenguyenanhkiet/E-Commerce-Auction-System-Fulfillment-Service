using System.Security.Claims;
using System.Text;
using ECommerceAuction.FulfillmentService.Api.Authentication;
using ECommerceAuction.FulfillmentService.Api.Authorization;
using ECommerceAuction.FulfillmentService.Application.Abstractions.Security;
using ECommerceAuction.FulfillmentService.Application.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;

namespace ECommerceAuction.FulfillmentService.Api.Extensions;

public static class FulfillmentSecurityExtensions
{
    public static IServiceCollection AddFulfillmentSecurity(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        UserJwtOptions userOptions = configuration
            .GetSection(UserJwtOptions.SectionName)
            .Get<UserJwtOptions>() ?? new UserJwtOptions();

        ServiceJwtOptions serviceOptions = configuration
            .GetSection(ServiceJwtOptions.SectionName)
            .Get<ServiceJwtOptions>() ?? new ServiceJwtOptions();

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IServiceCallerContext, ServiceCallerContext>();
        services.AddScoped<IDataScopeGuard, FulfillmentDataScopeGuard>();
        services.AddScoped<IActorContextAccessor, ActorContextAccessor>();

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = FulfillmentAuthenticationSchemes.UserJwt;
            options.DefaultChallengeScheme = FulfillmentAuthenticationSchemes.UserJwt;
        })
        .AddJwtBearer(FulfillmentAuthenticationSchemes.UserJwt, options =>
        {
            ConfigureJwtBearer(
                options,
                userOptions.Issuer,
                userOptions.Audience,
                userOptions.MetadataAddress,
                userOptions.SymmetricSigningKey,
                userOptions.RequireHttpsMetadata);

            options.Events = BuildTokenUseEvents(
                expectedTokenUse: "user",
                rejectUserClaims: false);
        })
        .AddJwtBearer(FulfillmentAuthenticationSchemes.ServiceJwt, options =>
        {
            ConfigureJwtBearer(
                options,
                serviceOptions.Issuer,
                serviceOptions.Audience,
                serviceOptions.MetadataAddress,
                serviceOptions.SymmetricSigningKey,
                serviceOptions.RequireHttpsMetadata);

            options.Events = BuildTokenUseEvents(
                expectedTokenUse: "service",
                rejectUserClaims: true);
        });

        services.AddSingleton<IAuthorizationPolicyProvider, PrivilegePolicyProvider>();
        services.AddScoped<IAuthorizationHandler, PrivilegeAuthorizationHandler>();
        services.AddScoped<IAuthorizationHandler, ServiceScopeAuthorizationHandler>();

        services.AddAuthorization(options =>
        {
            options.AddPolicy(FulfillmentPolicies.UserToken, policy =>
            {
                policy.AuthenticationSchemes.Add(FulfillmentAuthenticationSchemes.UserJwt);
                policy.RequireAuthenticatedUser();
                policy.RequireClaim(FulfillmentClaimTypes.TokenUse, "user");
            });

            options.AddPolicy(FulfillmentPolicies.ServiceToken, policy =>
            {
                policy.AuthenticationSchemes.Add(FulfillmentAuthenticationSchemes.ServiceJwt);
                policy.RequireAuthenticatedUser();
                policy.RequireClaim(FulfillmentClaimTypes.TokenUse, "service");
            });

            AddServicePolicy(
                options,
                FulfillmentPolicies.CommerceInventoryRead,
                FulfillmentServiceClients.Commerce,
                FulfillmentServiceScopes.CommerceInventoryRead);

            AddServicePolicy(
                options,
                FulfillmentPolicies.CommerceInventoryWrite,
                FulfillmentServiceClients.Commerce,
                FulfillmentServiceScopes.CommerceInventoryWrite);

            AddServicePolicy(
                options,
                FulfillmentPolicies.CommerceShippingRead,
                FulfillmentServiceClients.Commerce,
                FulfillmentServiceScopes.CommerceShippingRead);

            AddServicePolicy(
                options,
                FulfillmentPolicies.CommerceRecoveryWrite,
                FulfillmentServiceClients.Commerce,
                FulfillmentServiceScopes.CommerceRecoveryWrite);

            AddServicePolicy(
                options,
                FulfillmentPolicies.AuctionInventoryRead,
                FulfillmentServiceClients.Auction,
                FulfillmentServiceScopes.AuctionInventoryRead);

            AddServicePolicy(
                options,
                FulfillmentPolicies.AuctionInventoryWrite,
                FulfillmentServiceClients.Auction,
                FulfillmentServiceScopes.AuctionInventoryWrite);
        });

        return services;
    }

    private static void AddServicePolicy(
        AuthorizationOptions options,
        string policyName,
        string clientId,
        string scope)
    {
        options.AddPolicy(policyName, policy =>
        {
            policy.AuthenticationSchemes.Add(FulfillmentAuthenticationSchemes.ServiceJwt);
            policy.RequireAuthenticatedUser();
            policy.AddRequirements(new ServiceScopeRequirement(clientId, scope));
        });
    }

    private static void ConfigureJwtBearer(
        JwtBearerOptions options,
        string issuer,
        string audience,
        string? metadataAddress,
        string? symmetricSigningKey,
        bool requireHttpsMetadata)
    {
        options.MapInboundClaims = false;
        options.RequireHttpsMetadata = requireHttpsMetadata;
        options.MetadataAddress = string.IsNullOrWhiteSpace(metadataAddress)
            ? null
            : metadataAddress;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,
            ValidateAudience = true,
            ValidAudience = audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ClockSkew = TimeSpan.FromMinutes(1),
            NameClaimType = ClaimTypes.NameIdentifier,
            RoleClaimType = FulfillmentClaimTypes.Role
        };

        if (!string.IsNullOrWhiteSpace(symmetricSigningKey))
        {
            options.TokenValidationParameters.IssuerSigningKey =
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(symmetricSigningKey));
        }
    }

    private static JwtBearerEvents BuildTokenUseEvents(
        string expectedTokenUse,
        bool rejectUserClaims)
    {
        return new JwtBearerEvents
        {
            OnTokenValidated = context =>
            {
                string? tokenUse = context.Principal?.FindFirstValue(
                    FulfillmentClaimTypes.TokenUse);

                if (!string.Equals(tokenUse, expectedTokenUse, StringComparison.Ordinal))
                {
                    context.Fail($"Expected token_use={expectedTokenUse}.");
                    return Task.CompletedTask;
                }

                if (rejectUserClaims && context.Principal is not null)
                {
                    bool hasForbiddenUserClaims = context.Principal.Claims.Any(claim =>
                        claim.Type is FulfillmentClaimTypes.Role or FulfillmentClaimTypes.Privilege);

                    if (hasForbiddenUserClaims)
                    {
                        context.Fail("Service token must not contain user role/privilege claims.");
                    }
                }

                return Task.CompletedTask;
            }
        };
    }
}
