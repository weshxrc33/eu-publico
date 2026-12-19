// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UIMailTabChangeDelegate : MulticastDelegate // TypeDefIndex: 22686
{

	// Methods

	// RVA: 0x3C1701C Offset: 0x3C1701C VA: 0x3C1701C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x3C170C0 Offset: 0x3C170C0 VA: 0x3C170C0 Slot: 13
	public virtual void Invoke(MailTab mailTab, uint specialTabID = 0);

	// RVA: 0x3C170D4 Offset: 0x3C170D4 VA: 0x3C170D4 Slot: 14
	public virtual IAsyncResult BeginInvoke(MailTab mailTab, uint specialTabID, AsyncCallback callback, object object);

	// RVA: 0x3C171B4 Offset: 0x3C171B4 VA: 0x3C171B4 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
