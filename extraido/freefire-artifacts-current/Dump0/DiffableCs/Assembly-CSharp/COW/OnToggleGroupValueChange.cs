// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class OnToggleGroupValueChange : MulticastDelegate // TypeDefIndex: 24496
{

	// Methods

	// RVA: 0x440F0FC Offset: 0x440F0FC VA: 0x440F0FC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x440F1A0 Offset: 0x440F1A0 VA: 0x440F1A0 Slot: 13
	public virtual void Invoke(int selectContent);

	// RVA: 0x440F1B4 Offset: 0x440F1B4 VA: 0x440F1B4 Slot: 14
	public virtual IAsyncResult BeginInvoke(int selectContent, AsyncCallback callback, object object);

	// RVA: 0x440F270 Offset: 0x440F270 VA: 0x440F270 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
