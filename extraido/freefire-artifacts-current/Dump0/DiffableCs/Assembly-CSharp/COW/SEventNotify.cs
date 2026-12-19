// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SEventNotify : EventNotify // TypeDefIndex: 32132
{

	// Methods

	// RVA: 0x5529178 Offset: 0x5529178 VA: 0x5529178
	public void .ctor(EventID eventID) { }

	// RVA: 0x55291AC Offset: 0x55291AC VA: 0x55291AC Slot: 4
	public override CustomEventListener CreateListener(UIControllerContext context) { }

	// RVA: 0x55292BC Offset: 0x55292BC VA: 0x55292BC
	public CustomEventListener <>iFixBaseProxy_CreateListener(UIControllerContext P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class Listener : CustomEventListener // TypeDefIndex: 32131
{

	// Methods

	// RVA: 0x5529274 Offset: 0x5529274 VA: 0x5529274
	public void .ctor(UIControllerContext context, EventID id) { }

	// RVA: 0x5529324 Offset: 0x5529324 VA: 0x5529324 Slot: 4
	public override void Listen() { }

	// RVA: 0x5529448 Offset: 0x5529448 VA: 0x5529448 Slot: 5
	public override void UnListen() { }

	// RVA: 0x552956C Offset: 0x552956C VA: 0x552956C Slot: 6
	public override void Invoke(object handler, object data) { }

	// RVA: 0x5529670 Offset: 0x5529670 VA: 0x5529670
	private void OnEvent(string data) { }
}
