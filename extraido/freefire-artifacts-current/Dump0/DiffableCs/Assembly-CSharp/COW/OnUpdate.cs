// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class OnUpdate : MulticastDelegate // TypeDefIndex: 32145
{

	// Methods

	// RVA: 0x552CB64 Offset: 0x552CB64 VA: 0x552CB64
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x552CC04 Offset: 0x552CC04 VA: 0x552CC04 Slot: 13
	public virtual void Invoke();

	// RVA: 0x552CC18 Offset: 0x552CC18 VA: 0x552CC18 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x552CC70 Offset: 0x552CC70 VA: 0x552CC70 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
