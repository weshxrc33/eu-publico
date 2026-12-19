// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class OnFinished : MulticastDelegate // TypeDefIndex: 32144
{

	// Methods

	// RVA: 0x552C9F4 Offset: 0x552C9F4 VA: 0x552C9F4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x552CA94 Offset: 0x552CA94 VA: 0x552CA94 Slot: 13
	public virtual void Invoke();

	// RVA: 0x552CAA8 Offset: 0x552CAA8 VA: 0x552CAA8 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x552CB00 Offset: 0x552CB00 VA: 0x552CB00 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
