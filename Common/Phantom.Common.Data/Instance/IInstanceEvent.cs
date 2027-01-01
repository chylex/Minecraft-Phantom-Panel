using MessagePack;
using Phantom.Common.Data.Backups;

namespace Phantom.Common.Data.Instance;

[MessagePackObject]
[UnionTag<InstanceLaunchSucceededEvent>(0)]
[UnionTag<InstanceLaunchFailedEvent>(1)]
[UnionTag<InstanceCrashedEvent>(2)]
[UnionTag<InstanceStoppedEvent>(3)]
[UnionTag<InstanceBackupCompletedEvent>(4)]
public interface IInstanceEvent {
	void Accept(IInstanceEventVisitor visitor);
}

[MessagePackObject]
public sealed record InstanceLaunchSucceededEvent : IInstanceEvent {
	public void Accept(IInstanceEventVisitor visitor) {
		visitor.OnLaunchSucceeded(this);
	}
}

[MessagePackObject]
public sealed record InstanceLaunchFailedEvent([property: Key(0)] InstanceLaunchFailReason Reason) : IInstanceEvent {
	public void Accept(IInstanceEventVisitor visitor) {
		visitor.OnLaunchFailed(this);
	}
}

[MessagePackObject]
public sealed record InstanceCrashedEvent : IInstanceEvent {
	public void Accept(IInstanceEventVisitor visitor) {
		visitor.OnCrashed(this);
	}
}

[MessagePackObject]
public sealed record InstanceStoppedEvent : IInstanceEvent {
	public void Accept(IInstanceEventVisitor visitor) {
		visitor.OnStopped(this);
	}
}

[MessagePackObject]
public sealed record InstanceBackupCompletedEvent([property: Key(0)] BackupCreationResultKind Kind, [property: Key(1)] BackupCreationWarnings Warnings) : IInstanceEvent {
	public void Accept(IInstanceEventVisitor visitor) {
		visitor.OnBackupCompleted(this);
	}
}

public static class InstanceEvent {
	public static readonly IInstanceEvent LaunchSucceeded = new InstanceLaunchSucceededEvent();
	public static readonly IInstanceEvent Crashed = new InstanceCrashedEvent();
	public static readonly IInstanceEvent Stopped = new InstanceStoppedEvent();
}
