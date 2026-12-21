using System.Security.Claims;
using Phantom.Common.Data.Web.Users;

namespace Phantom.Web.Services.Authentication;

sealed class CustomClaimsPrincipal : ClaimsPrincipal {
	internal AuthenticatedUser AuthenticatedUser { get; }
	
	internal CustomClaimsPrincipal(AuthenticatedUser authenticatedUser) : base(GetIdentity(authenticatedUser.User)) {
		AuthenticatedUser = authenticatedUser;
	}
	
	private static ClaimsIdentity GetIdentity(User user) {
		var identity = new ClaimsIdentity("Phantom");
		identity.AddClaim(new Claim(ClaimTypes.Name, user.Name));
		return identity;
	}
}
