// Dll : Assembly-CSharp.dll
// Namespace: COW
public class EventNotify : NotifyBase // TypeDefIndex: 32123
{

	// Fields
	public EventID EventID; // 0x14
	public EEventHandleType EventType; // 0x18

	// Methods

	// RVA: 0x55282B4 Offset: 0x55282B4 VA: 0x55282B4
	public void .ctor(EventID eventID, EEventHandleType eventType) { }

	// RVA: 0x55282F8 Offset: 0x55282F8 VA: 0x55282F8 Slot: 4
	public virtual CustomEventListener CreateListener(UIControllerContext context) { }
}
