// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudCustomController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 21309
{

	// Fields
	private Vector3 m_BottomViewDefaultPos; // 0xF0
	private UIHudCustomView m_View; // 0x100
	private static bool s_LayoutOriginCaptured; // 0x0
	private static Vector3 s_BottomViewOrigin; // 0x4
	private static Vector3 s_DescLabelOrigin; // 0x10
	private static Vector3 s_MoveableLogoOrigin; // 0x1C
	private static Vector3 s_TopPanelOrigin; // 0x28
	private static Vector3 s_ButtonGridOrigin; // 0x34
	private static int s_WidgetBGOriginHeight; // 0x40
	private CustomHudItem m_CurrentHudItem; // 0x108
	private HudConfigItem m_HudConfigItem; // 0x110
	private int m_CurPresetIndex; // 0x118
	private List<CustomHudItem> m_CustomHudList; // 0x120
	private Dictionary<string, HudConfigItem> m_TemporaryConfigDatas; // 0x128
	private List<string> m_EnableHiddenList; // 0x130
	public const string ClickLogStr = "HudCustom";
	public const string UIHudGrenadeBtnName = "HudGrenadeChange";
	private const string m_LeftFireName = "HudAuxFire";
	private const string m_AuxAimName = "HudAuxAim";
	private const string m_JoystickName = "HudMovingJoystick";
	private const string m_UIHudGrenadeBtnName2 = "HudGrenadeChange2";
	private const string m_UIHudThumbUpBtnName = "HudThumbUp";
	private const string m_UIHudAge18LogoName = "HudLoginAge18";
	private const int HEIGHT_BUTTONS = 86;
	private const int HEIGHT_ADJUST = 262;
	private const int HEIGHT_ADJUST_WITH_HIDE = 300;
	private const int HEIGHT_DIRECTIONS = 341;
	private const float PRESSED_INTERVAL = 0.5;
	private const int HEIGHT_SMART_ADJUST = 40;
	public const int HudKillNotificationWidth = 208;
	public const int HudKillNotificationHeight = 90;
	private float m_DefaultDragThreshold; // 0x138
	private float m_CustomDragThreshold; // 0x13C
	private float m_DefaultMouseDragThreshold; // 0x140
	private float m_CustomMouseDragThreshold; // 0x144
	private BoxCollider m_GrenadeCollider; // 0x148
	private UICamera m_UICamera; // 0x150
	private EdgeDetectHudItem m_GrenadeEdgeDetect; // 0x158
	private EdgeDetectHudItem m_GrenadeEdgeDetect2; // 0x160
	private EdgeDetectHudItem m_Age18Logo; // 0x168
	private int m_CurrentGrenadeDirection; // 0x170
	private int m_CurrentGrenadeDirection2; // 0x174
	private bool m_IsChangeToDefault; // 0x178
	private List<Transform> m_RemainInfo; // 0x180
	private List<Transform> m_Settinfo; // 0x188
	private Dictionary<uint, UIButton> m_SizeButtons; // 0x190
	private int pre_preset; // 0x198
	private Nullable<float> m_LastPressTime; // 0x19C
	private float m_PixelSize; // 0x1A4
	private float m_BtnScaleMinPct; // 0x1A8
	private float m_BtnScaleMaxPct; // 0x1AC
	private float m_BtnAlphaMinPct; // 0x1B0
	private float m_BtnAlphaMaxPct; // 0x1B4
	private HudSmartAdjustHelper m_SmartAdjustHelper; // 0x1B8
	private UIHudCustomController.TweenHeightType m_TweenHeightType; // 0x1C0

	// Properties
	private float pixelSize { get; }

	// Methods

	// RVA: 0x34B6C80 Offset: 0x34B6C80 VA: 0x34B6C80
	private float get_pixelSize() { }

	// RVA: 0x34B6EC8 Offset: 0x34B6EC8 VA: 0x34B6EC8
	public static ResourceID GetResourceID() { }

	// RVA: 0x34B6F74 Offset: 0x34B6F74 VA: 0x34B6F74 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x34B709C Offset: 0x34B709C VA: 0x34B709C Slot: 54
	protected override bool UseInGamePreInstancePoolReturn() { }

	// RVA: 0x34B70FC Offset: 0x34B70FC VA: 0x34B70FC
	private void Update() { }

	// RVA: 0x34B78E8 Offset: 0x34B78E8 VA: 0x34B78E8
	private void UpdateWeaponSwitchHudConfig() { }

	// RVA: 0x34B716C Offset: 0x34B716C VA: 0x34B716C
	private void CheckHudSettingBg() { }

	// RVA: 0x34B75D8 Offset: 0x34B75D8 VA: 0x34B75D8
	private void CheckAndPressSizeButton() { }

	// RVA: 0x34B8218 Offset: 0x34B8218 VA: 0x34B8218
	private float ResolveAlphaMinPctFor(HudConfigItem cfg) { }

	// RVA: 0x34B8320 Offset: 0x34B8320 VA: 0x34B8320
	private void UpdateAlphaSliderRangeForCurrent() { }

	// RVA: 0x34B8450 Offset: 0x34B8450 VA: 0x34B8450
	private void InitBtnScaleRangeConfig() { }

	// RVA: 0x34B8644 Offset: 0x34B8644 VA: 0x34B8644 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34BBD28 Offset: 0x34BBD28 VA: 0x34BBD28 Slot: 73
	public override void OnPopupWindowListChange() { }

	// RVA: 0x34BBDBC Offset: 0x34BBDBC VA: 0x34BBDBC Slot: 75
	public override void OnNavigationBack() { }

	// RVA: 0x34BBE50 Offset: 0x34BBE50 VA: 0x34BBE50 Slot: 76
	public override void OnNavigationClosed() { }

	// RVA: 0x34BBEB4 Offset: 0x34BBEB4 VA: 0x34BBEB4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x34BCA88 Offset: 0x34BCA88 VA: 0x34BCA88 Slot: 55
	protected override void OnRecycleUIGameObject() { }

	// RVA: 0x34BCF4C Offset: 0x34BCF4C VA: 0x34BCF4C Slot: 78
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x34BD29C Offset: 0x34BD29C VA: 0x34BD29C Slot: 79
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x34BA990 Offset: 0x34BA990 VA: 0x34BA990
	private void InitHudCustomDragThreshold() { }

	// RVA: 0x34BB4C8 Offset: 0x34BB4C8 VA: 0x34BB4C8
	private void InitTopPanelDropItem() { }

	// RVA: 0x34BB3A4 Offset: 0x34BB3A4 VA: 0x34BB3A4
	private void SetHudCustomDragThreshold(bool state) { }

	// RVA: 0x34BA868 Offset: 0x34BA868 VA: 0x34BA868
	private void SelectDefaultPreset() { }

	// RVA: 0x34BD740 Offset: 0x34BD740 VA: 0x34BD740
	private void ChangePresetBtnClick(int index) { }

	// RVA: 0x34BDC74 Offset: 0x34BDC74 VA: 0x34BDC74
	private void OnPrevPresetClick() { }

	// RVA: 0x34BDD3C Offset: 0x34BDD3C VA: 0x34BDD3C
	private void OnNextPresetClick() { }

	// RVA: 0x34BDE04 Offset: 0x34BDE04 VA: 0x34BDE04
	private void OnArrowClicked() { }

	// RVA: 0x34BE3C4 Offset: 0x34BE3C4 VA: 0x34BE3C4
	private void OnCloseButtonClick(int from = 262, int to = 86) { }

	// RVA: 0x34BE12C Offset: 0x34BE12C VA: 0x34BE12C
	private void OnExpandClicked(int from = 86, int to = 262) { }

	// RVA: 0x34BE630 Offset: 0x34BE630 VA: 0x34BE630
	private void PlayMoveableLogoTween(int from, int to) { }

	// RVA: 0x34BE778 Offset: 0x34BE778 VA: 0x34BE778
	private void OnSizeUpButtonClick() { }

	// RVA: 0x34BE7E8 Offset: 0x34BE7E8 VA: 0x34BE7E8
	private void OnSizeRightButtonClick() { }

	// RVA: 0x34BE858 Offset: 0x34BE858 VA: 0x34BE858
	private void OnSizeDownButtonClick() { }

	// RVA: 0x34BE8C8 Offset: 0x34BE8C8 VA: 0x34BE8C8
	private void OnSizeLeftButtonClick() { }

	// RVA: 0x34B7E28 Offset: 0x34B7E28 VA: 0x34B7E28
	private void OnSizeButtonClickInternal(UIHudCustomController.SizeButtonType sizeButtonType) { }

	// RVA: 0x34BE938 Offset: 0x34BE938 VA: 0x34BE938
	private void ExpandAdjustContainer() { }

	// RVA: 0x34BF040 Offset: 0x34BF040 VA: 0x34BF040
	private void RefreshAdjustContainer() { }

	// RVA: 0x34BF5AC Offset: 0x34BF5AC VA: 0x34BF5AC
	private bool CheckEnableSizeAdjust(string name) { }

	// RVA: 0x34BEF9C Offset: 0x34BEF9C VA: 0x34BEF9C
	private bool CheckEnableLeftAligned(string name) { }

	// RVA: 0x34BEEBC Offset: 0x34BEEBC VA: 0x34BEEBC
	private bool CheckEnableHudSeparated(string name) { }

	// RVA: 0x34BED84 Offset: 0x34BED84 VA: 0x34BED84
	private bool CheckEnableHidden(string name) { }

	// RVA: 0x34BAA20 Offset: 0x34BAA20 VA: 0x34BAA20
	private void OnHudPressed(CustomHudItem ctx) { }

	// RVA: 0x34BDF24 Offset: 0x34BDF24 VA: 0x34BDF24
	private int GetHeightByHudItem(CustomHudItem hudItem, bool includeDescLabel = true) { }

	// RVA: 0x34BFC74 Offset: 0x34BFC74 VA: 0x34BFC74
	private int GetDescLabelHeight() { }

	// RVA: 0x34C0064 Offset: 0x34C0064 VA: 0x34C0064
	private void OnCurrentHudItemChanged() { }

	// RVA: 0x34C0404 Offset: 0x34C0404 VA: 0x34C0404
	private void FocusHighlight(CustomHudItem pressedItem) { }

	// RVA: 0x34C02A4 Offset: 0x34C02A4 VA: 0x34C02A4
	private void AfterCustomHudItemFocus(CustomHudItem item) { }

	// RVA: 0x34BFF04 Offset: 0x34BFF04 VA: 0x34BFF04
	private void AfterCustomHudItemLostFocus(CustomHudItem item) { }

	// RVA: 0x34C0C4C Offset: 0x34C0C4C VA: 0x34C0C4C
	private void RefreshHudInteractionColliderRegion(bool focused) { }

	// RVA: 0x34C0D10 Offset: 0x34C0D10 VA: 0x34C0D10
	private void RefreshHudHoldGrenadeColliderRegion(bool focused) { }

	// RVA: 0x34C0DD4 Offset: 0x34C0DD4 VA: 0x34C0DD4
	private void RefreshHudTeamParachuteActionColliderRegion(bool focused) { }

	// RVA: 0x34C0E98 Offset: 0x34C0E98 VA: 0x34C0E98
	private void OnHudChangePosition(CustomHudItem ctx) { }

	// RVA: 0x34B8090 Offset: 0x34B8090 VA: 0x34B8090
	private void OnHudChangePositionInternal(CustomHudItem changedItem) { }

	// RVA: 0x34BA7D4 Offset: 0x34BA7D4 VA: 0x34BA7D4
	private void PlayOpenTweenAnim() { }

	// RVA: 0x34C0F04 Offset: 0x34C0F04 VA: 0x34C0F04
	private void InitData() { }

	// RVA: 0x34C1D14 Offset: 0x34C1D14 VA: 0x34C1D14
	private void ChangeHudItemAnchor(string hudName, Transform uihudTrans, EUIAnchor anchor) { }

	// RVA: 0x34C200C Offset: 0x34C200C VA: 0x34C200C
	private void ResetToDefaultConfig() { }

	// RVA: 0x34C11C8 Offset: 0x34C11C8 VA: 0x34C11C8
	public void ChangeHudConfigsTemporary(Dictionary<string, HudConfigItem> configDatas, int garenadDir, int ganenadeDir2, bool isInit = false) { }

	// RVA: 0x34C2394 Offset: 0x34C2394 VA: 0x34C2394
	private void OnResetButtonClick() { }

	// RVA: 0x34C2690 Offset: 0x34C2690 VA: 0x34C2690
	private void OnConfirmButtonClick() { }

	// RVA: 0x34C27F4 Offset: 0x34C27F4 VA: 0x34C27F4
	public bool SaveTemproryConfigDatas(bool skipPosCheck = false) { }

	// RVA: 0x34C3C14 Offset: 0x34C3C14 VA: 0x34C3C14
	private void OnCancelButtonClick() { }

	// RVA: 0x34BD7B8 Offset: 0x34BD7B8 VA: 0x34BD7B8
	private void ChangePresetIndexPreCheck(int index) { }

	// RVA: 0x34C3F34 Offset: 0x34C3F34 VA: 0x34C3F34
	public string GetCurPresetKey() { }

	// RVA: 0x34C3B4C Offset: 0x34C3B4C VA: 0x34C3B4C
	private string GetPresetKey(int index) { }

	// RVA: 0x34BD358 Offset: 0x34BD358 VA: 0x34BD358
	private void ChangePresetIndex(int index, bool showPopTips = true) { }

	// RVA: 0x34BB60C Offset: 0x34BB60C VA: 0x34BB60C
	private void RefreshHudLayout() { }

	// RVA: 0x34BA540 Offset: 0x34BA540 VA: 0x34BA540
	private void RefreshSmartHudAdjustToggle() { }

	// RVA: 0x34BA39C Offset: 0x34BA39C VA: 0x34BA39C
	private void CaptureOrRestoreLayoutOrigin() { }

	// RVA: 0x34BCC4C Offset: 0x34BCC4C VA: 0x34BCC4C
	private void RestoreHudCustomLayoutOrigin() { }

	// RVA: 0x34C3F98 Offset: 0x34C3F98 VA: 0x34C3F98
	private void OnSizeSliderBarChange() { }

	// RVA: 0x34C426C Offset: 0x34C426C VA: 0x34C426C
	private void OnSizeSliderBarChangeFinished() { }

	// RVA: 0x34C43F8 Offset: 0x34C43F8 VA: 0x34C43F8
	private void OnLeftAlignedToggleChanged() { }

	// RVA: 0x34BFBA4 Offset: 0x34BFBA4 VA: 0x34BFBA4
	private void UpdateLeftAlignedToggle(UIToggle toggle, bool isLeftAligned) { }

	// RVA: 0x34C45A0 Offset: 0x34C45A0 VA: 0x34C45A0
	private void OnWeaponSeparatedToggleChanged() { }

	// RVA: 0x34C4754 Offset: 0x34C4754 VA: 0x34C4754
	private void OnHiddenStatusChanged() { }

	// RVA: 0x34C495C Offset: 0x34C495C VA: 0x34C495C
	public void OnAlphaSliderBarChange() { }

	// RVA: 0x34C4BE4 Offset: 0x34C4BE4 VA: 0x34C4BE4
	public void OnAlphaSliderBarChangeFinished() { }

	// RVA: 0x34C41D4 Offset: 0x34C41D4 VA: 0x34C41D4
	private float SliderValueToPctValue(float sliderValue, float pctMinValue, float pctMaxValue) { }

	// RVA: 0x34BF658 Offset: 0x34BF658 VA: 0x34BF658
	private float PctValueToSliderValue(float pctValue, float pctMinValue, float pctMaxValue) { }

	// RVA: 0x34BF6F0 Offset: 0x34BF6F0 VA: 0x34BF6F0
	private void WriteValueToSlideBar(UISlider sliderBar, float sliderValue, UILabel label, float pctValue) { }

	// RVA: 0x34BF93C Offset: 0x34BF93C VA: 0x34BF93C
	private void UpdateHiddenToggle(UIToggle toggle, bool isHidden) { }

	// RVA: 0x34BF9D4 Offset: 0x34BF9D4 VA: 0x34BF9D4
	private void UpdateHudWeaponSeparatedToggle(UIToggle toggle, bool isHudSeparated) { }

	// RVA: 0x34BFDD8 Offset: 0x34BFDD8 VA: 0x34BFDD8
	private HudConfigItem GetOrCreateTemporaryConfigData(string hudName) { }

	// RVA: 0x34B7C74 Offset: 0x34B7C74 VA: 0x34B7C74
	private void ChangeHudConfigTemporary(string hudName, HudConfigItem hudConfig, bool isChangeToDefalut = false) { }

	// RVA: 0x34C4DE8 Offset: 0x34C4DE8 VA: 0x34C4DE8
	private void OnHudChanged() { }

	// RVA: 0x34C1114 Offset: 0x34C1114 VA: 0x34C1114
	private void SetConfirmBtnState(bool active) { }

	// RVA: 0x34C4E4C Offset: 0x34C4E4C VA: 0x34C4E4C
	private void OnGrenadeLeftBtnClicked() { }

	// RVA: 0x34C4FF0 Offset: 0x34C4FF0 VA: 0x34C4FF0
	private void OnGrenadeRightBtnClicked() { }

	// RVA: 0x34C5194 Offset: 0x34C5194 VA: 0x34C5194
	private void OnGrenadeTopBtnClicked() { }

	// RVA: 0x34C5330 Offset: 0x34C5330 VA: 0x34C5330
	private void OnGrenadeBottomBtnClicked() { }

	// RVA: 0x34C21AC Offset: 0x34C21AC VA: 0x34C21AC
	private void SetGrenadeBtnExpandDirection(int direction) { }

	// RVA: 0x34C09D0 Offset: 0x34C09D0 VA: 0x34C09D0
	private void RefreshGrenadeBtnInteractionRegion(int direction) { }

	// RVA: 0x34C55B4 Offset: 0x34C55B4 VA: 0x34C55B4
	private CustomHudExpandDirection GetGrenadeBtnExpandContentWithDirection(int direction) { }

	// RVA: 0x34C54D4 Offset: 0x34C54D4 VA: 0x34C54D4
	private UIToggleButton GetGrenadeChangeExpandDirectionToggleBtn(int direction) { }

	// RVA: 0x34B9F94 Offset: 0x34B9F94 VA: 0x34B9F94
	private void PrepareGrenadeBtnComponents() { }

	// RVA: 0x34BA2B4 Offset: 0x34BA2B4 VA: 0x34BA2B4
	private void CollapseGrenadeBtnAllDirections() { }

	// RVA: 0x34C3934 Offset: 0x34C3934 VA: 0x34C3934
	private void ShowPopupMessage(string message) { }

	// RVA: 0x34C37F8 Offset: 0x34C37F8 VA: 0x34C37F8
	private bool ConfigHasChanged() { }

	// RVA: 0x34C5694 Offset: 0x34C5694 VA: 0x34C5694
	private void GenerateShareCodeBtnClick() { }

	// RVA: 0x34BD0E0 Offset: 0x34BD0E0 VA: 0x34BD0E0
	private void OpenGenerateShareCodeWindow(string shareCode) { }

	// RVA: 0x34C5AB4 Offset: 0x34C5AB4 VA: 0x34C5AB4
	private void OpenUseShareCodeWindow() { }

	// RVA: 0x34C5CF0 Offset: 0x34C5CF0 VA: 0x34C5CF0
	public void SetKolViewData(KolHudDetail itemData) { }

	// RVA: 0x34C60D0 Offset: 0x34C60D0 VA: 0x34C60D0
	public void OpenKolPreviewGreyBG() { }

	// RVA: 0x34C61B0 Offset: 0x34C61B0 VA: 0x34C61B0
	private void OnClickClosePreviewButton() { }

	// RVA: 0x34C6214 Offset: 0x34C6214 VA: 0x34C6214
	private void OnSmartHudAdjustToggleChanged() { }

	// RVA: 0x34C6690 Offset: 0x34C6690 VA: 0x34C6690
	private void ResetToSavedConfig() { }

	// RVA: 0x34C67CC Offset: 0x34C67CC VA: 0x34C67CC
	private void OnSmartHudAdjustHelpBtnClicked() { }

	// RVA: 0x34BBB3C Offset: 0x34BBB3C VA: 0x34BBB3C
	private void ProcessAge18Hud() { }

	// RVA: 0x34C2134 Offset: 0x34C2134 VA: 0x34C2134
	private bool ShouldShowInGameAge18Logo() { }

	// RVA: 0x34C68D0 Offset: 0x34C68D0 VA: 0x34C68D0
	private bool TryGetInGameAge18LogoUrl(out string cdnUrl) { }

	// RVA: 0x34BB954 Offset: 0x34BB954 VA: 0x34BB954
	private void InitSmartAdjustHelper() { }

	// RVA: 0x34C6A54 Offset: 0x34C6A54 VA: 0x34C6A54
	private CustomHudItem FindHudItemByName(string hudName) { }

	// RVA: 0x34C6B80 Offset: 0x34C6B80 VA: 0x34C6B80
	private Vector2 GetSavedHudLocalPosition(string hudName) { }

	// RVA: 0x34C6D10 Offset: 0x34C6D10 VA: 0x34C6D10
	private void OnSmartAdjustPositionApplied(string hudName, float localX, float localY) { }

	// RVA: 0x34C6DCC Offset: 0x34C6DCC VA: 0x34C6DCC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x34C6FA8 Offset: 0x34C6FA8 VA: 0x34C6FA8
	private void <OnResetButtonClick>b__117_0() { }

	[CompilerGenerated]
	// RVA: 0x34C70A8 Offset: 0x34C70A8 VA: 0x34C70A8
	private void <OnCancelButtonClick>b__120_0() { }

	[CompilerGenerated]
	// RVA: 0x34C70B0 Offset: 0x34C70B0 VA: 0x34C70B0
	private void <GenerateShareCodeBtnClick>b__158_0() { }

	// RVA: 0x34C7140 Offset: 0x34C7140 VA: 0x34C7140
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x34C71BC Offset: 0x34C71BC VA: 0x34C71BC
	public bool <>iFixBaseProxy_UseInGamePreInstancePoolReturn() { }

	// RVA: 0x34C71C4 Offset: 0x34C71C4 VA: 0x34C71C4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34C71CC Offset: 0x34C71CC VA: 0x34C71CC
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }

	// RVA: 0x34C71D4 Offset: 0x34C71D4 VA: 0x34C71D4
	public void <>iFixBaseProxy_OnNavigationBack() { }

	// RVA: 0x34C71DC Offset: 0x34C71DC VA: 0x34C71DC
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x34C71E4 Offset: 0x34C71E4 VA: 0x34C71E4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x34C71EC Offset: 0x34C71EC VA: 0x34C71EC
	public void <>iFixBaseProxy_OnRecycleUIGameObject() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum TweenHeightType // TypeDefIndex: 21302
{

	// Fields
	public int value__; // 0x0
	public const UIHudCustomController.TweenHeightType None = 0;
	public const UIHudCustomController.TweenHeightType ExpandAdjust = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum GrenadeSlot // TypeDefIndex: 21303
{

	// Fields
	public int value__; // 0x0
	public const UIHudCustomController.GrenadeSlot One = 0;
	public const UIHudCustomController.GrenadeSlot Two = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SizeButtonType // TypeDefIndex: 21304
{

	// Fields
	public int value__; // 0x0
	public const UIHudCustomController.SizeButtonType Up = 0;
	public const UIHudCustomController.SizeButtonType Right = 1;
	public const UIHudCustomController.SizeButtonType Down = 2;
	public const UIHudCustomController.SizeButtonType Left = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21305
{

	// Fields
	public static readonly UIHudCustomController.<>c <>9; // 0x0
	public static Predicate<CustomHudItem> <>9__119_0; // 0x8
	public static Predicate<CustomHudItem> <>9__119_1; // 0x10
	public static Predicate<CustomHudItem> <>9__119_2; // 0x18

	// Methods

	// RVA: 0x34C71F4 Offset: 0x34C71F4 VA: 0x34C71F4
	private static void .cctor() { }

	// RVA: 0x34C7258 Offset: 0x34C7258 VA: 0x34C7258
	public void .ctor() { }

	// RVA: 0x34C7260 Offset: 0x34C7260 VA: 0x34C7260
	internal bool <SaveTemproryConfigDatas>b__119_0(CustomHudItem a) { }

	// RVA: 0x34C72B8 Offset: 0x34C72B8 VA: 0x34C72B8
	internal bool <SaveTemproryConfigDatas>b__119_1(CustomHudItem a) { }

	// RVA: 0x34C7310 Offset: 0x34C7310 VA: 0x34C7310
	internal bool <SaveTemproryConfigDatas>b__119_2(CustomHudItem a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass121_0 // TypeDefIndex: 21306
{

	// Fields
	public UIHudCustomController <>4__this; // 0x10
	public int index; // 0x18

	// Methods

	// RVA: 0x34C7368 Offset: 0x34C7368 VA: 0x34C7368
	public void .ctor() { }

	// RVA: 0x34C7370 Offset: 0x34C7370 VA: 0x34C7370
	internal void <ChangePresetIndexPreCheck>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass171_0 // TypeDefIndex: 21307
{

	// Fields
	public string hudName; // 0x10

	// Methods

	// RVA: 0x34C7398 Offset: 0x34C7398 VA: 0x34C7398
	public void .ctor() { }

	// RVA: 0x34C73A0 Offset: 0x34C73A0 VA: 0x34C73A0
	internal bool <FindHudItemByName>b__0(CustomHudItem item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass99_0 // TypeDefIndex: 21308
{

	// Fields
	public string name; // 0x10

	// Methods

	// RVA: 0x34C73C4 Offset: 0x34C73C4 VA: 0x34C73C4
	public void .ctor() { }

	// RVA: 0x34C73CC Offset: 0x34C73CC VA: 0x34C73CC
	internal bool <CheckEnableHidden>b__0(string item) { }
}
