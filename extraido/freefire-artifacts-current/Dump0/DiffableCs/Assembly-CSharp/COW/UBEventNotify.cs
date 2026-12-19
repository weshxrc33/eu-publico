// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UBEventNotify : EventNotify // TypeDefIndex: 32130
{

	// Methods

	// RVA: 0x5528B64 Offset: 0x5528B64 VA: 0x5528B64
	public void .ctor(EventID eventID) { }

	// RVA: 0x5528B98 Offset: 0x5528B98 VA: 0x5528B98 Slot: 4
	public override CustomEventListener CreateListener(UIControllerContext context) { }

	// RVA: 0x5528CA8 Offset: 0x5528CA8 VA: 0x5528CA8
	public CustomEventListener <>iFixBaseProxy_CreateListener(UIControllerContext P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class Listener : CustomEventListener // TypeDefIndex: 32128
{

	// Methods

	// RVA: 0x5528C60 Offset: 0x5528C60 VA: 0x5528C60
	public void .ctor(UIControllerContext context, EventID id) { }

	// RVA: 0x5528D10 Offset: 0x5528D10 VA: 0x5528D10 Slot: 4
	public override void Listen() { }

	// RVA: 0x5528E34 Offset: 0x5528E34 VA: 0x5528E34 Slot: 5
	public override void UnListen() { }

	// RVA: 0x5528F58 Offset: 0x5528F58 VA: 0x5528F58 Slot: 6
	public override void Invoke(object handler, object data) { }

	// RVA: 0x5529060 Offset: 0x5529060 VA: 0x5529060
	private void OnEvent(uint data0, bool data1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class UBPayload // TypeDefIndex: 32129
{

	// Fields
	public readonly uint Data0; // 0x10
	public readonly bool Data1; // 0x14

	// Methods

	// RVA: 0x552913C Offset: 0x552913C VA: 0x552913C
	public void .ctor(uint data0, bool data1) { }
}
