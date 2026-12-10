using Microsoft.AspNetCore.Components;
using Phantom.Common.Data.Web.Users;
using Phantom.Web.Components;
using Phantom.Web.Components.Dialogs;
using Phantom.Web.Components.Forms.Model;
using Phantom.Web.Services.Authentication;

namespace Phantom.Web.Content.Components;

public abstract class UserEditDialogBase : PhantomComponent {
	protected abstract Dialog Dialog { get; set; }
	
	[Parameter, EditorRequired]
	public string DialogId { get; set; } = string.Empty;
	
	[Parameter]
	public EventCallback<UserInfo> UserModified { get; set; }
	
	protected abstract FormModel Form { get; }
	
	private UserInfo? EditedUser { get; set; } = null;
	protected string EditedUserName { get; private set; } = string.Empty;
	
	internal async Task Show(UserInfo user) {
		EditedUser = user;
		EditedUserName = user.Name;
		await BeforeShown(user);
		
		StateHasChanged();
		await Dialog.Show();
	}
	
	protected virtual Task BeforeShown(UserInfo user) {
		return Task.CompletedTask;
	}
	
	protected void OnClosed() {
		EditedUser = null;
	}
	
	protected async Task Submit() {
		await Form.SubmitModel.StartSubmitting();
		
		if (EditedUser == null) {
			Form.SubmitModel.StopSubmitting("Invalid user.");
			return;
		}
		
		switch (await DoEdit(await GetAuthenticatedUser(), EditedUser)) {
			case null:
				break;
			
			case UserActionFailure.NotAuthorized:
				Form.SubmitModel.StopSubmitting("You do not have permission to edit users.");
				break;
			
			default:
				Form.SubmitModel.StopSubmitting("Unknown error.");
				break;
		}
	}
	
	protected abstract Task<UserActionFailure?> DoEdit(AuthenticatedUser? authenticatedUser, UserInfo editedUser);
	
	protected async Task OnEditSuccess() {
		await UserModified.InvokeAsync(EditedUser);
		await Dialog.Close();
		Form.SubmitModel.StopSubmitting();
		OnClosed();
	}
	
	protected void OnEditFailure(string message) {
		Form.SubmitModel.StopSubmitting(message);
	}
}
