using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Phantom.Web.Components.Utils;
using Timer = System.Timers.Timer;

namespace Phantom.Web.Components.Forms;

public sealed class FormButtonSubmit : ComponentBase, IDisposable {
	[CascadingParameter]
	private Form? Form { get; set; }
	
	[Parameter]
	public SubmitModel? Model { get; set; }
	
	[Parameter]
	public string Label { get; set; } = "Submit";
	
	[Parameter]
	public string? SuccessLabel { get; set; }
	
	[Parameter(CaptureUnmatchedValues = true)]
	public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }
	
	private SubmitModel ActualModel => Form?.Model.SubmitModel ?? Model ?? throw new InvalidOperationException();
	private SubmitModel? previousModel;
	
	private Timer? showSuccessLabelTimer;
	private bool showSuccessLabel = false;
	
	protected override void OnInitialized() {
		showSuccessLabelTimer = new Timer(TimeSpan.FromSeconds(2));
		showSuccessLabelTimer.AutoReset = false;
		showSuccessLabelTimer.Elapsed += (_, _) => {
			showSuccessLabel = false;
			InvokeAsync(StateHasChanged);
		};
	}
	
	protected override void OnParametersSet() {
		BlazorUtils.RequireEitherParameterIsSet(Form, Model);
		
		var currentModel = ActualModel;
		if (currentModel != previousModel) {
			previousModel?.Success -= OnSubmitSuccess;
			currentModel.Success += OnSubmitSuccess;
			previousModel = currentModel;
		}
	}
	
	private void OnSubmitSuccess(object? sender, EventArgs args) {
		if (SuccessLabel != null) {
			showSuccessLabel = true;
			showSuccessLabelTimer?.Start();
		}
	}
	
	protected override void BuildRenderTree(RenderTreeBuilder builder) {
		builder.OpenElement(sequence: 0, "button");
		builder.AddMultipleAttributes(sequence: 1, AdditionalAttributes);
		builder.AddAttribute(sequence: 2, "type", "submit");
		builder.AddAttribute(sequence: 3, "class", BlazorUtils.MergeClassNames("button", AdditionalAttributes));
		builder.AddAttribute(sequence: 4, "disabled", BlazorUtils.CombineBooleansWithOr(AdditionalAttributes, "disabled", ActualModel.IsSubmitting));
		
		if (showSuccessLabel && SuccessLabel != null) {
			builder.OpenElement(sequence: 5, "span");
			builder.AddAttribute(sequence: 6, "class", "oi oi-check");
			builder.CloseElement();
			builder.AddContent(sequence: 7, " ");
			builder.AddContent(sequence: 8, SuccessLabel);
		}
		else {
			builder.AddContent(sequence: 8, Label);
		}
		
		builder.CloseElement();
	}
	
	public void Dispose() {
		previousModel?.Success -= OnSubmitSuccess;
		previousModel = null;
		
		if (showSuccessLabelTimer is not null) {
			showSuccessLabelTimer.Stop();
			showSuccessLabelTimer.Dispose();
		}
	}
	
	public sealed class SubmitModel {
		public bool IsSubmitting { get; private set; }
		internal string? SubmitError { get; private set; }
		
		public event EventHandler? Success;
		
		public async Task StartSubmitting() {
			IsSubmitting = true;
			SubmitError = null;
			await Task.Yield();
		}
		
		public void StopSubmitting(string? error = null) {
			IsSubmitting = false;
			SubmitError = error;
			
			if (error == null) {
				Success?.Invoke(this, EventArgs.Empty);
			}
		}
	}
}
