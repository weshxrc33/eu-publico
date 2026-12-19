// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIDetailTipsWithDownloadController : UIDetailTipsController, IUIModelDataChangeObserver // TypeDefIndex: 16470
{

	// Fields
	protected bool m_DownloadReay; // 0x17B
	private List<ResourceID> m_ResList; // 0x180

	// Methods

	// RVA: 0x1DB0024 Offset: 0x1DB0024 VA: 0x1DB0024
	public static ResourceID GetResourceID() { }

	// RVA: 0x1DB00C8 Offset: 0x1DB00C8 VA: 0x1DB00C8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1DB0188 Offset: 0x1DB0188 VA: 0x1DB0188
	public void RefreshOptionalDownloadShow() { }

	// RVA: 0x1DB05B0 Offset: 0x1DB05B0 VA: 0x1DB05B0
	public void SetDataWithOptionalDownload(BaseItemInfo info, Vector3 itemPos, bool showTypeIcon = true) { }

	// RVA: 0x1DB0714 Offset: 0x1DB0714 VA: 0x1DB0714 Slot: 80
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1DB0898 Offset: 0x1DB0898 VA: 0x1DB0898 Slot: 81
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1DB093C Offset: 0x1DB093C VA: 0x1DB093C
	public void .ctor() { }

	// RVA: 0x1DB09FC Offset: 0x1DB09FC VA: 0x1DB09FC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1DB0A04 Offset: 0x1DB0A04 VA: 0x1DB0A04
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }

	// RVA: 0x1DB0A0C Offset: 0x1DB0A0C VA: 0x1DB0A0C
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass4_0 // TypeDefIndex: 16469
{

	// Fields
	public CSSharedItemData itemData; // 0x10
	public UIDetailTipsWithDownloadController <>4__this; // 0x18
	public UINewDownloadInfoController downloadCtrl; // 0x20

	// Methods

	// RVA: 0x1DB05A8 Offset: 0x1DB05A8 VA: 0x1DB05A8
	public void .ctor() { }

	// RVA: 0x1DB0A14 Offset: 0x1DB0A14 VA: 0x1DB0A14
	internal void <RefreshOptionalDownloadShow>b__0() { }
}
