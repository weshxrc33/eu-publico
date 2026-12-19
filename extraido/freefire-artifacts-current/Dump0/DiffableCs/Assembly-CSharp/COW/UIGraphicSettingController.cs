// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGraphicSettingController : UISettingContentBase // TypeDefIndex: 19080
{

	// Fields
	private UIGraphicSettingView m_View; // 0xC0
	private GraphicSettingInfo m_SettingInfo; // 0xC8
	private const string TXT_NOTCH_TIP = "TXT_NOTCH_TIP";
	private const string TXT_QUALITY_HIGH_PERFORMANCE_TIP = "T_40_XH_CHANGE_HIGHPER";
	private const string TXT_SOCIAL_LOBBY_QUALITY_NEXT_MATCH_TIP = "T_54_WYH_NINTH_CHANGEGHPER_TIP";
	private const float FPS_SETTING_LENGTH = 134;
	private Coroutine m_ScrollArrowCoro; // 0xD0
	private float m_OriginalScrollWidth; // 0xD8
	private UICommonSettingItemController m_HDAnimationSetting; // 0xE0
	private UICommonSettingItemController m_HDLobbySetting; // 0xE8
	private UICommonSettingItemController m_HDLobbySelfDisplaySetting; // 0xF0
	private UICommonSettingItemController m_HDLobbyCaptainDisplaySetting; // 0xF8
	private UICommonSettingItemController m_HDEffectSetting; // 0x100
	private UICommonSettingItemController m_HDTextureSetting; // 0x108
	private GIEBCJDKJJF m_InitialQuality; // 0x110
	private bool canSetExtraQuality; // 0x114

	// Methods

	// RVA: 0x2A12958 Offset: 0x2A12958 VA: 0x2A12958
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A12A04 Offset: 0x2A12A04 VA: 0x2A12A04 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x2A12B2C Offset: 0x2A12B2C VA: 0x2A12B2C Slot: 54
	protected override bool UseInGamePreInstancePoolReturn() { }

	// RVA: 0x2A12B8C Offset: 0x2A12B8C VA: 0x2A12B8C Slot: 57
	protected override void InitSettingInfo() { }

	// RVA: 0x2A12D7C Offset: 0x2A12D7C VA: 0x2A12D7C
	private void ResetPooledNodeVisibility() { }

	// RVA: 0x2A12EA4 Offset: 0x2A12EA4 VA: 0x2A12EA4 Slot: 55
	protected override void OnRecycleUIGameObject() { }

	// RVA: 0x2A130CC Offset: 0x2A130CC VA: 0x2A130CC
	private static void ResetToggleGroup(UISettingToggleGroup group) { }

	// RVA: 0x2A131A0 Offset: 0x2A131A0 VA: 0x2A131A0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2A1403C Offset: 0x2A1403C VA: 0x2A1403C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A172A4 Offset: 0x2A172A4 VA: 0x2A172A4
	private void RefreshPooledAnchors() { }

	[IteratorStateMachine]
	// RVA: 0x2A17440 Offset: 0x2A17440 VA: 0x2A17440
	private IEnumerator RefreshScroll() { }

	// RVA: 0x2A17180 Offset: 0x2A17180 VA: 0x2A17180
	private void RefreshScrollArrow() { }

	// RVA: 0x2A16CEC Offset: 0x2A16CEC VA: 0x2A16CEC
	private void ResetScrollViewWidth() { }

	// RVA: 0x2A14EEC Offset: 0x2A14EEC VA: 0x2A14EEC
	private void InitMiniMap() { }

	// RVA: 0x2A1751C Offset: 0x2A1751C VA: 0x2A1751C
	private void OnMinimapModeChange() { }

	// RVA: 0x2A16A10 Offset: 0x2A16A10 VA: 0x2A16A10
	private void InitInGameFilterSetting() { }

	// RVA: 0x2A1777C Offset: 0x2A1777C VA: 0x2A1777C
	private void OnFilterClassicClick() { }

	// RVA: 0x2A17B70 Offset: 0x2A17B70 VA: 0x2A17B70
	private void OnFilterBrightClick() { }

	// RVA: 0x2A17BD4 Offset: 0x2A17BD4 VA: 0x2A17BD4
	private void OnFilterVividClick() { }

	// RVA: 0x2A17C38 Offset: 0x2A17C38 VA: 0x2A17C38
	private void OnFilterTbdClick() { }

	// RVA: 0x2A177E0 Offset: 0x2A177E0 VA: 0x2A177E0
	private void FilterBtnClick(EInGameFilterSetting filter) { }

	// RVA: 0x2A1554C Offset: 0x2A1554C VA: 0x2A1554C
	private void InitCollectionSetting() { }

	// RVA: 0x2A153C4 Offset: 0x2A153C4 VA: 0x2A153C4
	private void InitShadowSetting() { }

	// RVA: 0x2A147D4 Offset: 0x2A147D4 VA: 0x2A147D4
	private void InitHightFPSSetting() { }

	// RVA: 0x2A17F9C Offset: 0x2A17F9C VA: 0x2A17F9C
	private void OnFPS120TipClick() { }

	// RVA: 0x2A180D4 Offset: 0x2A180D4 VA: 0x2A180D4
	private void OnFPS144TipClick() { }

	// RVA: 0x2A1820C Offset: 0x2A1820C VA: 0x2A1820C Slot: 58
	public override void RefreshContent() { }

	// RVA: 0x2A18288 Offset: 0x2A18288 VA: 0x2A18288
	private void OnFrameRateChosen(int selectContent) { }

	// RVA: 0x2A17CA4 Offset: 0x2A17CA4 VA: 0x2A17CA4
	private void InitSmoothHighFrame() { }

	// RVA: 0x2A18950 Offset: 0x2A18950 VA: 0x2A18950
	private void OnSmoothHighFrameChosen(int selectContent) { }

	// RVA: 0x2A18760 Offset: 0x2A18760 VA: 0x2A18760
	private void RefreshSmoothHighFrameShow() { }

	// RVA: 0x2A190B4 Offset: 0x2A190B4 VA: 0x2A190B4
	private void ShowSmoothHighFrameDesc() { }

	// RVA: 0x2A159A8 Offset: 0x2A159A8 VA: 0x2A159A8
	private void InitEnemyFootStepHintSetting() { }

	// RVA: 0x2A15D20 Offset: 0x2A15D20 VA: 0x2A15D20
	private void InitEnergySavingSetting() { }

	// RVA: 0x2A191EC Offset: 0x2A191EC VA: 0x2A191EC
	private void OnEnergySavingTipClick() { }

	// RVA: 0x2A15F90 Offset: 0x2A15F90 VA: 0x2A15F90
	private void InitHDSetting() { }

	// RVA: 0x2A14D88 Offset: 0x2A14D88 VA: 0x2A14D88
	private void CloseHDSetting() { }

	// RVA: 0x2A15A1C Offset: 0x2A15A1C VA: 0x2A15A1C
	private void InitLobbyGyroCamSetting() { }

	// RVA: 0x2A150B4 Offset: 0x2A150B4 VA: 0x2A150B4
	private void InitBtnClickDelegete() { }

	// RVA: 0x2A15704 Offset: 0x2A15704 VA: 0x2A15704
	private void InitResolutionSetting() { }

	// RVA: 0x2A157BC Offset: 0x2A157BC VA: 0x2A157BC
	private void InitQualitySetting(bool firstOpen = false) { }

	// RVA: 0x2A1A8C4 Offset: 0x2A1A8C4 VA: 0x2A1A8C4
	private void SetQuality(GIEBCJDKJJF q) { }

	// RVA: 0x2A16E68 Offset: 0x2A16E68 VA: 0x2A16E68
	public void ShowRecommendQuality(bool showByAutoTask = false) { }

	// RVA: 0x2A1ABCC Offset: 0x2A1ABCC VA: 0x2A1ABCC
	private void SetPopupMessage(GIEBCJDKJJF selectQuality) { }

	// RVA: 0x2A1ACF8 Offset: 0x2A1ACF8 VA: 0x2A1ACF8
	private bool NeedShowHighPerformanceTip(GIEBCJDKJJF preQuality, GIEBCJDKJJF selectQuality) { }

	// RVA: 0x2A1AEA8 Offset: 0x2A1AEA8 VA: 0x2A1AEA8
	private bool NeedShowSocialLobbyNextMatchTip(GIEBCJDKJJF preQuality, GIEBCJDKJJF selectQuality) { }

	// RVA: 0x2A1AFC0 Offset: 0x2A1AFC0 VA: 0x2A1AFC0
	private string GetQualityChangePopupMessage(bool showHighPerformanceTip, bool showSocialLobbyNextMatchTip) { }

	// RVA: 0x2A1B154 Offset: 0x2A1B154 VA: 0x2A1B154
	private void ShowQualityChangeConfirmMessage(string text, GIEBCJDKJJF selectQuality, bool needConfirmDelay, bool useSuggestionTitle) { }

	// RVA: 0x2A1B410 Offset: 0x2A1B410 VA: 0x2A1B410
	private bool IsEnhanceQuality(GIEBCJDKJJF pre, GIEBCJDKJJF now) { }

	// RVA: 0x2A1B5A0 Offset: 0x2A1B5A0 VA: 0x2A1B5A0
	private int EQualityConvertToInt(GIEBCJDKJJF quality) { }

	// RVA: 0x2A1B62C Offset: 0x2A1B62C VA: 0x2A1B62C
	private void OnQualityChange() { }

	// RVA: 0x2A1B730 Offset: 0x2A1B730 VA: 0x2A1B730
	private void ShowQualityDesc() { }

	// RVA: 0x2A18A08 Offset: 0x2A18A08 VA: 0x2A18A08
	private void AfterToggleSelected() { }

	// RVA: 0x2A1B868 Offset: 0x2A1B868 VA: 0x2A1B868
	private void DisableToggle(GameObject g, bool enable) { }

	// RVA: 0x2A1B99C Offset: 0x2A1B99C VA: 0x2A1B99C
	private void PlayResolutionTween() { }

	// RVA: 0x2A1BA2C Offset: 0x2A1BA2C VA: 0x2A1BA2C
	private void PlayShadowTween() { }

	// RVA: 0x2A1B8F0 Offset: 0x2A1B8F0 VA: 0x2A1B8F0
	private void PlayEnergySavingTween() { }

	// RVA: 0x2A1BAD8 Offset: 0x2A1BAD8 VA: 0x2A1BAD8
	private void PlayInGameFilterTween() { }

	// RVA: 0x2A1BB68 Offset: 0x2A1BB68 VA: 0x2A1BB68
	private void PlayCollectionEffectTween() { }

	// RVA: 0x2A19324 Offset: 0x2A19324 VA: 0x2A19324
	private CommonSettingItemDataToggleBtns CreateHDAnimationData() { }

	// RVA: 0x2A19E00 Offset: 0x2A19E00 VA: 0x2A19E00
	private CommonSettingItemDataToggleBtns CreateCanShowLobbyData() { }

	// RVA: 0x2A1968C Offset: 0x2A1968C VA: 0x2A1968C
	private CommonSettingItemDataToggleBtns CreateHDEffectData() { }

	// RVA: 0x2A1BC14 Offset: 0x2A1BC14 VA: 0x2A1BC14
	private void OnHDEffectTipClick() { }

	// RVA: 0x2A1BE40 Offset: 0x2A1BE40 VA: 0x2A1BE40
	private void OnSetLobbyShow(bool flag, int lobbyType) { }

	// RVA: 0x2A1BF10 Offset: 0x2A1BF10 VA: 0x2A1BF10
	private void OnShowStandLobbyClicked() { }

	// RVA: 0x2A1BF78 Offset: 0x2A1BF78 VA: 0x2A1BF78
	private void OnHideLobbyClicked() { }

	// RVA: 0x2A1BFE0 Offset: 0x2A1BFE0 VA: 0x2A1BFE0
	private int GetCanShowLobbyBtn() { }

	// RVA: 0x2A1A1A4 Offset: 0x2A1A1A4 VA: 0x2A1A1A4
	private CommonSettingItemDataToggleBtns CreateHDLobbySelfDisplaySettingData() { }

	// RVA: 0x2A1C084 Offset: 0x2A1C084 VA: 0x2A1C084
	private int GetHDLobbySelfDisplaySelectBtn() { }

	// RVA: 0x2A1C128 Offset: 0x2A1C128 VA: 0x2A1C128
	private void OnShowHDLobbySelfDisplayClicked() { }

	// RVA: 0x2A1C1D8 Offset: 0x2A1C1D8 VA: 0x2A1C1D8
	private void OnHideHDLobbySelfDisplayClicked() { }

	// RVA: 0x2A1A534 Offset: 0x2A1A534 VA: 0x2A1A534
	private CommonSettingItemDataToggleBtns CreateHDLobbyCaptainDisplaySettingData() { }

	// RVA: 0x2A1C288 Offset: 0x2A1C288 VA: 0x2A1C288
	private int GetHDLobbyCaptainDisplaySelectBtn() { }

	// RVA: 0x2A1C32C Offset: 0x2A1C32C VA: 0x2A1C32C
	private void OnShowHDLobbyCaptainDisplayClicked() { }

	// RVA: 0x2A1C3DC Offset: 0x2A1C3DC VA: 0x2A1C3DC
	private void OnHideHDLobbyCaptainDisplayClicked() { }

	// RVA: 0x2A1C48C Offset: 0x2A1C48C VA: 0x2A1C48C
	private int GetHDAnimationSelectBtn() { }

	// RVA: 0x2A1C544 Offset: 0x2A1C544 VA: 0x2A1C544
	private void OnCloseHDAnimation() { }

	// RVA: 0x2A1C5F4 Offset: 0x2A1C5F4 VA: 0x2A1C5F4
	private void OnOpenHDAnimation() { }

	// RVA: 0x2A1C6A4 Offset: 0x2A1C6A4 VA: 0x2A1C6A4
	private void OnOpenHDWeaponEffect() { }

	// RVA: 0x2A1C754 Offset: 0x2A1C754 VA: 0x2A1C754
	private void OnCloseHDWeaponEffect() { }

	// RVA: 0x2A1C804 Offset: 0x2A1C804 VA: 0x2A1C804
	private int GetWeaponEffectSelectBtn() { }

	// RVA: 0x2A19A70 Offset: 0x2A19A70 VA: 0x2A19A70
	private CommonSettingItemDataToggleBtns CreateHDTextureData() { }

	// RVA: 0x2A1C8A8 Offset: 0x2A1C8A8 VA: 0x2A1C8A8
	private void OnOpenHDTexture() { }

	// RVA: 0x2A1C958 Offset: 0x2A1C958 VA: 0x2A1C958
	private void OnCloseHDTexture() { }

	// RVA: 0x2A1CA08 Offset: 0x2A1CA08 VA: 0x2A1CA08
	private int GetHDTextureSelectBtn() { }

	// RVA: 0x2A1CAAC Offset: 0x2A1CAAC VA: 0x2A1CAAC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2A1CABC Offset: 0x2A1CABC VA: 0x2A1CABC
	private void <InitShadowSetting>b__30_0(int selectContent) { }

	[CompilerGenerated]
	// RVA: 0x2A1CC60 Offset: 0x2A1CC60 VA: 0x2A1CC60
	private void <InitEnergySavingSetting>b__41_0(int selectContent) { }

	// RVA: 0x2A1CDDC Offset: 0x2A1CDDC VA: 0x2A1CDDC
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x2A1CE58 Offset: 0x2A1CE58 VA: 0x2A1CE58
	public bool <>iFixBaseProxy_UseInGamePreInstancePoolReturn() { }

	// RVA: 0x2A1CE60 Offset: 0x2A1CE60 VA: 0x2A1CE60
	public void <>iFixBaseProxy_InitSettingInfo() { }

	// RVA: 0x2A1CE68 Offset: 0x2A1CE68 VA: 0x2A1CE68
	public void <>iFixBaseProxy_OnRecycleUIGameObject() { }

	// RVA: 0x2A1CE70 Offset: 0x2A1CE70 VA: 0x2A1CE70
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2A1CE78 Offset: 0x2A1CE78 VA: 0x2A1CE78
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A1CE80 Offset: 0x2A1CE80 VA: 0x2A1CE80
	public void <>iFixBaseProxy_RefreshContent() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19075
{

	// Fields
	public static readonly UIGraphicSettingController.<>c <>9; // 0x0
	public static OnToggleGroupValueChange <>9__29_0; // 0x8
	public static Func<bool> <>9__35_2; // 0x10
	public static OnToggleGroupValueChange <>9__51_0; // 0x18
	public static Func<bool> <>9__62_0; // 0x20

	// Methods

	// RVA: 0x2A1CE88 Offset: 0x2A1CE88 VA: 0x2A1CE88
	private static void .cctor() { }

	// RVA: 0x2A1CEEC Offset: 0x2A1CEEC VA: 0x2A1CEEC
	public void .ctor() { }

	// RVA: 0x2A1CEF4 Offset: 0x2A1CEF4 VA: 0x2A1CEF4
	internal void <InitCollectionSetting>b__29_0(int selectContent) { }

	// RVA: 0x2A1CF5C Offset: 0x2A1CF5C VA: 0x2A1CF5C
	internal bool <OnFrameRateChosen>b__35_2() { }

	// RVA: 0x2A1CF64 Offset: 0x2A1CF64 VA: 0x2A1CF64
	internal void <InitLobbyGyroCamSetting>b__51_0(int selectContent) { }

	// RVA: 0x2A1CFEC Offset: 0x2A1CFEC VA: 0x2A1CFEC
	internal bool <ShowQualityChangeConfirmMessage>b__62_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 19076
{

	// Fields
	public EInGameFilterSetting filter; // 0x10
	public UIGraphicSettingController <>4__this; // 0x18

	// Methods

	// RVA: 0x2A17C9C Offset: 0x2A17C9C VA: 0x2A17C9C
	public void .ctor() { }

	// RVA: 0x2A1CFF4 Offset: 0x2A1CFF4 VA: 0x2A1CFF4
	internal void <FilterBtnClick>b__0() { }

	// RVA: 0x2A1D108 Offset: 0x2A1D108 VA: 0x2A1D108
	internal void <FilterBtnClick>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass35_0 // TypeDefIndex: 19077
{

	// Fields
	public int selectContent; // 0x10
	public UIGraphicSettingController <>4__this; // 0x18

	// Methods

	// RVA: 0x2A18758 Offset: 0x2A18758 VA: 0x2A18758
	public void .ctor() { }

	// RVA: 0x2A1D234 Offset: 0x2A1D234 VA: 0x2A1D234
	internal void <OnFrameRateChosen>b__0() { }

	// RVA: 0x2A1D2D0 Offset: 0x2A1D2D0 VA: 0x2A1D2D0
	internal void <OnFrameRateChosen>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass62_0 // TypeDefIndex: 19078
{

	// Fields
	public UIGraphicSettingController <>4__this; // 0x10
	public GIEBCJDKJJF selectQuality; // 0x18

	// Methods

	// RVA: 0x2A1B598 Offset: 0x2A1B598 VA: 0x2A1B598
	public void .ctor() { }

	// RVA: 0x2A1D378 Offset: 0x2A1D378 VA: 0x2A1D378
	internal void <ShowQualityChangeConfirmMessage>b__1() { }

	// RVA: 0x2A1D3B0 Offset: 0x2A1D3B0 VA: 0x2A1D3B0
	internal void <ShowQualityChangeConfirmMessage>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshScroll>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19079
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGraphicSettingController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2A174F0 Offset: 0x2A174F0 VA: 0x2A174F0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2A1D3CC Offset: 0x2A1D3CC VA: 0x2A1D3CC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2A1D3D0 Offset: 0x2A1D3D0 VA: 0x2A1D3D0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2A1D480 Offset: 0x2A1D480 VA: 0x2A1D480 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2A1D488 Offset: 0x2A1D488 VA: 0x2A1D488 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2A1D4C8 Offset: 0x2A1D4C8 VA: 0x2A1D4C8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
