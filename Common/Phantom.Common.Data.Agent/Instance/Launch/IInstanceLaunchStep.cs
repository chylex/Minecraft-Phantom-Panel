using System.Collections.Immutable;
using MessagePack;

namespace Phantom.Common.Data.Agent.Instance.Launch;

[MessagePackObject]
[UnionTag<InstanceLaunchStep.DownloadFile>(0)]
[UnionTag<InstanceLaunchStep.EditPropertiesFile>(1)]
public interface IInstanceLaunchStep {
	Task<TResult> Run<TResult>(IInstanceLaunchStepExecutor<TResult> executor);
}

public static class InstanceLaunchStep {
	[MessagePackObject]
	public sealed record DownloadFile(
		[property: Key(0)] FileDownloadInfo DownloadInfo,
		[property: Key(1)] IInstancePath Path
	) : IInstanceLaunchStep {
		public Task<TResult> Run<TResult>(IInstanceLaunchStepExecutor<TResult> executor) {
			return executor.DownloadFile(DownloadInfo, Path);
		}
	}
	
	[MessagePackObject]
	public sealed record EditPropertiesFile(
		[property: Key(0)] InstancePath.Local Path,
		[property: Key(1)] string Comment,
		[property: Key(2)] ImmutableDictionary<string, string> NewValues
	) : IInstanceLaunchStep {
		public Task<TResult> Run<TResult>(IInstanceLaunchStepExecutor<TResult> executor) {
			return executor.EditPropertiesFile(Path, Comment, NewValues);
		}
	}
}
