// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class OnStarted : MulticastDelegate // TypeDefIndex: 32143
{

	// Methods

	// RVA: 0x552C884 Offset: 0x552C884 VA: 0x552C884
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x552C924 Offset: 0x552C924 VA: 0x552C924 Slot: 13
	public virtual void Invoke();

	// RVA: 0x552C938 Offset: 0x552C938 VA: 0x552C938 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x552C990 Offset: 0x552C990 VA: 0x552C990 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
