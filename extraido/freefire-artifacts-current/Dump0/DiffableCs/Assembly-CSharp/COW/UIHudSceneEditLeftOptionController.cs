// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSceneEditLeftOptionController : UIHudUGCTutorialRestrictionBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18742
{

	// Fields
	private const string LOCK_VIEW_ICON = "UI_Customize_sj_icon";
	private const string FREE_VIEW_ICON = "UI_Customize_sj_icon1";
	private const string SINGLE_SELECTION_ICON = "FF_ingame_hud_UGC_multiple";
	private const string MULTIPLE_SELECTION_ICON = "FF_ingame_hud_UGC_multiple1";
	private const string BOX_SELECT_ICON = "FF_ingame_hud_UGC_selectbox";
	private const string BOX_SELECT_ACTIVE_ICON = "FF_ingame_hud_UGC_selectbox1";
	private const string ResMgrIconActive = "UI_Customize_Resource-_icon01";
	private const string ResMgrIconInActive = "UI_Customize_Resource _icon";
	private UIHudSceneEditLeftOptionView m_View; // 0xB8
	private BNOIPMIBMLF m_Game; // 0xC0
	private UISceneEditGameScene m_Scene; // 0xC8
	private bool m_HasTutorialUrl; // 0xD0
	private UIModelSceneEdit m_ModelSceneEdit; // 0xD8
	private UIModelUGCModeEdit m_ModelUGCModeEdit; // 0xE0
	private bool m_ExportingData; // 0xE8
	private UIHudSceneEditCameraViewportController m_CameraViewportController; // 0xF0
	private UIUGCDebuggerConsole m_DebugConsoleWindow; // 0xF8
	private UIModeEditPanelController m_ModeSettingController; // 0x100
	private UIHudSceneEditMessageButtonController m_MessageButtonController; // 0x108
	private UIUnBlockOtherHudScript m_MoreBtnsScript; // 0x110
	private bool m_ConsoleTips; // 0x118
	private SceneEditAgent m_Agent; // 0x120

	// Properties
	private SceneEditAgent Agent { get; }
	public UIModeEditPanelController ModeSettingController { get; }

	// Methods

	// RVA: 0x28BB338 Offset: 0x28BB338 VA: 0x28BB338
	public static ResourceID GetResourceID() { }

	// RVA: 0x28BB3E4 Offset: 0x28BB3E4 VA: 0x28BB3E4
	private SceneEditAgent get_Agent() { }

	// RVA: 0x28BB4F4 Offset: 0x28BB4F4 VA: 0x28BB4F4
	public UIModeEditPanelController get_ModeSettingController() { }

	// RVA: 0x28BB554 Offset: 0x28BB554 VA: 0x28BB554 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x28BCFA0 Offset: 0x28BCFA0 VA: 0x28BCFA0
	private void OnBtnDescChange() { }

	// RVA: 0x28BD270 Offset: 0x28BD270 VA: 0x28BD270 Slot: 57
	protected override void OnAfterTutorialRestrictionApplied() { }

	// RVA: 0x28BD2F0 Offset: 0x28BD2F0 VA: 0x28BD2F0
	private void OnClickMoreSettingBtn() { }

	// RVA: 0x28BD418 Offset: 0x28BD418 VA: 0x28BD418
	private void OnClickUndoBtn() { }

	// RVA: 0x28BD618 Offset: 0x28BD618 VA: 0x28BD618
	private void OnClickRedoBtn() { }

	// RVA: 0x28BD78C Offset: 0x28BD78C VA: 0x28BD78C
	private void OnRefreshUndoBtnState() { }

	// RVA: 0x28BD844 Offset: 0x28BD844 VA: 0x28BD844
	private void OnRefreshRedoBtnState() { }

	// RVA: 0x28BD8FC Offset: 0x28BD8FC VA: 0x28BD8FC
	private void OnBtnMultipleSelection() { }

	// RVA: 0x28BDB2C Offset: 0x28BDB2C VA: 0x28BDB2C
	private void OnBtnBoxSelect() { }

	// RVA: 0x28BDD54 Offset: 0x28BDD54 VA: 0x28BDD54
	private void OnBtnSwitchSigh() { }

	// RVA: 0x28BDF1C Offset: 0x28BDF1C VA: 0x28BDF1C
	private void TutorialSetting() { }

	// RVA: 0x28BE0A4 Offset: 0x28BE0A4 VA: 0x28BE0A4
	private void OnSaveBtnRefresh(bool isChanged) { }

	// RVA: 0x28BE1D4 Offset: 0x28BE1D4 VA: 0x28BE1D4
	private void OnErrorRefresh() { }

	// RVA: 0x28BE388 Offset: 0x28BE388 VA: 0x28BE388
	private void OpenModeSettingWindow() { }

	// RVA: 0x28BE6F8 Offset: 0x28BE6F8 VA: 0x28BE6F8
	private void CloseAndReopenModeSettingWindow(bool reopen) { }

	// RVA: 0x28BE8E4 Offset: 0x28BE8E4 VA: 0x28BE8E4
	private void CloseModeSettingWindow(UiHudCloseModeeditpanelContext ctx) { }

	// RVA: 0x28BEA8C Offset: 0x28BEA8C VA: 0x28BEA8C
	private void TryOpenModeSettingWindow(UiHudOpenModeeditpanelContext ctx) { }

	[IteratorStateMachine]
	// RVA: 0x28BE81C Offset: 0x28BE81C VA: 0x28BE81C
	private IEnumerator CloseAndReopenModeSettingWindowCoro(bool show = true) { }

	// RVA: 0x28BEBC4 Offset: 0x28BEBC4 VA: 0x28BEBC4
	private void OnClickOpenHudEditorBtn() { }

	// RVA: 0x28BECF0 Offset: 0x28BECF0 VA: 0x28BECF0
	private void OnPaintModeChange(bool status) { }

	// RVA: 0x28BEE7C Offset: 0x28BEE7C VA: 0x28BEE7C
	private void OnTemplateChange(UiHudUgcModeOrTemplateChangedContext ctx) { }

	// RVA: 0x28BF02C Offset: 0x28BF02C VA: 0x28BF02C
	private void OnModeSettingVarCtrlJump(UGCSetParamData ctx) { }

	// RVA: 0x28BF224 Offset: 0x28BF224 VA: 0x28BF224
	private void OnHideExpandTips() { }

	// RVA: 0x28BF33C Offset: 0x28BF33C VA: 0x28BF33C
	private void OnRefreshExpandTips() { }

	// RVA: 0x28BF460 Offset: 0x28BF460 VA: 0x28BF460
	private void OnAttributeChanged(bool show) { }

	// RVA: 0x28BF554 Offset: 0x28BF554 VA: 0x28BF554
	private void RefreshShow() { }

	// RVA: 0x28BFB58 Offset: 0x28BFB58 VA: 0x28BFB58
	private void OnCameraModeChanged() { }

	// RVA: 0x28BEF14 Offset: 0x28BEF14 VA: 0x28BEF14
	private void UpdateModeRelated(bool defaultBuildSetting) { }

	// RVA: 0x28BFC8C Offset: 0x28BFC8C VA: 0x28BFC8C
	private void OnSceneLoaded() { }

	// RVA: 0x28BFCEC Offset: 0x28BFCEC VA: 0x28BFCEC
	private void InieModeSettingController() { }

	// RVA: 0x28BFDE8 Offset: 0x28BFDE8 VA: 0x28BFDE8
	private void OnPaintBtnClick() { }

	// RVA: 0x28C0000 Offset: 0x28C0000 VA: 0x28C0000
	private void OnClickSaveSceneBtn() { }

	// RVA: 0x28C01F4 Offset: 0x28C01F4 VA: 0x28C01F4
	private void OnClickBackBtn() { }

	// RVA: 0x28C0254 Offset: 0x28C0254 VA: 0x28C0254
	public void RequestExitEditor() { }

	// RVA: 0x28C0528 Offset: 0x28C0528 VA: 0x28C0528
	private bool CanRepublish() { }

	// RVA: 0x28C0724 Offset: 0x28C0724 VA: 0x28C0724
	private static bool TryGetLastTutorialTaskIndex(UGCTutorialSequenceData sequenceData, out int lastLevelIndex, out int lastTaskIndex) { }

	// RVA: 0x28C08B4 Offset: 0x28C08B4 VA: 0x28C08B4
	private static bool HasReachedTutorialTask(int currentLevelIndex, int currentTaskIndex, int targetLevelIndex, int targetTaskIndex) { }

	// RVA: 0x28C094C Offset: 0x28C094C VA: 0x28C094C
	private void OnClickOpenConsoleBtn() { }

	// RVA: 0x28C0C04 Offset: 0x28C0C04 VA: 0x28C0C04
	private void OnSighExpandBtn() { }

	// RVA: 0x28C0DB0 Offset: 0x28C0DB0 VA: 0x28C0DB0
	private void OnClickToCloseMoreBtns(List<GameObject> hits) { }

	// RVA: 0x28C0FDC Offset: 0x28C0FDC VA: 0x28C0FDC
	private void OnExtendBtn() { }

	// RVA: 0x28C111C Offset: 0x28C111C VA: 0x28C111C
	private void OnClickResMgrBtn() { }

	// RVA: 0x28C1190 Offset: 0x28C1190 VA: 0x28C1190
	private void OnShopEditBtnClick() { }

	// RVA: 0x28C1298 Offset: 0x28C1298 VA: 0x28C1298
	private void OnOpenPlotEditorBtnClick() { }

	// RVA: 0x28C13EC Offset: 0x28C13EC VA: 0x28C13EC
	private void OnOpenPerformanceEditorBtnClick() { }

	// RVA: 0x28C1504 Offset: 0x28C1504 VA: 0x28C1504
	private void OnTutorialBtnClick() { }

	// RVA: 0x28C168C Offset: 0x28C168C VA: 0x28C168C
	public void OnGraphEditBtnClick() { }

	// RVA: 0x28C1880 Offset: 0x28C1880 VA: 0x28C1880
	private void OnResourceShopBtnClick() { }

	// RVA: 0x28BCEA4 Offset: 0x28BCEA4 VA: 0x28BCEA4
	private void RefreshOpenHudEditorBtn() { }

	// RVA: 0x28C1A0C Offset: 0x28C1A0C VA: 0x28C1A0C
	private void OnBoxSelectChanged() { }

	[IDTag(0)]
	// RVA: 0x28C1B40 Offset: 0x28C1B40 VA: 0x28C1B40
	private void OnGameModeChanged(uint data) { }

	[IDTag(1)]
	// RVA: 0x28C1BA8 Offset: 0x28C1BA8 VA: 0x28C1BA8
	private void OnGameModeChanged(UiHudSceneeditModetemplatechangedContext data) { }

	// RVA: 0x28C1C10 Offset: 0x28C1C10 VA: 0x28C1C10
	private void OnResMgrModeChanged(bool active, bool flag1) { }

	// RVA: 0x28C1CE4 Offset: 0x28C1CE4 VA: 0x28C1CE4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x28C1D64 Offset: 0x28C1D64 VA: 0x28C1D64 Slot: 59
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x28C1DF0 Offset: 0x28C1DF0 VA: 0x28C1DF0 Slot: 58
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x28C1EBC Offset: 0x28C1EBC VA: 0x28C1EBC
	public UIWidget GetTutorialBackButtonWidget() { }

	// RVA: 0x28C20CC Offset: 0x28C20CC VA: 0x28C20CC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x28C20D4 Offset: 0x28C20D4 VA: 0x28C20D4
	private void <OnClickSaveSceneBtn>b__59_0(EExportFailReason reason) { }

	// RVA: 0x28C22C8 Offset: 0x28C22C8 VA: 0x28C22C8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x28C22D0 Offset: 0x28C22D0 VA: 0x28C22D0
	public void <>iFixBaseProxy_OnAfterTutorialRestrictionApplied() { }

	// RVA: 0x28C22D8 Offset: 0x28C22D8 VA: 0x28C22D8
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CloseAndReopenModeSettingWindowCoro>d__45 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18741
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudSceneEditLeftOptionController <>4__this; // 0x20
	public bool show; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x28BEB98 Offset: 0x28BEB98 VA: 0x28BEB98
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x28C22E0 Offset: 0x28C22E0 VA: 0x28C22E0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x28C22E4 Offset: 0x28C22E4 VA: 0x28C22E4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x28C23A0 Offset: 0x28C23A0 VA: 0x28C23A0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x28C23A8 Offset: 0x28C23A8 VA: 0x28C23A8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x28C23E8 Offset: 0x28C23E8 VA: 0x28C23E8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
