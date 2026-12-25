namespace Phantom.Utils.Events;

public sealed class SimpleObservableState<T>(T initialValue) : ObservableState<T> {
	public T Value { get; private set; } = initialValue;
	
	public void SetTo(T newValue) {
		this.Value = newValue;
		Update();
	}
	
	protected override T GetData() {
		return Value;
	}
}
