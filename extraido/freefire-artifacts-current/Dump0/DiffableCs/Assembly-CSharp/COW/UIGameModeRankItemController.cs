// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIGameModeRankItemController : UIGameModeBaseItemController // TypeDefIndex: 20957
{

	// Fields
	private UIModelMapOpeningInfo m_ModelInfo; // 0x190
	private UIModelLadderMatch m_ModelLadderMatch; // 0x198
	private NDBAPALGBFN m_GameMode; // 0x1A0
	private JAOINJHFCPM m_MatchMode; // 0x1A4
	private static bool m_LockShow; // 0x0
	private bool m_isGuest; // 0x1A8
	private static string NewPlayerInRank; // 0x8
	private static string NewPlayerInCSRank; // 0x10
	private UIModelUser m_ModelUser; // 0x1B0
	private bool m_DataInit; // 0x1B8
	private UICommonGuideController m_RankGuideCtrl; // 0x1C0
	private UIGameModeRankInfoController m_InfoCtrl; // 0x1C8
	private UIGameModeGameplayAffixDetailsDropdownController m_GameplayAffixDetailsDropdownCtrl; // 0x1D0
	private UIGameModeGameplayAffixPreviewController m_GameplayAffixPreviewCtrl; // 0x1D8
	private UIGameModeNewPlayerUnlockFeatureController m_NewPlayerUnlockFeatureCtrl; // 0x1E0
	private GameObject m_HLEEffect; // 0x1E8
	private uint m_HLEEffectTicket; // 0x1F0
	private static uint BASIC_BR_MODE_GUN_EFFECTS; // 0x18

	// Methods

	// RVA: 0x3309388 Offset: 0x3309388 VA: 0x3309388
	public static ResourceID GetResourceID() { }

	// RVA: 0x3309434 Offset: 0x3309434 VA: 0x3309434 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x330B2E0 Offset: 0x330B2E0 VA: 0x330B2E0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x330B4B8 Offset: 0x330B4B8 VA: 0x330B4B8 Slot: 63
	protected override ResourceID SelectEffectResID() { }

	// RVA: 0x330B574 Offset: 0x330B574 VA: 0x330B574 Slot: 62
	protected override ResourceID ClickEffectResID() { }

	// RVA: 0x330B630 Offset: 0x330B630 VA: 0x330B630 Slot: 70
	protected override void SetMapModeUI(MapModeData mapModeData) { }

	// RVA: 0x330C4C8 Offset: 0x330C4C8 VA: 0x330C4C8 Slot: 68
	protected override bool GamemodeInActivityStyle() { }

	// RVA: 0x330C58C Offset: 0x330C58C VA: 0x330C58C Slot: 71
	protected override bool TryGetNetworkTextureSuperiorToMapMode(out string url) { }

	// RVA: 0x330C6C0 Offset: 0x330C6C0 VA: 0x330C6C0 Slot: 65
	public override void SetPickHighLight(bool state) { }

	// RVA: 0x330A878 Offset: 0x330A878 VA: 0x330A878
	public void AddBindAccoutCheck() { }

	// RVA: 0x330A190 Offset: 0x330A190 VA: 0x330A190
	public void CheckLevelLock() { }

	// RVA: 0x330CD7C Offset: 0x330CD7C VA: 0x330CD7C
	private void OnAsycLoadHLEEffectSuccess(uint ticket, bool success, Object obj) { }

	// RVA: 0x330CEB4 Offset: 0x330CEB4 VA: 0x330CEB4
	private void OnShowBindAccount() { }

	// RVA: 0x330D284 Offset: 0x330D284 VA: 0x330D284 Slot: 76
	public override void OnModeBtnClick() { }

	// RVA: 0x330CA40 Offset: 0x330CA40 VA: 0x330CA40
	private int GetNewPlayerEffectShow() { }

	// RVA: 0x330CC50 Offset: 0x330CC50 VA: 0x330CC50
	private void SetNewPlayerInRankShow(int state) { }

	// RVA: 0x330E668 Offset: 0x330E668 VA: 0x330E668
	private void ShowRankGuide() { }

	// RVA: 0x330D19C Offset: 0x330D19C VA: 0x330D19C
	public void CloseRankGuide() { }

	// RVA: 0x330EA30 Offset: 0x330EA30 VA: 0x330EA30 Slot: 77
	protected override void OnGameModeVisiableChange(bool data) { }

	// RVA: 0x330ECC4 Offset: 0x330ECC4 VA: 0x330ECC4 Slot: 67
	protected override void SetItemUIData(List<MapModeData> dataList) { }

	// RVA: 0x330EEF0 Offset: 0x330EEF0 VA: 0x330EEF0 Slot: 73
	protected override bool IsTopRightTakenByInfoCtrl() { }

	// RVA: 0x330EFC8 Offset: 0x330EFC8 VA: 0x330EFC8 Slot: 74
	public override int GetDropdownLikePanelBaseDepth() { }

	// RVA: 0x330F0E0 Offset: 0x330F0E0 VA: 0x330F0E0 Slot: 75
	protected override void OnPanelOverLiveEffectsDepthChange(int overLifeEffectPanelDepth) { }

	// RVA: 0x330F428 Offset: 0x330F428 VA: 0x330F428 Slot: 81
	protected override bool CheckDuoVersionState() { }

	// RVA: 0x330F648 Offset: 0x330F648 VA: 0x330F648 Slot: 82
	protected override bool CheckBanMatchState(ref long punishUntil) { }

	// RVA: 0x330F77C Offset: 0x330F77C VA: 0x330F77C
	public void ShowNewSeasonTips() { }

	// RVA: 0x330F89C Offset: 0x330F89C VA: 0x330F89C
	public void ShowSeasonEndTips() { }

	// RVA: 0x330AEA4 Offset: 0x330AEA4 VA: 0x330AEA4
	public void RefreshSeasonSwitchNode() { }

	// RVA: 0x330F9BC Offset: 0x330F9BC VA: 0x330F9BC
	public bool CheckIsSeasonSwitchState() { }

	// RVA: 0x330FD84 Offset: 0x330FD84 VA: 0x330FD84 Slot: 83
	protected override bool IsBeforeCurrentRankSeasonInfoStartTime() { }

	// RVA: 0x330FE78 Offset: 0x330FE78 VA: 0x330FE78 Slot: 84
	protected override bool IsCoveredRankGuideAvailable() { }

	// RVA: 0x330FC90 Offset: 0x330FC90 VA: 0x330FC90
	private void RefreshSeasonSwitchView(bool isShow) { }

	// RVA: 0x330FEE0 Offset: 0x330FEE0 VA: 0x330FEE0
	private void HidePreviousDisplayStateContent() { }

	// RVA: 0x330C1A0 Offset: 0x330C1A0 VA: 0x330C1A0
	public EGameModeRankItemDisplayState RefreshWithDisplayStateOnVisible(bool hidePrevious) { }

	// RVA: 0x3310DAC Offset: 0x3310DAC VA: 0x3310DAC
	public void OnGameplayAffixEventFirstTimeSequenceEnding() { }

	// RVA: 0x3310EC4 Offset: 0x3310EC4 VA: 0x3310EC4
	private UIGameModeGameplayAffixPreviewItemViewData[] BuildGameplayAffixPreviewViewDataItems() { }

	// RVA: 0x33107A4 Offset: 0x33107A4 VA: 0x33107A4
	private void PlayGameplayAffixEventFirstTimeSequence() { }

	// RVA: 0x331051C Offset: 0x331051C VA: 0x331051C
	private void TryDisplayNewPlayerUnlockFeature() { }

	// RVA: 0x3310B30 Offset: 0x3310B30 VA: 0x3310B30
	private void TryDisplayGameplayAffixDetailsDropdown() { }

	// RVA: 0x330EBEC Offset: 0x330EBEC VA: 0x330EBEC
	private void TryStopGameplayAffixDetailsDropdownProtectLabelCarousel() { }

	// RVA: 0x3311238 Offset: 0x3311238 VA: 0x3311238
	public void .ctor() { }

	// RVA: 0x3311448 Offset: 0x3311448 VA: 0x3311448
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x33114F4 Offset: 0x33114F4 VA: 0x33114F4
	private void <RefreshSeasonSwitchNode>b__45_0() { }

	// RVA: 0x3311554 Offset: 0x3311554 VA: 0x3311554
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3311558 Offset: 0x3311558 VA: 0x3311558
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x331155C Offset: 0x331155C VA: 0x331155C
	public ResourceID <>iFixBaseProxy_SelectEffectResID() { }

	// RVA: 0x3311614 Offset: 0x3311614 VA: 0x3311614
	public ResourceID <>iFixBaseProxy_ClickEffectResID() { }

	// RVA: 0x33116CC Offset: 0x33116CC VA: 0x33116CC
	public void <>iFixBaseProxy_SetMapModeUI(MapModeData P0) { }

	// RVA: 0x33116D0 Offset: 0x33116D0 VA: 0x33116D0
	public bool <>iFixBaseProxy_GamemodeInActivityStyle() { }

	// RVA: 0x3311788 Offset: 0x3311788 VA: 0x3311788
	public bool <>iFixBaseProxy_TryGetNetworkTextureSuperiorToMapMode(out string P0) { }

	// RVA: 0x33118F0 Offset: 0x33118F0 VA: 0x33118F0
	public void <>iFixBaseProxy_SetPickHighLight(bool P0) { }

	// RVA: 0x33118F4 Offset: 0x33118F4 VA: 0x33118F4
	public void <>iFixBaseProxy_OnModeBtnClick() { }

	// RVA: 0x33118F8 Offset: 0x33118F8 VA: 0x33118F8
	public void <>iFixBaseProxy_OnGameModeVisiableChange(bool P0) { }

	// RVA: 0x33118FC Offset: 0x33118FC VA: 0x33118FC
	public void <>iFixBaseProxy_SetItemUIData(List<MapModeData> P0) { }

	// RVA: 0x3311960 Offset: 0x3311960 VA: 0x3311960
	public bool <>iFixBaseProxy_IsTopRightTakenByInfoCtrl() { }

	// RVA: 0x3311A18 Offset: 0x3311A18 VA: 0x3311A18
	public int <>iFixBaseProxy_GetDropdownLikePanelBaseDepth() { }

	// RVA: 0x3311B00 Offset: 0x3311B00 VA: 0x3311B00
	public void <>iFixBaseProxy_OnPanelOverLiveEffectsDepthChange(int P0) { }

	// RVA: 0x3311B64 Offset: 0x3311B64 VA: 0x3311B64
	public bool <>iFixBaseProxy_CheckDuoVersionState() { }

	// RVA: 0x3311C1C Offset: 0x3311C1C VA: 0x3311C1C
	public bool <>iFixBaseProxy_CheckBanMatchState(ref long P0) { }

	// RVA: 0x3311CE4 Offset: 0x3311CE4 VA: 0x3311CE4
	public bool <>iFixBaseProxy_IsBeforeCurrentRankSeasonInfoStartTime() { }

	// RVA: 0x3311D9C Offset: 0x3311D9C VA: 0x3311D9C
	public bool <>iFixBaseProxy_IsCoveredRankGuideAvailable() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20956
{

	// Fields
	public static readonly UIGameModeRankItemController.<>c <>9; // 0x0
	public static EventDelegate.Callback <>9__19_0; // 0x8

	// Methods

	// RVA: 0x3311E54 Offset: 0x3311E54 VA: 0x3311E54
	private static void .cctor() { }

	// RVA: 0x3311EB8 Offset: 0x3311EB8 VA: 0x3311EB8
	public void .ctor() { }

	// RVA: 0x3311EC0 Offset: 0x3311EC0 VA: 0x3311EC0
	internal void <OnUIInit>b__19_0() { }
}
