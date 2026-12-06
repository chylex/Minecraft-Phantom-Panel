using System.Collections.Immutable;

namespace Phantom.Agent.Services.Instances.Launch;

sealed class InstanceRestartTracker {
	private const int MaximumConsecutiveRestarts = 3;
	private static readonly TimeSpan MaximumTimeBetweenRestarts = TimeSpan.FromMinutes(1);
	
	public static InstanceRestartTracker JustRestarted(InstanceRestartTracker? tracker) {
		return (tracker ?? new InstanceRestartTracker(ImmutableList<DateTime>.Empty)).JustRestarted();
	}
	
	private readonly ImmutableList<DateTime> recentRestartTimes;
	
	private InstanceRestartTracker(ImmutableList<DateTime> recentRestartTimes) {
		this.recentRestartTimes = recentRestartTimes;
	}
	
	public int ConsecutiveRestartCount {
		get {
			int consecutiveRestartCount = 0;
			DateTime comparisonTime = DateTime.UtcNow;
			
			foreach (var recentRestartTime in recentRestartTimes) {
				if (comparisonTime - recentRestartTime < MaximumTimeBetweenRestarts) {
					consecutiveRestartCount++;
					comparisonTime = recentRestartTime;
				}
				else {
					break;
				}
			}
			
			return consecutiveRestartCount;
		}
	}
	
	public bool TooManyRestarts => ConsecutiveRestartCount > MaximumConsecutiveRestarts;
	
	private InstanceRestartTracker JustRestarted() {
		return new InstanceRestartTracker(recentRestartTimes.GetRange(index: 0, ConsecutiveRestartCount).Insert(index: 0, DateTime.UtcNow));
	}
}
