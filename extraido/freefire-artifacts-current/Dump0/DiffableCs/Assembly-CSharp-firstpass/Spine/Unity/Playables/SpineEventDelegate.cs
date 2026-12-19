// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity.Playables
public sealed class SpineEventDelegate : MulticastDelegate // TypeDefIndex: 42027
{

	// Methods

	// RVA: 0x145DA00 Offset: 0x145DA00 VA: 0x145DA00
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x145DB24 Offset: 0x145DB24 VA: 0x145DB24 Slot: 13
	public virtual void Invoke(Event e);

	// RVA: 0x145DB38 Offset: 0x145DB38 VA: 0x145DB38 Slot: 14
	public virtual IAsyncResult BeginInvoke(Event e, AsyncCallback callback, object object);

	// RVA: 0x145DB88 Offset: 0x145DB88 VA: 0x145DB88 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
