// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIGameModeCSRankItemController : UIGameModeBaseItemController // TypeDefIndex: 20959
{

	// Fields
	public static bool m_LockShow; // 0x0
	private UIModelMapOpeningInfo m_ModelInfo; // 0x190
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0x198
	private NDBAPALGBFN m_GameMode; // 0x1A0
	private JAOINJHFCPM m_MatchMode; // 0x1A4
	private bool m_isGuest; // 0x1A8
	private static string NewPlayerInCSRank; // 0x8
	private static string NewPlayerInRank; // 0x10
	private UIModelUser m_ModelUser; // 0x1B0
	private bool m_DataInit; // 0x1B8
	private UIGameModeCSRankInfoController m_InfoCtrl; // 0x1C0
	private GameObject m_HLEEffect; // 0x1C8
	private uint m_HLEEffectTicket; // 0x1D0

	// Methods

	// RVA: 0x3311F70 Offset: 0x3311F70 VA: 0x3311F70
	public static ResourceID GetResourceID() { }

	// RVA: 0x331201C Offset: 0x331201C VA: 0x331201C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3312E50 Offset: 0x3312E50 VA: 0x3312E50 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3312F00 Offset: 0x3312F00 VA: 0x3312F00 Slot: 63
	protected override ResourceID SelectEffectResID() { }

	// RVA: 0x3312FBC Offset: 0x3312FBC VA: 0x3312FBC Slot: 70
	protected override void SetMapModeUI(MapModeData mapModeData) { }

	// RVA: 0x3313468 Offset: 0x3313468 VA: 0x3313468 Slot: 65
	public override void SetPickHighLight(bool state) { }

	// RVA: 0x3313594 Offset: 0x3313594 VA: 0x3313594 Slot: 74
	public override int GetDropdownLikePanelBaseDepth() { }

	// RVA: 0x33136AC Offset: 0x33136AC VA: 0x33136AC Slot: 75
	protected override void OnPanelOverLiveEffectsDepthChange(int overLifeEffectPanelDepth) { }

	// RVA: 0x331303C Offset: 0x331303C VA: 0x331303C
	private void RefreshCSSpecialMatchCDN(MapModeData mapModeData) { }

	// RVA: 0x3313864 Offset: 0x3313864 VA: 0x3313864
	public int GetPanelOverLiveEffects() { }

	// RVA: 0x3313984 Offset: 0x3313984 VA: 0x3313984 Slot: 62
	protected override ResourceID ClickEffectResID() { }

	// RVA: 0x3312408 Offset: 0x3312408 VA: 0x3312408
	public void CheckLevelLock() { }

	// RVA: 0x3313D7C Offset: 0x3313D7C VA: 0x3313D7C
	public bool IsCSRankLockShow() { }

	// RVA: 0x3313EC8 Offset: 0x3313EC8 VA: 0x3313EC8
	public bool IsBeBanMatch() { }

	// RVA: 0x3313F28 Offset: 0x3313F28 VA: 0x3313F28
	private void OnAsycLoadHLEEffectSuccess(uint ticket, bool success, Object obj) { }

	// RVA: 0x3314060 Offset: 0x3314060 VA: 0x3314060 Slot: 76
	public override void OnModeBtnClick() { }

	// RVA: 0x3313A40 Offset: 0x3313A40 VA: 0x3313A40
	private int GetNewPlayerEffectShow() { }

	// RVA: 0x3313C50 Offset: 0x3313C50 VA: 0x3313C50
	private void SetNewPlayerInRankShow(int state) { }

	// RVA: 0x33142DC Offset: 0x33142DC VA: 0x33142DC Slot: 67
	protected override void SetItemUIData(List<MapModeData> dataList) { }

	// RVA: 0x33144A4 Offset: 0x33144A4 VA: 0x33144A4 Slot: 73
	protected override bool IsTopRightTakenByInfoCtrl() { }

	// RVA: 0x331457C Offset: 0x331457C VA: 0x331457C Slot: 77
	protected override void OnGameModeVisiableChange(bool data) { }

	// RVA: 0x3314610 Offset: 0x3314610 VA: 0x3314610 Slot: 81
	protected override bool CheckDuoVersionState() { }

	// RVA: 0x3314830 Offset: 0x3314830 VA: 0x3314830 Slot: 82
	protected override bool CheckBanMatchState(ref long punishUntil) { }

	// RVA: 0x3314964 Offset: 0x3314964 VA: 0x3314964 Slot: 78
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3313380 Offset: 0x3313380 VA: 0x3313380
	public void RefreshWithDisplayStateOnVisible() { }

	// RVA: 0x3312A30 Offset: 0x3312A30 VA: 0x3312A30
	public void RefreshSeasonSwitchNode() { }

	// RVA: 0x3314F2C Offset: 0x3314F2C VA: 0x3314F2C
	public bool CheckIsSeasonSwitchState() { }

	// RVA: 0x33152F4 Offset: 0x33152F4 VA: 0x33152F4 Slot: 83
	protected override bool IsBeforeCurrentRankSeasonInfoStartTime() { }

	// RVA: 0x3315200 Offset: 0x3315200 VA: 0x3315200
	private void RefreshSeasonSwitchView(bool isShow) { }

	// RVA: 0x33153E8 Offset: 0x33153E8 VA: 0x33153E8
	public void .ctor() { }

	// RVA: 0x3315468 Offset: 0x3315468 VA: 0x3315468
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x3315500 Offset: 0x3315500 VA: 0x3315500
	private void <RefreshCSSpecialMatchCDN>b__21_0() { }

	[CompilerGenerated]
	// RVA: 0x331556C Offset: 0x331556C VA: 0x331556C
	private void <RefreshCSSpecialMatchCDN>b__21_1() { }

	[CompilerGenerated]
	// RVA: 0x33155D8 Offset: 0x33155D8 VA: 0x33155D8
	private void <RefreshSeasonSwitchNode>b__38_0() { }

	// RVA: 0x3315628 Offset: 0x3315628 VA: 0x3315628
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x331562C Offset: 0x331562C VA: 0x331562C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3315630 Offset: 0x3315630 VA: 0x3315630
	public ResourceID <>iFixBaseProxy_SelectEffectResID() { }

	// RVA: 0x3315634 Offset: 0x3315634 VA: 0x3315634
	public void <>iFixBaseProxy_SetMapModeUI(MapModeData P0) { }

	// RVA: 0x3315638 Offset: 0x3315638 VA: 0x3315638
	public void <>iFixBaseProxy_SetPickHighLight(bool P0) { }

	// RVA: 0x331563C Offset: 0x331563C VA: 0x331563C
	public int <>iFixBaseProxy_GetDropdownLikePanelBaseDepth() { }

	// RVA: 0x33156B0 Offset: 0x33156B0 VA: 0x33156B0
	public void <>iFixBaseProxy_OnPanelOverLiveEffectsDepthChange(int P0) { }

	// RVA: 0x3315714 Offset: 0x3315714 VA: 0x3315714
	public ResourceID <>iFixBaseProxy_ClickEffectResID() { }

	// RVA: 0x3315718 Offset: 0x3315718 VA: 0x3315718
	public void <>iFixBaseProxy_OnModeBtnClick() { }

	// RVA: 0x331571C Offset: 0x331571C VA: 0x331571C
	public void <>iFixBaseProxy_SetItemUIData(List<MapModeData> P0) { }

	// RVA: 0x3315780 Offset: 0x3315780 VA: 0x3315780
	public bool <>iFixBaseProxy_IsTopRightTakenByInfoCtrl() { }

	// RVA: 0x33157DC Offset: 0x33157DC VA: 0x33157DC
	public void <>iFixBaseProxy_OnGameModeVisiableChange(bool P0) { }

	// RVA: 0x33157E0 Offset: 0x33157E0 VA: 0x33157E0
	public bool <>iFixBaseProxy_CheckDuoVersionState() { }

	// RVA: 0x331583C Offset: 0x331583C VA: 0x331583C
	public bool <>iFixBaseProxy_CheckBanMatchState(ref long P0) { }

	// RVA: 0x33158A0 Offset: 0x33158A0 VA: 0x33158A0
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }

	// RVA: 0x33158A4 Offset: 0x33158A4 VA: 0x33158A4
	public bool <>iFixBaseProxy_IsBeforeCurrentRankSeasonInfoStartTime() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20958
{

	// Fields
	public static readonly UIGameModeCSRankItemController.<>c <>9; // 0x0
	public static EventDelegate.Callback <>9__14_0; // 0x8

	// Methods

	// RVA: 0x3315900 Offset: 0x3315900 VA: 0x3315900
	private static void .cctor() { }

	// RVA: 0x3315964 Offset: 0x3315964 VA: 0x3315964
	public void .ctor() { }

	// RVA: 0x331596C Offset: 0x331596C VA: 0x331596C
	internal void <OnUIInit>b__14_0() { }
}
