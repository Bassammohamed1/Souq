using DomainLayer.Models;
using FakeItEasy;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace SouqTests.UnitTests.Services;

internal static class IdentityTestManagerFactory
{
    public static UserManager<AppUser> CreateUserManager()
    {
        var store = A.Fake<IUserStore<AppUser>>();
        return A.Fake<UserManager<AppUser>>(options => options.WithArgumentsForConstructor(() => new UserManager<AppUser>(
            store,
            Options.Create(new IdentityOptions()),
            A.Fake<IPasswordHasher<AppUser>>(),
            Array.Empty<IUserValidator<AppUser>>(),
            Array.Empty<IPasswordValidator<AppUser>>(),
            A.Fake<ILookupNormalizer>(),
            new IdentityErrorDescriber(),
            new ServiceCollection().AddLogging().AddMetrics().BuildServiceProvider(),
            NullLogger<UserManager<AppUser>>.Instance)));
    }

    public static RoleManager<IdentityRole> CreateRoleManager()
    {
        var store = A.Fake<IRoleStore<IdentityRole>>();
        var manager = new RoleManager<IdentityRole>(
            store,
            Array.Empty<IRoleValidator<IdentityRole>>(),
            A.Fake<ILookupNormalizer>(),
            new IdentityErrorDescriber(),
            NullLogger<RoleManager<IdentityRole>>.Instance);

        return A.Fake<RoleManager<IdentityRole>>(options => options.Wrapping(manager));
    }
}
