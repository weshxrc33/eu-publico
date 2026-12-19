// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public sealed class UGCEventNoParamsHandle : MulticastDelegate // TypeDefIndex: 38311
{

	// Methods

	// RVA: 0x6F54A34 Offset: 0x6F54A34 VA: 0x6F54A34
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x6F54AD4 Offset: 0x6F54AD4 VA: 0x6F54AD4 Slot: 13
	public virtual void Invoke();

	// RVA: 0x6F54AE8 Offset: 0x6F54AE8 VA: 0x6F54AE8 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x6F54B40 Offset: 0x6F54B40 VA: 0x6F54B40 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
