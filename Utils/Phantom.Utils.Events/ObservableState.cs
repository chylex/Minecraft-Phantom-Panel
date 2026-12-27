namespace Phantom.Utils.Events;

public abstract class ObservableState<T> {
	public Subscribers Subs { get; }
	
	protected ObservableState() {
		Subs = new Subscribers(this);
	}
	
	protected void Update() {
		Subs.Publish(GetData());
	}
	
	protected abstract T GetData();
	
	public sealed class Subscribers(ObservableState<T> observer) : EventSubscribers<T> {
		public void SubscribeAndFire(IEventSubscriber subscriber, Action<T> action) {
			Subscribe(subscriber, action);
			action(observer.GetData());
		}
	}
}
