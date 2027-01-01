using System.Collections.Immutable;
using MessagePack;
using Phantom.Common.Data.Web.Users;
using Phantom.Utils.Actor;

namespace Phantom.Common.Messages.Web.ToController;

[MessagePackObject]
public sealed record GetRolesMessage : IMessageToController, ICanReply<ImmutableArray<RoleInfo>>;
