using Phantom.Utils.Collections;

namespace Phantom.Utils.Events;

public class EventSubscribers<T> {
	private readonly RwLockedDictionary<object, Action<T>> subscribers = new (capacity: 1, LockRecursionPolicy.NoRecursion);
	
	internal EventSubscribers() {}
	
	public virtual void Subscribe(IEventSubscriber subscriber, Action<T> action) {
		subscribers[subscriber] = action;
		subscriber.Disposed += OnSubscriberDisposed;
	}
	
	private void OnSubscriberDisposed(object? sender, EventArgs args) {
		if (sender is not IEventSubscriber subscriber) {
			return;
		}
		
		subscribers.Remove(subscriber);
		subscriber.Disposed -= OnSubscriberDisposed;
	}
	
	internal void Publish(T eventData) {
		subscribers.ForEachValue(subscriber => subscriber(eventData));
	}
}
