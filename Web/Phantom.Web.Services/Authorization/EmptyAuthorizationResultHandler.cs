using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;

namespace Phantom.Web.Services.Authorization;

/// <summary>
/// All authorization is done inside Blazor views.
/// An empty implementation is needed to prevent the default implementation from requesting missing authentication services.
/// </summary>
sealed class EmptyAuthorizationResultHandler : IAuthorizationMiddlewareResultHandler {
	public Task HandleAsync(RequestDelegate next, HttpContext context, AuthorizationPolicy policy, PolicyAuthorizationResult authorizeResult) {
		return next(context);
	}
}
