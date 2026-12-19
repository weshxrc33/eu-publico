// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IScheduledNotificationFactory // TypeDefIndex: 27579
{

	// Methods

	//  Slot: 0
	public abstract bool CanReuse(UIBaseController controller);

	//  Slot: 1
	public abstract UIBaseController Create(UIScheduledNotificationTask task);
}
