// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class TheEntityPropChangeListenerFunc : MulticastDelegate // TypeDefIndex: 14250
{

	// Methods

	// RVA: 0x77D14F0 Offset: 0x77D14F0 VA: 0x77D14F0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x77D1594 Offset: 0x77D1594 VA: 0x77D1594 Slot: 13
	public virtual void Invoke(long propID, UGCSimpleValue propValue);

	// RVA: 0x77D15A8 Offset: 0x77D15A8 VA: 0x77D15A8 Slot: 14
	public virtual IAsyncResult BeginInvoke(long propID, UGCSimpleValue propValue, AsyncCallback callback, object object);

	// RVA: 0x77D1668 Offset: 0x77D1668 VA: 0x77D1668 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
