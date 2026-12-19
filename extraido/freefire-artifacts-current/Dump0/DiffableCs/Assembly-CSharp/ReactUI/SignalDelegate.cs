// Dll : Assembly-CSharp.dll
// Namespace: ReactUI
public sealed class SignalDelegate : MulticastDelegate // TypeDefIndex: 2482
{

	// Methods

	// RVA: 0x2319530 Offset: 0x2319530 VA: 0x2319530
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2319654 Offset: 0x2319654 VA: 0x2319654 Slot: 13
	public virtual void Invoke(object[] args);

	// RVA: 0x2319668 Offset: 0x2319668 VA: 0x2319668 Slot: 14
	public virtual IAsyncResult BeginInvoke(object[] args, AsyncCallback callback, object object);

	// RVA: 0x23196B8 Offset: 0x23196B8 VA: 0x23196B8 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
