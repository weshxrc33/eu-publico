// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIUGCTemplateCreateSelectItemController : UIUGCCreateSelectItemController, IUIModelDataChangeObserver, IEventContext // TypeDefIndex: 23663
{

	// Fields
	private WorkshopTemplateConfigDesc m_TemplateConfigDesc; // 0xD8
	private WorkshopCreateNewConfigData m_ModeConfigData; // 0xE0
	private WorkshopCreateNewConfigData m_MapConfigData; // 0xE8
	private UIModelOptionalDownload m_ModelDownload; // 0xF0
	private UIModelSceneEdit m_Model; // 0xF8
	public string CDNCover; // 0x100
	public string CDN1; // 0x108
	public string CDN2; // 0x110
	public string CDN3; // 0x118
	private bool m_NeedCheckAutoDownload; // 0x120
	private bool m_cdnLoaded; // 0x121
	private bool m_infoLoaded; // 0x122

	// Properties
	public WorkshopTemplateConfigDesc ConfigData { get; }

	// Methods

	// RVA: 0x4078F1C Offset: 0x4078F1C VA: 0x4078F1C
	public WorkshopTemplateConfigDesc get_ConfigData() { }

	// RVA: 0x4078F7C Offset: 0x4078F7C VA: 0x4078F7C
	public static ResourceID GetResourceID() { }

	// RVA: 0x4079028 Offset: 0x4079028 VA: 0x4079028 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40791D0 Offset: 0x40791D0 VA: 0x40791D0 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x40796A4 Offset: 0x40796A4 VA: 0x40796A4 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x407995C Offset: 0x407995C VA: 0x407995C
	private void OnReceiveTemplateInfo(WorkshopBasicInfo basicInfo) { }

	// RVA: 0x407A138 Offset: 0x407A138 VA: 0x407A138 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x4079D30 Offset: 0x4079D30 VA: 0x4079D30
	private void RefreshOptionalMapResDownloader() { }

	// RVA: 0x407A1D4 Offset: 0x407A1D4 VA: 0x407A1D4
	private void OnUGCResDownloaderClick(UGCSimpleDownloadTask simpleTask, bool autoDownload = false) { }

	// RVA: 0x407A4E8 Offset: 0x407A4E8 VA: 0x407A4E8 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x407A5C8 Offset: 0x407A5C8 VA: 0x407A5C8 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x407A654 Offset: 0x407A654 VA: 0x407A654
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x407A65C Offset: 0x407A65C VA: 0x407A65C
	private void <SetViewData>b__16_0() { }

	[CompilerGenerated]
	// RVA: 0x407A7AC Offset: 0x407A7AC VA: 0x407A7AC
	private void <OnReceiveTemplateInfo>b__18_0() { }

	// RVA: 0x407A8FC Offset: 0x407A8FC VA: 0x407A8FC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x407A904 Offset: 0x407A904 VA: 0x407A904
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }

	// RVA: 0x407A90C Offset: 0x407A90C VA: 0x407A90C
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x407A914 Offset: 0x407A914 VA: 0x407A914
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 23662
{

	// Fields
	public UIUGCTemplateCreateSelectItemController <>4__this; // 0x10
	public UGCSimpleDownloadTask resDownloadTask; // 0x18

	// Methods

	// RVA: 0x407A91C Offset: 0x407A91C VA: 0x407A91C
	public void .ctor() { }

	// RVA: 0x407A924 Offset: 0x407A924 VA: 0x407A924
	internal void <RefreshOptionalMapResDownloader>b__0() { }
}
