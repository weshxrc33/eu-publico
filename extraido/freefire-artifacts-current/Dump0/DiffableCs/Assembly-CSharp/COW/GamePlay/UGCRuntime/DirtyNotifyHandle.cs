// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public sealed class DirtyNotifyHandle : MulticastDelegate // TypeDefIndex: 38346
{

	// Methods

	// RVA: 0x6F823A8 Offset: 0x6F823A8 VA: 0x6F823A8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x6F82464 Offset: 0x6F82464 VA: 0x6F82464 Slot: 13
	public virtual void Invoke(string entityID, long propID, object value);

	// RVA: 0x6F82478 Offset: 0x6F82478 VA: 0x6F82478 Slot: 14
	public virtual IAsyncResult BeginInvoke(string entityID, long propID, object value, AsyncCallback callback, object object);

	// RVA: 0x6F82548 Offset: 0x6F82548 VA: 0x6F82548 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
