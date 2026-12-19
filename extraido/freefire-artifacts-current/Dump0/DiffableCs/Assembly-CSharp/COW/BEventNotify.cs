// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BEventNotify : EventNotify // TypeDefIndex: 32127
{

	// Methods

	// RVA: 0x5528410 Offset: 0x5528410 VA: 0x5528410
	public void .ctor(EventID eventID) { }

	// RVA: 0x5528444 Offset: 0x5528444 VA: 0x5528444 Slot: 4
	public override CustomEventListener CreateListener(UIControllerContext context) { }

	// RVA: 0x5528554 Offset: 0x5528554 VA: 0x5528554
	public CustomEventListener <>iFixBaseProxy_CreateListener(UIControllerContext P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class Listener : CustomEventListener // TypeDefIndex: 32126
{

	// Methods

	// RVA: 0x552850C Offset: 0x552850C VA: 0x552850C
	public void .ctor(UIControllerContext context, EventID id) { }

	// RVA: 0x55285BC Offset: 0x55285BC VA: 0x55285BC Slot: 4
	public override void Listen() { }

	// RVA: 0x55286E0 Offset: 0x55286E0 VA: 0x55286E0 Slot: 5
	public override void UnListen() { }

	// RVA: 0x5528804 Offset: 0x5528804 VA: 0x5528804 Slot: 6
	public override void Invoke(object handler, object data) { }

	// RVA: 0x5528914 Offset: 0x5528914 VA: 0x5528914
	private void OnEvent(bool data) { }
}
