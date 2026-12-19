// Dll : mscorlib.dll
// Namespace: System
[Serializable]
public sealed class AsyncCallback : MulticastDelegate // TypeDefIndex: 39952
{

	// Methods

	// RVA: 0x8AD4AA8 Offset: 0x8AD4AA8 VA: 0x8AD4AA8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8AD4BCC Offset: 0x8AD4BCC VA: 0x8AD4BCC Slot: 13
	public virtual void Invoke(IAsyncResult ar);

	// RVA: 0x8AD4BE0 Offset: 0x8AD4BE0 VA: 0x8AD4BE0 Slot: 14
	public virtual IAsyncResult BeginInvoke(IAsyncResult ar, AsyncCallback callback, object object);

	// RVA: 0x8AD4C30 Offset: 0x8AD4C30 VA: 0x8AD4C30 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
