using System.Collections.Concurrent;
using System.Collections.Immutable;
using Phantom.Utils.Collections;
using Phantom.Utils.Events;

namespace Phantom.Web.Services.Instances;

public sealed class InstanceLogManager {
	private const int RetainedLines = 1000;
	
	private readonly ConcurrentDictionary<Guid, ObservableInstanceLogs> logsByInstanceGuid = new ();
	
	private ObservableInstanceLogs GetInstanceLogs(Guid instanceGuid) {
		return logsByInstanceGuid.GetOrAdd(instanceGuid, static _ => new ObservableInstanceLogs());
	}
	
	internal void AddLines(Guid instanceGuid, ImmutableArray<string> lines) {
		GetInstanceLogs(instanceGuid).Add(lines);
	}
	
	public ObservableState<RingBuffer<InstanceLogLine>>.Subscribers GetSubs(Guid instanceGuid) {
		return GetInstanceLogs(instanceGuid).Subs;
	}
	
	private sealed class ObservableInstanceLogs : ObservableState<RingBuffer<InstanceLogLine>> {
		private readonly RingBuffer<InstanceLogLine> log = new (RetainedLines);
		
		public void Add(ImmutableArray<string> lines) {
			foreach (var line in lines) {
				log.Add(InstanceLogHtmlFilters.Process(line));
			}
			
			Update();
		}
		
		protected override RingBuffer<InstanceLogLine> GetData() {
			return log;
		}
	}
}
