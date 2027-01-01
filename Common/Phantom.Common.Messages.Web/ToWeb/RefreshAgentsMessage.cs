using System.Collections.Immutable;
using MessagePack;
using Phantom.Common.Data.Web.Agent;

namespace Phantom.Common.Messages.Web.ToWeb;

[MessagePackObject]
public sealed record RefreshAgentsMessage(
	[property: Key(0)] ImmutableArray<Agent> Agents
) : IMessageToWeb;
