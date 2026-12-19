// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TEventNotify<T> : EventNotify // TypeDefIndex: 32134
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(EventID eventID) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860B950 Offset: 0x860B950 VA: 0x860B950
	|-TEventNotify<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public override CustomEventListener CreateListener(UIControllerContext context) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860B95C Offset: 0x860B95C VA: 0x860B95C
	|-TEventNotify<object>.CreateListener
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class Listener<T> : CustomEventListener // TypeDefIndex: 32133
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(UIControllerContext context, EventID id) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8410F78 Offset: 0x8410F78 VA: 0x8410F78
	|-TEventNotify.Listener<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public override void Listen() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8410F80 Offset: 0x8410F80 VA: 0x8410F80
	|-TEventNotify.Listener<object>.Listen
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public override void UnListen() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8411110 Offset: 0x8411110 VA: 0x8411110
	|-TEventNotify.Listener<object>.UnListen
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public override void Invoke(object handler, object data) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84112A0 Offset: 0x84112A0 VA: 0x84112A0
	|-TEventNotify.Listener<object>.Invoke
	*/

	// RVA: -1 Offset: -1
	private void OnEvent(T ctx) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8411674 Offset: 0x8411674 VA: 0x8411674
	|-TEventNotify.Listener<object>.OnEvent
	*/
}
