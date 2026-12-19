// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWorkshopTemplateHelpController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 18974
{

	// Fields
	private UIWorkshopTemplateHelpView m_View; // 0xF0
	private UIModelSceneEdit m_Model; // 0xF8
	private UIModelOptionalDownload m_ModelDownload; // 0x100
	private SceneEditSlotInfo m_Info; // 0x108
	private string m_Code; // 0x110
	private Vector3 m_FirstPos; // 0x118
	private Vector3 m_SecondPos; // 0x124
	private List<UIWorkshopModeTagController> m_Tags; // 0x130
	private List<UIWorkshopTagCommentController> m_Comments; // 0x138
	private bool m_UGCCommentOpen; // 0x140
	private UIUGCHotIndicatorController m_IndicatorController; // 0x148
	private EUGCScene m_Scene; // 0x150
	private EUGCWndFrom m_WndFrom; // 0x154
	private UINewDownloadInfoController m_OptionalMapResDownloader; // 0x158
	protected UGCSimpleDownloadTask m_ResDownloadTask; // 0x160
	private EOpenWorkshopDetailFrom m_WorkshopDetailWndFrom; // 0x168
	private int m_WorkshopDetailWndTab; // 0x16C

	// Properties
	public EOpenWorkshopDetailFrom WorkshopDetailWndFrom { get; set; }
	public int WorkshopDetailWndTab { get; set; }

	// Methods

	// RVA: 0x298C850 Offset: 0x298C850 VA: 0x298C850
	public static ResourceID GetResourceID() { }

	// RVA: 0x298C8FC Offset: 0x298C8FC VA: 0x298C8FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x298D2D8 Offset: 0x298D2D8 VA: 0x298D2D8
	public void DelayCallClose() { }

	// RVA: 0x298D33C Offset: 0x298D33C VA: 0x298D33C
	private void UpdateCommentUI() { }

	// RVA: 0x298D604 Offset: 0x298D604 VA: 0x298D604 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x298D69C Offset: 0x298D69C VA: 0x298D69C Slot: 59
	public override int GlassDelay() { }

	// RVA: 0x298D6FC Offset: 0x298D6FC VA: 0x298D6FC
	public void SetUIDataBySceneEditSlotInfo(SceneEditSlotInfo info, EUGCScene scene, EUGCWndFrom wndFrom) { }

	// RVA: 0x298F6B8 Offset: 0x298F6B8 VA: 0x298F6B8
	private void PopCreateRoomWindow() { }

	// RVA: 0x298F8A4 Offset: 0x298F8A4 VA: 0x298F8A4
	private void OnCopyWorkshopCodeClick() { }

	// RVA: 0x298FB14 Offset: 0x298FB14 VA: 0x298FB14
	private void OnSubscribeClick() { }

	// RVA: 0x298FD28 Offset: 0x298FD28 VA: 0x298FD28
	private void ShowConfirmWindow() { }

	// RVA: 0x298FFE4 Offset: 0x298FFE4 VA: 0x298FFE4
	private void OnOkBtnClick() { }

	// RVA: 0x2990114 Offset: 0x2990114 VA: 0x2990114
	private void OnCancelBtnClick() { }

	// RVA: 0x29902AC Offset: 0x29902AC VA: 0x29902AC
	private void OnShareClick() { }

	// RVA: 0x29904C4 Offset: 0x29904C4 VA: 0x29904C4
	private void OnReportClick() { }

	// RVA: 0x299066C Offset: 0x299066C VA: 0x299066C
	public EOpenWorkshopDetailFrom get_WorkshopDetailWndFrom() { }

	// RVA: 0x29906CC Offset: 0x29906CC VA: 0x29906CC
	public void set_WorkshopDetailWndFrom(EOpenWorkshopDetailFrom value) { }

	// RVA: 0x2990734 Offset: 0x2990734 VA: 0x2990734
	public int get_WorkshopDetailWndTab() { }

	// RVA: 0x2990794 Offset: 0x2990794 VA: 0x2990794
	public void set_WorkshopDetailWndTab(int value) { }

	// RVA: 0x29907FC Offset: 0x29907FC VA: 0x29907FC
	private void OnBtnPreviewClick() { }

	// RVA: 0x2990A6C Offset: 0x2990A6C VA: 0x2990A6C
	private void OnFullScreenClick() { }

	// RVA: 0x2990C78 Offset: 0x2990C78 VA: 0x2990C78
	private void OnAuthorNameClick() { }

	// RVA: 0x2990DA0 Offset: 0x2990DA0 VA: 0x2990DA0
	private void OnAddCommentClick() { }

	// RVA: 0x2991010 Offset: 0x2991010 VA: 0x2991010
	private void OnBtnSaveClick() { }

	// RVA: 0x298F944 Offset: 0x298F944 VA: 0x298F944
	private void CopyToClipBoard(string code) { }

	// RVA: 0x299108C Offset: 0x299108C VA: 0x299108C
	private void UpdateSubscribeState() { }

	// RVA: 0x299114C Offset: 0x299114C VA: 0x299114C Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2991418 Offset: 0x2991418 VA: 0x2991418 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x298F07C Offset: 0x298F07C VA: 0x298F07C
	private bool RefreshOptionalMapResDownloader(bool showDownloadPop = false) { }

	// RVA: 0x29914D8 Offset: 0x29914D8 VA: 0x29914D8
	private void ShowDownload() { }

	// RVA: 0x29915D8 Offset: 0x29915D8 VA: 0x29915D8
	private void HideDownload() { }

	// RVA: 0x29916D8 Offset: 0x29916D8 VA: 0x29916D8
	private void OnUGCResDownloaderClick() { }

	// RVA: 0x2991768 Offset: 0x2991768 VA: 0x2991768
	private void OnMaskClick() { }

	// RVA: 0x29917CC Offset: 0x29917CC VA: 0x29917CC
	private void OnCrownBtnClick() { }

	// RVA: 0x29919F8 Offset: 0x29919F8 VA: 0x29919F8
	private void OnBtnCloseClick() { }

	// RVA: 0x298DF40 Offset: 0x298DF40 VA: 0x298DF40
	private void RefreshTags(uint[] tagsInfo, uint gameMode) { }

	// RVA: 0x298E4E4 Offset: 0x298E4E4 VA: 0x298E4E4
	private void RefreshComments() { }

	// RVA: 0x2991A5C Offset: 0x2991A5C VA: 0x2991A5C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2991A64 Offset: 0x2991A64 VA: 0x2991A64
	private void <OnUIInit>b__16_0(UiOptionaldownloadpopCancelContext obj) { }

	// RVA: 0x2991A68 Offset: 0x2991A68 VA: 0x2991A68
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2991A70 Offset: 0x2991A70 VA: 0x2991A70
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2991A78 Offset: 0x2991A78 VA: 0x2991A78
	public int <>iFixBaseProxy_GlassDelay() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18973
{

	// Fields
	public static readonly UIWorkshopTemplateHelpController.<>c <>9; // 0x0
	public static Comparison<WorkshopCommentTag> <>9__55_0; // 0x8

	// Methods

	// RVA: 0x29AB608 Offset: 0x29AB608 VA: 0x29AB608
	private static void .cctor() { }

	// RVA: 0x29AB66C Offset: 0x29AB66C VA: 0x29AB66C
	public void .ctor() { }

	// RVA: 0x29AB674 Offset: 0x29AB674 VA: 0x29AB674
	internal int <RefreshComments>b__55_0(WorkshopCommentTag a, WorkshopCommentTag b) { }
}
