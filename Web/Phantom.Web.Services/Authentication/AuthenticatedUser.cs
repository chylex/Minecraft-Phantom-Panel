using System.Collections.Immutable;
using Phantom.Common.Data.Web.Users;

namespace Phantom.Web.Services.Authentication;

public sealed record AuthenticatedUser(User User, ImmutableArray<byte> Token);
