namespace Phantom.Utils.Events;

public abstract class ObservableState<T> {
	public EventSubscribers<T> Subs { get; }
	
	protected ObservableState() {
		Subs = new Subscribers(this);
	}
	
	protected void Update() {
		Subs.Publish(GetData());
	}
	
	protected abstract T GetData();
	
	private sealed class Subscribers(ObservableState<T> observer) : EventSubscribers<T> {
		public override void Subscribe(IEventSubscriber subscriber, Action<T> action) {
			base.Subscribe(subscriber, action);
			action(observer.GetData());
		}
	}
}
