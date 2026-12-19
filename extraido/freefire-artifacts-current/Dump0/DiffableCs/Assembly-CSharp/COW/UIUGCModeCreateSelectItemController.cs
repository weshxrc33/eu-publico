// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIUGCModeCreateSelectItemController : UIUGCCreateSelectItemController, IUIModelDataChangeObserver // TypeDefIndex: 23665
{

	// Fields
	private WorkshopCreateNewConfigData m_ConfigData; // 0xD8
	private bool m_NeedCheckAutoDownload; // 0xE0
	private UIModelOptionalDownload m_ModelDownload; // 0xE8

	// Methods

	// RVA: 0x407A94C Offset: 0x407A94C VA: 0x407A94C
	public static ResourceID GetResourceID() { }

	// RVA: 0x407A9F8 Offset: 0x407A9F8 VA: 0x407A9F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x407AD80 Offset: 0x407AD80 VA: 0x407AD80 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x407B844 Offset: 0x407B844 VA: 0x407B844 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x407BB60 Offset: 0x407BB60 VA: 0x407BB60 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x407B1D8 Offset: 0x407B1D8 VA: 0x407B1D8
	public bool RefreshOptionalMapResDownloader(bool showDownloadPop = false) { }

	// RVA: 0x407BE14 Offset: 0x407BE14 VA: 0x407BE14
	private void OnUGCResDownloaderClick(List<ResourceID> resList) { }

	// RVA: 0x407C0CC Offset: 0x407C0CC VA: 0x407C0CC Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x407C1B0 Offset: 0x407C1B0 VA: 0x407C1B0 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x407C23C Offset: 0x407C23C VA: 0x407C23C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x407C24C Offset: 0x407C24C VA: 0x407C24C
	private void <SetViewData>b__5_0() { }

	// RVA: 0x407C340 Offset: 0x407C340 VA: 0x407C340
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x407C344 Offset: 0x407C344 VA: 0x407C344
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }

	// RVA: 0x407C434 Offset: 0x407C434 VA: 0x407C434
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x407C43C Offset: 0x407C43C VA: 0x407C43C
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass8_0 // TypeDefIndex: 23664
{

	// Fields
	public UIUGCModeCreateSelectItemController <>4__this; // 0x10
	public List<ResourceID> remainIds; // 0x18

	// Methods

	// RVA: 0x407BBFC Offset: 0x407BBFC VA: 0x407BBFC
	public void .ctor() { }

	// RVA: 0x407C444 Offset: 0x407C444 VA: 0x407C444
	internal void <RefreshOptionalMapResDownloader>b__0() { }
}
