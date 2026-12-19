// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class SelectMapItemDelegate : MulticastDelegate // TypeDefIndex: 20298
{

	// Methods

	// RVA: 0x2FFE720 Offset: 0x2FFE720 VA: 0x2FFE720
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2FFE7C4 Offset: 0x2FFE7C4 VA: 0x2FFE7C4 Slot: 13
	public virtual void Invoke(uint mapConfigID);

	// RVA: 0x2FFE7D8 Offset: 0x2FFE7D8 VA: 0x2FFE7D8 Slot: 14
	public virtual IAsyncResult BeginInvoke(uint mapConfigID, AsyncCallback callback, object object);

	// RVA: 0x2FFE894 Offset: 0x2FFE894 VA: 0x2FFE894 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
