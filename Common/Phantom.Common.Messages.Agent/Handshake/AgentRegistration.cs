using System.Collections.Immutable;
using MessagePack;
using Phantom.Common.Data.Agent;
using Phantom.Common.Data.Java;

namespace Phantom.Common.Messages.Agent.Handshake;

[MessagePackObject]
public sealed record AgentRegistration(
	[property: Key(0)] AgentInfo AgentInfo,
	[property: Key(1)] ImmutableArray<TaggedJavaRuntime> JavaRuntimes
);
