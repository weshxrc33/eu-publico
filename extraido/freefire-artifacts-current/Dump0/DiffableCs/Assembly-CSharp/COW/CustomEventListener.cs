// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class CustomEventListener // TypeDefIndex: 32124
{

	// Fields
	public readonly UIControllerContext Context; // 0x10
	public readonly EventID ID; // 0x18

	// Methods

	// RVA: 0x5528360 Offset: 0x5528360 VA: 0x5528360
	protected void .ctor(UIControllerContext context, EventID id) { }

	//  Slot: 4
	public abstract void Listen();

	//  Slot: 5
	public abstract void UnListen();

	//  Slot: 6
	public abstract void Invoke(object handler, object data);
}
