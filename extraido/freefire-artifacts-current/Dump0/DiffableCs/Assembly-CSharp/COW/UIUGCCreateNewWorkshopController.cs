// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIUGCCreateNewWorkshopController : UINavigationController, IUIModelDataChangeObserver // TypeDefIndex: 23672
{

	// Fields
	private UIUGCCreateNewWorkshopView m_View; // 0x128
	private UIWaitingForRequestController m_WaitforReqCtrl; // 0x130
	private UIUGCBigMapAreaController m_BigMapAreaCtrl; // 0x138
	private UIUGCCreateMapSelectItemController m_LastSelectedMapCtrl; // 0x140
	private List<UIUGCCreateMapSelectItemController> m_MapCtrlCache; // 0x148
	private IEasyList m_ModeEasyList; // 0x150
	private IEasyList m_TemplateEasyList; // 0x158
	private List<WorkshopCreateNewConfigData> m_ModeList; // 0x160
	private List<WorkshopTemplateConfigDesc> m_TemplateList; // 0x168
	private List<WorkshopCreateNewConfigData> m_MapList; // 0x170
	private List<WorkshopCreateNewConfigData> m_ActiveMapList; // 0x178
	private uint m_SelecteSlotId; // 0x180
	private string m_MapName; // 0x188
	private bool m_MapNameEdited; // 0x190
	private MapTemplateType m_SelectedType; // 0x194
	private WorkshopCreateNewConfigData m_CurModeConfig; // 0x198
	private WorkshopCreateNewConfigData m_CurMapConfig; // 0x1A0
	private uint m_SelectedArea; // 0x1A8
	private string m_SelectedTemplateCode; // 0x1B0
	private SceneEditSlotInfo m_SelectedTemplateInfo; // 0x1B8
	private bool m_IsClassicTab; // 0x1C0
	private bool m_FirstSelectTab; // 0x1C1
	private string m_TutorialUrl; // 0x1C8
	private string m_TutorialTitle; // 0x1D0
	protected UIModelSceneEdit m_ModelSceneEdit; // 0x1D8
	private UIModelOptionalDownload m_ModelOptionalDownload; // 0x1E0
	private UINewDownloadInfoController m_TutorialOptionalResDownloader; // 0x1E8
	private int m_NaviModeID; // 0x1F0
	private int m_NaviMapID; // 0x1F4
	private int m_NaviTemplateMap; // 0x1F8
	private UINavigationUtil.UINavigationFrom m_NaviFrom; // 0x1FC

	// Methods

	// RVA: 0x407C464 Offset: 0x407C464 VA: 0x407C464
	public static ResourceID GetResourceID() { }

	// RVA: 0x407C510 Offset: 0x407C510 VA: 0x407C510 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x407D384 Offset: 0x407D384 VA: 0x407D384 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x407D438 Offset: 0x407D438 VA: 0x407D438
	private bool CheckNewbieGuideLevel() { }

	// RVA: 0x407D254 Offset: 0x407D254 VA: 0x407D254
	private void RefreshBeginnerGuideEntry() { }

	// RVA: 0x407D558 Offset: 0x407D558 VA: 0x407D558
	private bool RefreshTutorialOptionalResDownloader(bool showDownloadPop = false) { }

	// RVA: 0x407D998 Offset: 0x407D998 VA: 0x407D998
	private bool TryBuildBeginnerGuideDownloadTask(out UGCSimpleDownloadTask downloadTask) { }

	// RVA: 0x407DC74 Offset: 0x407DC74 VA: 0x407DC74
	private UINewDownloadInfoController GetTutorialOptionalResDownloader() { }

	// RVA: 0x407D824 Offset: 0x407D824 VA: 0x407D824
	private void RefreshTutorialDownloadMainGroup(bool visible) { }

	// RVA: 0x407E16C Offset: 0x407E16C VA: 0x407E16C
	private void OnBtnBeginnerGuideClick() { }

	// RVA: 0x407E25C Offset: 0x407E25C VA: 0x407E25C Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x407E9C4 Offset: 0x407E9C4 VA: 0x407E9C4
	private void OnBtnModeClick() { }

	// RVA: 0x407EE4C Offset: 0x407EE4C VA: 0x407EE4C
	private void OnBtnTemplateClick() { }

	// RVA: 0x407F2E0 Offset: 0x407F2E0 VA: 0x407F2E0
	public void OnMapSelected(UIUGCCreateMapSelectItemController ctx) { }

	// RVA: 0x407F434 Offset: 0x407F434 VA: 0x407F434
	public void OnModeSelected(WorkshopCreateNewConfigData ctx) { }

	// RVA: 0x4080000 Offset: 0x4080000 VA: 0x4080000
	public void OnTemplateSelected(UIUGCTemplateCreateSelectItemController ctx) { }

	// RVA: 0x4080508 Offset: 0x4080508 VA: 0x4080508
	private void OnGotTemplateInfo(WorkshopBasicInfo info) { }

	// RVA: 0x4080814 Offset: 0x4080814 VA: 0x4080814
	public void OnBtnApplyClick() { }

	// RVA: 0x4080B84 Offset: 0x4080B84 VA: 0x4080B84
	private void OnEnterSceneEditGame() { }

	// RVA: 0x4080FA8 Offset: 0x4080FA8 VA: 0x4080FA8
	private void OnBtnTutorialClick() { }

	// RVA: 0x4081220 Offset: 0x4081220 VA: 0x4081220
	private void OnBtnLimitedClick() { }

	// RVA: 0x4081308 Offset: 0x4081308 VA: 0x4081308
	private void OnGoToRewardButtonClick() { }

	// RVA: 0x407DE58 Offset: 0x407DE58 VA: 0x407DE58
	private void OnUGCResDownloaderClick(UGCSimpleDownloadTask resDownloadTask, bool autoDownload = false) { }

	// RVA: 0x40813C8 Offset: 0x40813C8 VA: 0x40813C8 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x40814AC Offset: 0x40814AC VA: 0x40814AC Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4081538 Offset: 0x4081538 VA: 0x4081538 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x4081780 Offset: 0x4081780 VA: 0x4081780
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4081894 Offset: 0x4081894 VA: 0x4081894
	private void <OnUIInit>b__34_0() { }

	[CompilerGenerated]
	// RVA: 0x40818FC Offset: 0x40818FC VA: 0x40818FC
	private void <OnUIInit>b__34_2() { }

	[CompilerGenerated]
	// RVA: 0x408199C Offset: 0x408199C VA: 0x408199C
	private void <OnUIInit>b__34_1() { }

	[CompilerGenerated]
	// RVA: 0x4081A90 Offset: 0x4081A90 VA: 0x4081A90
	private void <OnModeSelected>b__47_0() { }

	[CompilerGenerated]
	// RVA: 0x4081B84 Offset: 0x4081B84 VA: 0x4081B84
	private void <OnBtnApplyClick>b__50_0() { }

	// RVA: 0x4081BBC Offset: 0x4081BBC VA: 0x4081BBC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4081BC4 Offset: 0x4081BC4 VA: 0x4081BC4
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x4081BCC Offset: 0x4081BCC VA: 0x4081BCC
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x4081BD4 Offset: 0x4081BD4 VA: 0x4081BD4
	public void <>iFixBaseProxy_OnNavigationClosed() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class UIUGCCreateModeSelectItemEasyList : IEasyList // TypeDefIndex: 23667
{

	// Fields
	private UIUGCCreateNewWorkshopController m_Ctrl; // 0x10

	// Methods

	// RVA: 0x407D1EC Offset: 0x407D1EC VA: 0x407D1EC
	public void .ctor(UIUGCCreateNewWorkshopController ctrl) { }

	// RVA: 0x4081BDC Offset: 0x4081BDC VA: 0x4081BDC Slot: 4
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x4081CC4 Offset: 0x4081CC4 VA: 0x4081CC4 Slot: 5
	public void CloseItemController(UIEasyListItemController itemController) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class UIUGCCreateMapTemplateItemEasyList : IEasyList // TypeDefIndex: 23668
{

	// Fields
	private UIUGCCreateNewWorkshopController m_Ctrl; // 0x10

	// Methods

	// RVA: 0x407D220 Offset: 0x407D220 VA: 0x407D220
	public void .ctor(UIUGCCreateNewWorkshopController ctrl) { }

	// RVA: 0x4081D34 Offset: 0x4081D34 VA: 0x4081D34 Slot: 4
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x4081E1C Offset: 0x4081E1C VA: 0x4081E1C Slot: 5
	public void CloseItemController(UIEasyListItemController itemController) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass38_0 // TypeDefIndex: 23669
{

	// Fields
	public UIUGCCreateNewWorkshopController <>4__this; // 0x10
	public UGCSimpleDownloadTask downloadTask; // 0x18

	// Methods

	// RVA: 0x407D81C Offset: 0x407D81C VA: 0x407D81C
	public void .ctor() { }

	// RVA: 0x4081E8C Offset: 0x4081E8C VA: 0x4081E8C
	internal void <RefreshTutorialOptionalResDownloader>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass47_0 // TypeDefIndex: 23670
{

	// Fields
	public uint mapID; // 0x10

	// Methods

	// RVA: 0x407FFB8 Offset: 0x407FFB8 VA: 0x407FFB8
	public void .ctor() { }

	// RVA: 0x4081EB0 Offset: 0x4081EB0 VA: 0x4081EB0
	internal bool <OnModeSelected>b__1(WorkshopCreateNewConfigData mapdata) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass48_0 // TypeDefIndex: 23671
{

	// Fields
	public UIUGCCreateNewWorkshopController <>4__this; // 0x10
	public WorkshopTemplateConfigDesc templateConfig; // 0x18

	// Methods

	// RVA: 0x4080500 Offset: 0x4080500 VA: 0x4080500
	public void .ctor() { }

	// RVA: 0x4081ED4 Offset: 0x4081ED4 VA: 0x4081ED4
	internal void <OnTemplateSelected>b__0() { }

	// RVA: 0x4081FD8 Offset: 0x4081FD8 VA: 0x4081FD8
	internal void <OnTemplateSelected>b__1() { }

	// RVA: 0x40820DC Offset: 0x40820DC VA: 0x40820DC
	internal void <OnTemplateSelected>b__2() { }

	// RVA: 0x40821E0 Offset: 0x40821E0 VA: 0x40821E0
	internal void <OnTemplateSelected>b__3() { }

	// RVA: 0x40822E4 Offset: 0x40822E4 VA: 0x40822E4
	internal void <OnTemplateSelected>b__4(WorkshopBasicInfo info) { }
}
