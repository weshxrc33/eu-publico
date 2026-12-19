// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIUGCCreateMapSelectItemController : UIBaseController, IUIModelDataChangeObserver, IEventContext // TypeDefIndex: 23661
{

	// Fields
	private UIUGCCreateMapSelectItemView m_View; // 0xB0
	private WorkshopCreateNewConfigData m_ConfigData; // 0xB8
	private UINewDownloadInfoController m_OptionalMapResDownloader; // 0xC0
	private UIModelOptionalDownload m_ModelDownload; // 0xC8
	private bool m_locked; // 0xD0
	private bool m_NeedCheckAutoDownload; // 0xD1

	// Properties
	public WorkshopCreateNewConfigData ConfigData { get; }

	// Methods

	// RVA: 0x40775D4 Offset: 0x40775D4 VA: 0x40775D4
	public WorkshopCreateNewConfigData get_ConfigData() { }

	// RVA: 0x4077634 Offset: 0x4077634 VA: 0x4077634
	public static ResourceID GetResourceID() { }

	// RVA: 0x40776E0 Offset: 0x40776E0 VA: 0x40776E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4077A70 Offset: 0x4077A70 VA: 0x4077A70
	public void OnItemBtnSelect() { }

	// RVA: 0x40779E0 Offset: 0x40779E0 VA: 0x40779E0
	public void OnItemBtnUnSelect() { }

	// RVA: 0x4077D70 Offset: 0x4077D70 VA: 0x4077D70
	public void SetViewData(WorkshopCreateNewConfigData info) { }

	// RVA: 0x4078678 Offset: 0x4078678 VA: 0x4078678
	private void OnWebTutorialClick() { }

	// RVA: 0x407872C Offset: 0x407872C VA: 0x407872C
	public bool MapCanAreaEdited() { }

	// RVA: 0x4078238 Offset: 0x4078238 VA: 0x4078238
	public bool RefreshOptionalMapResDownloader(bool showDownloadPop = false) { }

	// RVA: 0x4078AE8 Offset: 0x4078AE8 VA: 0x4078AE8
	private void ShowDownload() { }

	// RVA: 0x4078BF0 Offset: 0x4078BF0 VA: 0x4078BF0
	private void HideDownload() { }

	// RVA: 0x40787D4 Offset: 0x40787D4 VA: 0x40787D4
	private void OnUGCResDownloaderClick(UGCSimpleDownloadTask resDownloadTask, bool autoDownload = false) { }

	// RVA: 0x4078CF8 Offset: 0x4078CF8 VA: 0x4078CF8 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4078DDC Offset: 0x4078DDC VA: 0x4078DDC Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4078E68 Offset: 0x4078E68 VA: 0x4078E68
	public void .ctor() { }

	// RVA: 0x4078EF0 Offset: 0x4078EF0 VA: 0x4078EF0
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 23660
{

	// Fields
	public UIUGCCreateMapSelectItemController <>4__this; // 0x10
	public UGCSimpleDownloadTask resDownloadTask; // 0x18

	// Methods

	// RVA: 0x40787CC Offset: 0x40787CC VA: 0x40787CC
	public void .ctor() { }

	// RVA: 0x4078EF8 Offset: 0x4078EF8 VA: 0x4078EF8
	internal void <RefreshOptionalMapResDownloader>b__0() { }
}
