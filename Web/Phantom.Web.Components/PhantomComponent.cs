using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using Phantom.Common.Data.Web.Users;
using Phantom.Utils.Events;
using Phantom.Utils.Logging;
using Phantom.Web.Services.Authentication;
using ILogger = Serilog.ILogger;

namespace Phantom.Web.Components;

public abstract class PhantomComponent : ComponentBase, IEventSubscriber, IAsyncDisposable {
	private static readonly ILogger Logger = PhantomLogger.Create<PhantomComponent>();
	
	[CascadingParameter]
	private Task<AuthenticationState> AuthenticationStateTask { get; set; } = null!;
	
	private readonly CancellationTokenSource cancellationTokenSource = new ();
	protected CancellationToken CancellationToken => cancellationTokenSource.Token;
	
	public event EventHandler? Disposed;
	private readonly LinkedList<IAsyncDisposable> asyncDisposables = [];
	
	protected async Task<AuthenticatedUser?> GetAuthenticatedUser() {
		var authenticationState = await AuthenticationStateTask;
		return authenticationState.GetAuthenticatedUser();
	}
	
	protected async Task<bool> CheckPermission(Permission permission) {
		var authenticationState = await AuthenticationStateTask;
		return authenticationState.CheckPermission(permission);
	}
	
	protected void InvokeAsyncChecked(Func<Task> task) {
		InvokeAsync(task).ContinueWith(static t => Logger.Error(t.Exception, "Caught exception in async task."), TaskContinuationOptions.OnlyOnFaulted);
	}
	
	[SuppressMessage("Usage", "BL0016:Unguarded JS interop call")]
	protected async Task<IJSObjectReference> LoadModule(IJSRuntime js, string path) {
		IJSObjectReference reference = await js.InvokeAsync<IJSObjectReference>("import", CancellationToken, path);
		asyncDisposables.AddLast(reference);
		return reference;
	}
	
	public async ValueTask DisposeAsync() {
		await cancellationTokenSource.CancelAsync();
		cancellationTokenSource.Dispose();
		
		Disposed?.Invoke(this, EventArgs.Empty);
		Disposed = null;
		
		foreach (var asyncDisposable in asyncDisposables) {
			try {
				await asyncDisposable.DisposeAsync();
			} catch (Exception e) {
				Logger.Error(e, "Caught exception while disposing object: {Object}", asyncDisposable);
			}
		}
		
		asyncDisposables.Clear();
		
		OnDisposed();
		GC.SuppressFinalize(this);
	}
	
	protected virtual void OnDisposed() {}
}
