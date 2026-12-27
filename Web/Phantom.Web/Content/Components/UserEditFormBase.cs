using Phantom.Common.Data.Web.Users;
using Phantom.Utils.Result;
using Phantom.Web.Components;
using Phantom.Web.Components.Forms.Model;
using Phantom.Web.Utils;

namespace Phantom.Web.Content.Components;

public abstract class UserEditFormBase : PhantomComponent {
	protected abstract FormModel Form { get; }
	
	protected void HandleResult(Common.Data.Result<CreateOrEditUserResult, UserActionFailure> result) {
		switch (result.Variant()) {
			case Ok<CreateOrEditUserResult>(CreateOrEditUserResult.Success _):
				Form.SubmitModel.StopSubmitting();
				break;
			
			case Ok<CreateOrEditUserResult>(CreateOrEditUserResult.Invalid invalid):
				Form.SubmitModel.StopSubmitting(invalid.Error.ToSentences("\n"));
				break;
			
			case Err<UserActionFailure>(UserActionFailure.NotAuthorized):
				Form.SubmitModel.StopSubmitting("You do not have permission to edit users.");
				break;
			
			default:
				Form.SubmitModel.StopSubmitting("Unknown error.");
				break;
		}
	}
}
