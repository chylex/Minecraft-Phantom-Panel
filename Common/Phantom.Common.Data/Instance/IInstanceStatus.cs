using MessagePack;

namespace Phantom.Common.Data.Instance;

[MessagePackObject]
[UnionTag<InstanceIsOffline>(0)]
[UnionTag<InstanceIsInvalid>(1)]
[UnionTag<InstanceIsNotRunning>(2)]
[UnionTag<InstanceIsDownloading>(3)]
[UnionTag<InstanceIsLaunching>(4)]
[UnionTag<InstanceIsRunning>(5)]
[UnionTag<InstanceIsBackingUp>(6)]
[UnionTag<InstanceIsRestarting>(7)]
[UnionTag<InstanceIsStopping>(8)]
[UnionTag<InstanceIsFailed>(9)]
public interface IInstanceStatus;

[MessagePackObject]
public sealed record InstanceIsOffline : IInstanceStatus;

[MessagePackObject]
public sealed record InstanceIsInvalid([property: Key(0)] string Reason) : IInstanceStatus;

[MessagePackObject]
public sealed record InstanceIsNotRunning : IInstanceStatus;

[MessagePackObject]
public sealed record InstanceIsDownloading([property: Key(0)] byte? Progress) : IInstanceStatus;

[MessagePackObject]
public sealed record InstanceIsLaunching : IInstanceStatus;

[MessagePackObject]
public sealed record InstanceIsRunning([property: Key(0)] RamAllocationUnits MemoryAllocation) : IInstanceStatus;

[MessagePackObject]
public sealed record InstanceIsBackingUp : IInstanceStatus;

[MessagePackObject]
public sealed record InstanceIsRestarting : IInstanceStatus;

[MessagePackObject]
public sealed record InstanceIsStopping : IInstanceStatus;

[MessagePackObject]
public sealed record InstanceIsFailed([property: Key(0)] InstanceLaunchFailReason Reason) : IInstanceStatus;

public static class InstanceStatus {
	public static readonly IInstanceStatus Offline = new InstanceIsOffline();
	public static readonly IInstanceStatus NotRunning = new InstanceIsNotRunning();
	public static readonly IInstanceStatus Launching = new InstanceIsLaunching();
	public static readonly IInstanceStatus BackingUp = new InstanceIsBackingUp();
	public static readonly IInstanceStatus Restarting = new InstanceIsRestarting();
	public static readonly IInstanceStatus Stopping = new InstanceIsStopping();
	
	public static IInstanceStatus Invalid(string reason) => new InstanceIsInvalid(reason);
	public static IInstanceStatus Running(RamAllocationUnits memoryAllocation) => new InstanceIsRunning(memoryAllocation);
	public static IInstanceStatus Downloading(byte? progress) => new InstanceIsDownloading(progress);
	public static IInstanceStatus Failed(InstanceLaunchFailReason reason) => new InstanceIsFailed(reason);
	
	public static bool IsLaunching(this IInstanceStatus status) {
		return status is InstanceIsDownloading or InstanceIsLaunching or InstanceIsRestarting;
	}
	
	public static bool IsRunning(this IInstanceStatus status) {
		return status is InstanceIsRunning or InstanceIsBackingUp;
	}
	
	public static bool IsStopping(this IInstanceStatus status) {
		return status is InstanceIsStopping;
	}
	
	public static bool CanLaunch(this IInstanceStatus status) {
		return status is InstanceIsNotRunning or InstanceIsFailed;
	}
	
	public static bool CanStop(this IInstanceStatus status) {
		return status.IsRunning() || status.IsLaunching();
	}
	
	public static bool CanSendCommand(this IInstanceStatus status) {
		return status.IsRunning();
	}
}
