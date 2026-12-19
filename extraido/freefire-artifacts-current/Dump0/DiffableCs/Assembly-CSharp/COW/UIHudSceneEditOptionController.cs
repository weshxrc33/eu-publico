// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSceneEditOptionController : UIHudUGCTutorialRestrictionBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18752
{

	// Fields
	private UIHudSceneEditOptionView m_View; // 0xB8
	private UIModelSceneEdit m_ModelSceneEdit; // 0xC0
	private UIHudSceneEditCodeSearchController m_SceneEditCodeSearchCtrl; // 0xC8
	private BNOIPMIBMLF m_Game; // 0xD0
	private SceneEditAgent m_Agent; // 0xD8
	private UIUGCDebuggerOpen m_DebugOpenWindow; // 0xE0
	private bool m_ItemPanelShown; // 0xE8
	private bool m_ItemPanelFold; // 0xE9
	private bool m_MoreSettingPanelPop; // 0xEA
	private bool m_MorePanelPop; // 0xEB
	private bool m_PaintModePanelPop; // 0xEC
	private bool m_ItemGenPanelPop; // 0xED
	private bool m_ResMrgPanelPop; // 0xEE
	private bool m_AttributePanelPop; // 0xEF
	private bool m_SkyBoxPanelPop; // 0xF0

	// Properties
	private SceneEditAgent Agent { get; }
	private UIUGCDebuggerOpen DebugOpenWindow { get; }

	// Methods

	// RVA: 0x28C9DE8 Offset: 0x28C9DE8 VA: 0x28C9DE8
	private SceneEditAgent get_Agent() { }

	// RVA: 0x28C9EF8 Offset: 0x28C9EF8 VA: 0x28C9EF8
	private UIUGCDebuggerOpen get_DebugOpenWindow() { }

	// RVA: 0x28CA140 Offset: 0x28CA140 VA: 0x28CA140
	public static ResourceID GetResourceID() { }

	// RVA: 0x28CA1EC Offset: 0x28CA1EC VA: 0x28CA1EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x28CB630 Offset: 0x28CB630 VA: 0x28CB630
	private void Update() { }

	// RVA: 0x28CB454 Offset: 0x28CB454 VA: 0x28CB454
	private void OnBtnDescChange() { }

	// RVA: 0x28CB708 Offset: 0x28CB708 VA: 0x28CB708
	private void OnItemPanelChanged(bool flag, bool flag1) { }

	// RVA: 0x28CB898 Offset: 0x28CB898 VA: 0x28CB898
	private void OnMoreSettingAppear() { }

	// RVA: 0x28CB900 Offset: 0x28CB900 VA: 0x28CB900
	private void OnMoreAppear() { }

	// RVA: 0x28CB968 Offset: 0x28CB968 VA: 0x28CB968
	private void OnSkyBoxAppear() { }

	// RVA: 0x28CB9D0 Offset: 0x28CB9D0 VA: 0x28CB9D0
	private void OnSkyBoxDisappear() { }

	// RVA: 0x28CBA34 Offset: 0x28CBA34 VA: 0x28CBA34
	private void OnMoreDisappear(bool showToggle) { }

	// RVA: 0x28CBAA0 Offset: 0x28CBAA0 VA: 0x28CBAA0
	private void OnMoreSttingDisappear(bool showToggle) { }

	// RVA: 0x28CBB0C Offset: 0x28CBB0C VA: 0x28CBB0C
	private void OnPaintModePanelAppear() { }

	// RVA: 0x28CBB74 Offset: 0x28CBB74 VA: 0x28CBB74
	private void OnPaintModePanelDispear(bool showToggle) { }

	// RVA: 0x28CBBE0 Offset: 0x28CBBE0 VA: 0x28CBBE0
	private void OnItemGenPanelAppear() { }

	// RVA: 0x28CBC48 Offset: 0x28CBC48 VA: 0x28CBC48
	private void OnItemGenPanelDispear(bool showToggle) { }

	// RVA: 0x28CBCB4 Offset: 0x28CBCB4 VA: 0x28CBCB4
	private void OnResMgrModeChanged(bool flag, bool flag1) { }

	// RVA: 0x28CBD34 Offset: 0x28CBD34 VA: 0x28CBD34
	private void OnAttributeChanged(bool show) { }

	// RVA: 0x28CBDA0 Offset: 0x28CBDA0 VA: 0x28CBDA0
	private void OnPaintModeChange(bool value) { }

	// RVA: 0x28CBE48 Offset: 0x28CBE48 VA: 0x28CBE48
	private void OnSceneEditPrefabChosen() { }

	// RVA: 0x28CC04C Offset: 0x28CC04C VA: 0x28CC04C
	private void OnCameraModeChange() { }

	// RVA: 0x28CBEA8 Offset: 0x28CBEA8 VA: 0x28CBEA8
	private void RefreshPositionBtn() { }

	// RVA: 0x28CB78C Offset: 0x28CB78C VA: 0x28CB78C
	private void RefreshPos() { }

	// RVA: 0x28CC0AC Offset: 0x28CC0AC VA: 0x28CC0AC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x28CC124 Offset: 0x28CC124 VA: 0x28CC124 Slot: 57
	protected override void OnAfterTutorialRestrictionApplied() { }

	// RVA: 0x28CC21C Offset: 0x28CC21C VA: 0x28CC21C Slot: 58
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x28CC524 Offset: 0x28CC524 VA: 0x28CC524 Slot: 59
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x28CC5B0 Offset: 0x28CC5B0 VA: 0x28CC5B0
	private void OnClickChangeLookBtn() { }

	// RVA: 0x28CC73C Offset: 0x28CC73C VA: 0x28CC73C
	private void OnClickChangeEditBtn() { }

	// RVA: 0x28CC9DC Offset: 0x28CC9DC VA: 0x28CC9DC
	private void OnQuitPreviewBtn() { }

	// RVA: 0x28CCAB8 Offset: 0x28CCAB8 VA: 0x28CCAB8
	private void OnPreviewModeBtn() { }

	// RVA: 0x28CCB3C Offset: 0x28CCB3C VA: 0x28CCB3C
	private void OnFocusBtnClick() { }

	// RVA: 0x28CCD30 Offset: 0x28CCD30 VA: 0x28CCD30
	private void OnClickGoToMatchBtn() { }

	// RVA: 0x28CCE2C Offset: 0x28CCE2C VA: 0x28CCE2C
	private void OnClickDebugSettingBtn() { }

	// RVA: 0x28CCEB4 Offset: 0x28CCEB4 VA: 0x28CCEB4
	private void OnModeChanged(uint data) { }

	// RVA: 0x28CB020 Offset: 0x28CB020 VA: 0x28CB020
	private void RefreshButtonVisible() { }

	// RVA: 0x28CCF1C Offset: 0x28CCF1C VA: 0x28CCF1C
	private void OnEnterPreviewMode(bool enter) { }

	// RVA: 0x28CD0CC Offset: 0x28CD0CC VA: 0x28CD0CC
	private void OnGameModeChange(uint data) { }

	// RVA: 0x28CD33C Offset: 0x28CD33C VA: 0x28CD33C
	private void OnClickGMVerifyBtn() { }

	// RVA: 0x28CD398 Offset: 0x28CD398 VA: 0x28CD398
	private void OnOpenDebugFromGraph(string text) { }

	// RVA: 0x28CD410 Offset: 0x28CD410 VA: 0x28CD410
	private void TutorialDebugOpenBtn() { }

	// RVA: 0x28CD578 Offset: 0x28CD578 VA: 0x28CD578
	public UIWidget GetTutorialChangeLookButtonWidget() { }

	// RVA: 0x28CD788 Offset: 0x28CD788 VA: 0x28CD788
	public UIWidget GetTutorialChangeEditButtonWidget() { }

	// RVA: 0x28CD998 Offset: 0x28CD998 VA: 0x28CD998
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x28CD9A0 Offset: 0x28CD9A0 VA: 0x28CD9A0
	private void <OnUIInit>b__20_0() { }

	[CompilerGenerated]
	// RVA: 0x28CD9A4 Offset: 0x28CD9A4 VA: 0x28CD9A4
	private void <OnGameModeChange>b__55_0() { }

	// RVA: 0x28CD9A8 Offset: 0x28CD9A8 VA: 0x28CD9A8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x28CD9B0 Offset: 0x28CD9B0 VA: 0x28CD9B0
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x28CD9B8 Offset: 0x28CD9B8 VA: 0x28CD9B8
	public void <>iFixBaseProxy_OnAfterTutorialRestrictionApplied() { }
}
