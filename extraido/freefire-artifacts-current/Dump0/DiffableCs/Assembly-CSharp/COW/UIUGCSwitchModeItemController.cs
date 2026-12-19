// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIUGCSwitchModeItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 23784
{

	// Fields
	private UIUGCSwitchModeItemView m_View; // 0xC8
	private WorkshopCreateNewConfigData m_ConfigData; // 0xD0
	private UINewDownloadInfoController m_OptionalMapResDownloader; // 0xD8
	private UIModelOptionalDownload m_ModelDownload; // 0xE0
	private bool m_NeedCheckAutoDownload; // 0xE8

	// Methods

	// RVA: 0x4105274 Offset: 0x4105274 VA: 0x4105274
	public static ResourceID GetResourceID() { }

	// RVA: 0x4105320 Offset: 0x4105320 VA: 0x4105320 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4105554 Offset: 0x4105554 VA: 0x4105554 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x4105EA8 Offset: 0x4105EA8 VA: 0x4105EA8 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x4105FF0 Offset: 0x4105FF0 VA: 0x4105FF0 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x410583C Offset: 0x410583C VA: 0x410583C
	public bool RefreshOptionalMapResDownloader(bool showDownloadPop = false) { }

	// RVA: 0x4106094 Offset: 0x4106094 VA: 0x4106094
	private void ShowDownload() { }

	// RVA: 0x410619C Offset: 0x410619C VA: 0x410619C
	private void HideDownload() { }

	// RVA: 0x41062A4 Offset: 0x41062A4 VA: 0x41062A4
	private void OnUGCResDownloaderClick(List<ResourceID> resList) { }

	// RVA: 0x410655C Offset: 0x410655C VA: 0x410655C Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4106640 Offset: 0x4106640 VA: 0x4106640 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x41066CC Offset: 0x41066CC VA: 0x41066CC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x41066D4 Offset: 0x41066D4 VA: 0x41066D4
	private void <SetViewData>b__7_0() { }

	// RVA: 0x41067C8 Offset: 0x41067C8 VA: 0x41067C8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x41067D0 Offset: 0x41067D0 VA: 0x41067D0
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x41067D8 Offset: 0x41067D8 VA: 0x41067D8
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass10_0 // TypeDefIndex: 23783
{

	// Fields
	public UIUGCSwitchModeItemController <>4__this; // 0x10
	public List<ResourceID> remainIds; // 0x18

	// Methods

	// RVA: 0x410608C Offset: 0x410608C VA: 0x410608C
	public void .ctor() { }

	// RVA: 0x41067E0 Offset: 0x41067E0 VA: 0x41067E0
	internal void <RefreshOptionalMapResDownloader>b__0() { }
}
