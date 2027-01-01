using MessagePack;

namespace Phantom.Common.Data.Agent.Instance.Stop;

[MessagePackObject]
[UnionTag<InstanceStopStep.Wait>(0)]
[UnionTag<InstanceStopStep.SendToStandardInput>(1)]
public interface IInstanceStopStep {
	Task<TResult> Run<TResult>(IInstanceStopStepExecutor<TResult> executor);
}

public static class InstanceStopStep {
	[MessagePackObject]
	public sealed record Wait(
		[property: Key(0)] TimeSpan Duration
	) : IInstanceStopStep {
		public Task<TResult> Run<TResult>(IInstanceStopStepExecutor<TResult> executor) {
			return executor.Wait(Duration);
		}
	}
	
	[MessagePackObject]
	public sealed record SendToStandardInput(
		[property: Key(0)] IInstanceValue Line
	) : IInstanceStopStep {
		public Task<TResult> Run<TResult>(IInstanceStopStepExecutor<TResult> executor) {
			return executor.SendToStandardInput(Line);
		}
	}
}
