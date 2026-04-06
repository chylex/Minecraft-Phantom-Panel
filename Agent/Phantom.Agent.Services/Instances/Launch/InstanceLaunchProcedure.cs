using Phantom.Agent.Services.Instances.State;
using Phantom.Common.Data;
using Phantom.Common.Data.Agent.Instance;
using Phantom.Common.Data.Agent.Instance.Backups;
using Phantom.Common.Data.Instance;

namespace Phantom.Agent.Services.Instances.Launch;

sealed class InstanceLaunchProcedure {
	public static Task<InstanceRunningState?> Run(InstanceContext context, InstanceInfo info, InstanceBackupConfiguration? backupConfiguration, InstanceLauncher launcher, InstanceRestartTracker? restartTracker, InstanceTicketManager ticketManager, InstanceTicketManager.Ticket ticket, Action<IInstanceStatus> reportStatus, CancellationToken cancellationToken) {
		return new InstanceLaunchProcedure(context, info, backupConfiguration, launcher, restartTracker, ticketManager, ticket, reportStatus).Run(cancellationToken);
	}
	
	private readonly InstanceContext context;
	private readonly InstanceInfo info;
	private readonly InstanceBackupConfiguration? backupConfiguration;
	private readonly InstanceLauncher launcher;
	private readonly InstanceRestartTracker? restartTracker;
	private readonly InstanceTicketManager ticketManager;
	private readonly InstanceTicketManager.Ticket ticket;
	private readonly Action<IInstanceStatus> reportStatus;
	
	private InstanceLaunchProcedure(InstanceContext context, InstanceInfo info, InstanceBackupConfiguration? backupConfiguration, InstanceLauncher launcher, InstanceRestartTracker? restartTracker, InstanceTicketManager ticketManager, InstanceTicketManager.Ticket ticket, Action<IInstanceStatus> reportStatus) {
		this.context = context;
		this.info = info;
		this.backupConfiguration = backupConfiguration;
		this.launcher = launcher;
		this.restartTracker = restartTracker;
		this.ticketManager = ticketManager;
		this.ticket = ticket;
		this.reportStatus = reportStatus;
	}
	
	private async Task<InstanceRunningState?> Run(CancellationToken cancellationToken) {
		if (restartTracker == null) {
			context.Logger.Information("Session starting...");
		}
		else {
			if (restartTracker.TooManyRestarts) {
				OnFailed(InstanceLaunchFailReason.ServerStoppedUnexpectedlyTooManyTimes);
				return null;
			}
			
			context.Logger.Information("Session restarting...");
		}
		
		var result = await LaunchInstanceIfValid(cancellationToken);
		if (!result) {
			OnFailed(result.Error);
			return null;
		}
		
		reportStatus(InstanceStatus.Running);
		context.ReportEvent(InstanceEvent.LaunchSucceeded);
		return new InstanceRunningState(context, info, backupConfiguration, launcher, restartTracker, ticket, result.Value, cancellationToken);
	}
	
	private void OnFailed(InstanceLaunchFailReason reason) {
		reportStatus(InstanceStatus.Failed(reason));
		context.ReportEvent(new InstanceLaunchFailedEvent(reason));
	}
	
	private async Task<Result<InstanceProcess, InstanceLaunchFailReason>> LaunchInstanceIfValid(CancellationToken cancellationToken) {
		if (!ticketManager.IsValid(ticket)) {
			context.Logger.Error("Attempted to launch instance with an invalid ticket!");
			return InstanceLaunchFailReason.UnknownError;
		}
		
		try {
			return await LaunchInstance(cancellationToken);
		} catch (OperationCanceledException) {
			throw;
		} catch (Exception e) {
			context.Logger.Error(e, "Caught exception while launching instance.");
			return InstanceLaunchFailReason.UnknownError;
		}
	}
	
	private async Task<Result<InstanceProcess, InstanceLaunchFailReason>> LaunchInstance(CancellationToken cancellationToken) {
		cancellationToken.ThrowIfCancellationRequested();
		
		bool isRestarting = restartTracker != null;
		IInstanceStatus defaultLaunchStatus = isRestarting ? InstanceStatus.Restarting : InstanceStatus.Launching;
		
		switch (await launcher.Launch(context.Logger, newStatus => reportStatus(newStatus ?? defaultLaunchStatus), cancellationToken)) {
			case InstanceLaunchResult.Success launchSuccess:
				return launchSuccess.Process;
			
			case InstanceLaunchResult.CouldNotPrepareServerInstance:
				context.Logger.Error("Session failed to launch, could not prepare server instance.");
				return InstanceLaunchFailReason.CouldNotPrepareServerInstance;
			
			case InstanceLaunchResult.CouldNotFindServerExecutable:
				context.Logger.Error("Session failed to launch, could not find server executable.");
				return InstanceLaunchFailReason.CouldNotFindServerExecutable;
			
			case InstanceLaunchResult.CouldNotStartServerExecutable:
				context.Logger.Error("Session failed to launch, could not start server executable.");
				return InstanceLaunchFailReason.CouldNotStartServerExecutable;
			
			default:
				context.Logger.Error("Session failed to launch.");
				return InstanceLaunchFailReason.UnknownError;
		}
	}
}
