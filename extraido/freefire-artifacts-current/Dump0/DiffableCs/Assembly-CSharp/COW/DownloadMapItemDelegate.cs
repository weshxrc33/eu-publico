// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class DownloadMapItemDelegate : MulticastDelegate // TypeDefIndex: 20299
{

	// Methods

	// RVA: 0x2FFE954 Offset: 0x2FFE954 VA: 0x2FFE954
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2FFE9F8 Offset: 0x2FFE9F8 VA: 0x2FFE9F8 Slot: 13
	public virtual void Invoke(uint mapConfigID, string mapName);

	// RVA: 0x2FFEA0C Offset: 0x2FFEA0C VA: 0x2FFEA0C Slot: 14
	public virtual IAsyncResult BeginInvoke(uint mapConfigID, string mapName, AsyncCallback callback, object object);

	// RVA: 0x2FFEACC Offset: 0x2FFEACC VA: 0x2FFEACC Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
