using MessagePack;
using Phantom.Common.Data.Instance;

namespace Phantom.Common.Data.Web.Instance;

[MessagePackObject]
public sealed record Instance(
	[property: Key(0)] Guid InstanceGuid,
	[property: Key(1)] InstanceConfiguration Configuration,
	[property: Key(2)] IInstanceStatus Status,
	[property: Key(3)] InstancePlayerCounts? PlayerCounts,
	[property: Key(4)] bool LaunchAutomatically
) {
	public static Instance Offline(Guid instanceGuid, InstanceConfiguration configuration, bool launchAutomatically = false) {
		return new Instance(instanceGuid, configuration, InstanceStatus.Offline, PlayerCounts: null, launchAutomatically);
	}
}
