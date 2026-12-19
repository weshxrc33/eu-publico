// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public sealed class UGCTimeLineHudLookup : MulticastDelegate // TypeDefIndex: 38484
{

	// Methods

	// RVA: 0x7005674 Offset: 0x7005674 VA: 0x7005674
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x7005730 Offset: 0x7005730 VA: 0x7005730 Slot: 13
	public virtual bool Invoke(string hudAssetID, out string hudEntityID);

	// RVA: 0x7005744 Offset: 0x7005744 VA: 0x7005744 Slot: 14
	public virtual IAsyncResult BeginInvoke(string hudAssetID, out string hudEntityID, AsyncCallback callback, object object);

	// RVA: 0x70057A4 Offset: 0x70057A4 VA: 0x70057A4 Slot: 15
	public virtual bool EndInvoke(out string hudEntityID, IAsyncResult result);
}
