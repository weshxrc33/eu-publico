// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudTokenController : UIBaseController // TypeDefIndex: 19298
{

	// Fields
	private const int REVIVE_CARD_ID = 5001;
	private const int ADVANCE_REVIVE_CARD_ID = 5003;
	private UIHudTokenView m_View; // 0xB0
	private IEnumerator m_PlayEffectCor; // 0xB8
	private bool m_IsPlayEff; // 0xC0
	private int m_TokenNum; // 0xC4
	private int m_SoloReviveNeedTokenNum; // 0xC8
	private UIModelCustomRoom m_ModelCustomRoom; // 0xD0
	private bool m_buyReviveStart; // 0xD8
	private int m_AutoSelfReviveUsedTimes; // 0xDC
	private int m_AutoSelfReviveRemainingTimes; // 0xE0
	private float m_LandedTime; // 0xE4
	private bool m_FirstLanded; // 0xE8
	private uint m_BubbleDelayCallID; // 0xEC
	private uint m_DelayHideCommonCoinsGot; // 0xF0
	private UIHudSupplementShopCoinGotController m_SupplementShopCoinGotCtrl; // 0xF8
	private bool m_SensorBeaconHostShowed; // 0x100
	private UIHudTokenController.ReviveIconState m_ReviveState; // 0x104
	private float m_ReviveBuffEndTime; // 0x108
	private float m_ReviveBuffDuration; // 0x10C
	private bool m_CanReviveInGhostCircle; // 0x110
	private bool m_IsReviveStateInited; // 0x111
	private bool m_IsSoloReviveMatchEnabled; // 0x112
	private bool m_IsSoloReviveMatchActualEnabled; // 0x113
	private bool m_PreSoloReviveMatchEnabled; // 0x114
	private bool m_IsCustomRoomAutoReviveEnabled; // 0x115
	private bool m_IsSoloRevivePointEnabled; // 0x116
	private bool m_IsSoloRevivePointActualEnabled; // 0x117
	private bool m_PreSoloRevivePointEnabled; // 0x118
	private uint m_ReviveCountWithoutTeamProtection; // 0x11C
	private bool m_HasTeamLandingFightProtection; // 0x120
	private bool m_IsReviveCardUpdate; // 0x121
	private UIHudTokenController.EReviveCardState m_ReviveCardState; // 0x124
	private UIHudTokenRevivalCardTipController m_ReviveCardTipController; // 0x128
	private UIHudTokenCustomReviveController m_CustomReviveCtrl; // 0x130
	private UIHudOldFFRestrictionInfoController m_OldFFRestrictionInfoController; // 0x138
	private UIHudTokenController.EReviveType m_LastReviveType; // 0x140
	private UIClickMask m_RevivalTipsMask; // 0x148
	private BitArrayBoolean m_RevivalEffectVisibility; // 0x150
	private const uint REVIVALEFFECT_AUTOREVIVE = 1;
	private const uint REVIVALEFFECT_SOLOREVIVE = 2;
	private BitArrayBoolean m_ReviveBtnVisibilityStatus; // 0x158
	private const uint REVIVEBTN_VISIBILITY_CUSTOMROOMAUTOREVIVE = 1;
	private const uint REVIVEBTN_VISIBILITY_SOLOREVIVE = 2;
	private const uint REVIVEBTN_VISIBILITY_SOLOREVIVEPOINT = 4;
	private const uint REVIVEBTN_VISIBILITY_BUFFREVIVE = 8;
	private const uint REVIVEBTN_VISIBILITY_GHOST = 16;
	private MutableString m_LeftSecStr; // 0x160
	private int m_lastLeftSec; // 0x168
	private bool m_ShowedWaring; // 0x16C
	private bool m_ShowDiwaliReviveTips; // 0x16D
	private UIHudTokenInReviveZoneController m_InReviveZoneController; // 0x170
	private bool m_ReviveZoneWasOpen; // 0x178
	private bool m_HexReviveCloseTipShown; // 0x179
	private bool m_isShowZoneReviveIcon; // 0x17A
	private ulong m_ZoneIndex; // 0x180
	[Obsolete("This variable is obsolete. Use Gamefacde.CurReviveZoneRemainCount instead.")]
	private int m_RemainCnt; // 0x188
	private uint m_FullScreenVfxId; // 0x18C
	private uint m_DelayHideFullScreenVfx; // 0x190
	private bool m_FirstEnter; // 0x194
	private bool m_ZoneChangeToEenter; // 0x195
	private Player.FMMPPDGAMIJ m_lastObsetverState; // 0x198

	// Methods

	// RVA: 0x2B2E634 Offset: 0x2B2E634 VA: 0x2B2E634
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B2E6E0 Offset: 0x2B2E6E0 VA: 0x2B2E6E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B31848 Offset: 0x2B31848 VA: 0x2B31848 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2B31304 Offset: 0x2B31304 VA: 0x2B31304
	private void RefreshOldFFRestrictionInfo() { }

	// RVA: 0x2B31BB0 Offset: 0x2B31BB0 VA: 0x2B31BB0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2B31E50 Offset: 0x2B31E50 VA: 0x2B31E50
	private void OnEnable() { }

	// RVA: 0x2B32204 Offset: 0x2B32204 VA: 0x2B32204
	private bool IsAutoSelfReviveEnabled() { }

	// RVA: 0x2B32288 Offset: 0x2B32288 VA: 0x2B32288
	private int GetAutoSelfReviveMaxTime() { }

	// RVA: 0x2B32444 Offset: 0x2B32444 VA: 0x2B32444
	private int GetRemainingAutoSelfReviveTimes() { }

	// RVA: 0x2B324A4 Offset: 0x2B324A4 VA: 0x2B324A4
	private string GetAutoSelfReviveTips() { }

	// RVA: 0x2B327FC Offset: 0x2B327FC VA: 0x2B327FC
	private void RefreshAutoSelfReviveTips() { }

	// RVA: 0x2B2F768 Offset: 0x2B2F768 VA: 0x2B2F768
	private void RefreshReviveCount() { }

	// RVA: 0x2B2F8C0 Offset: 0x2B2F8C0 VA: 0x2B2F8C0
	private void InitReviveSettings() { }

	// RVA: 0x2B2FFA0 Offset: 0x2B2FFA0 VA: 0x2B2FFA0
	private void InitRevivalState() { }

	// RVA: 0x2B30470 Offset: 0x2B30470 VA: 0x2B30470
	private void RefreshReviveCardState() { }

	// RVA: 0x2B33B0C Offset: 0x2B33B0C VA: 0x2B33B0C
	private void SetReviveCardVisible(bool isShow) { }

	// RVA: 0x2B2FD38 Offset: 0x2B2FD38 VA: 0x2B2FD38
	private void InitLables() { }

	// RVA: 0x2B33E18 Offset: 0x2B33E18 VA: 0x2B33E18
	private void OnTokenChanged(int data) { }

	[IteratorStateMachine]
	// RVA: 0x2B343F4 Offset: 0x2B343F4 VA: 0x2B343F4
	private IEnumerator CoPlayPlayEffect() { }

	// RVA: 0x2B34690 Offset: 0x2B34690 VA: 0x2B34690 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2B3480C Offset: 0x2B3480C VA: 0x2B3480C
	private void OnRevivalBtnClick(GameObject go) { }

	// RVA: 0x2B33854 Offset: 0x2B33854 VA: 0x2B33854
	private void RefreshReviveTipsPanel(bool isShow) { }

	// RVA: 0x2B31DCC Offset: 0x2B31DCC VA: 0x2B31DCC
	private void DestroyRevivalTipsMask() { }

	// RVA: 0x2B34890 Offset: 0x2B34890 VA: 0x2B34890
	private void OnReviveCardBtnClick(GameObject go) { }

	// RVA: 0x2B33C54 Offset: 0x2B33C54 VA: 0x2B33C54
	private void RefreshReviveCardRedBg(bool isShow) { }

	// RVA: 0x2B34B40 Offset: 0x2B34B40 VA: 0x2B34B40
	private void OnReviveCardRedBgTweenInFinish() { }

	// RVA: 0x2B34C04 Offset: 0x2B34C04 VA: 0x2B34C04
	private void OnReviveCardRedBgTweenOutFinish() { }

	// RVA: 0x2B34CC8 Offset: 0x2B34CC8 VA: 0x2B34CC8
	private void SetRevivalEffectVisibility(uint flag, bool value) { }

	// RVA: 0x2B34D84 Offset: 0x2B34D84 VA: 0x2B34D84
	private void SetRevivalRedEffectVisibility(bool visible) { }

	// RVA: 0x2B34F38 Offset: 0x2B34F38 VA: 0x2B34F38
	private int GetTotalRemainingRevives() { }

	// RVA: 0x2B33A24 Offset: 0x2B33A24 VA: 0x2B33A24
	private void RefreshAutoRevivalState(byte autoRevivalState) { }

	// RVA: 0x2B3518C Offset: 0x2B3518C VA: 0x2B3518C
	private void OnTokenAutoRevival(byte value) { }

	// RVA: 0x2B351F8 Offset: 0x2B351F8 VA: 0x2B351F8
	private void OnPlayerAliveStateChange(uint data) { }

	// RVA: 0x2B344A8 Offset: 0x2B344A8 VA: 0x2B344A8
	private void UpdateBuySelfReviveCost() { }

	[IteratorStateMachine]
	// RVA: 0x2B3212C Offset: 0x2B3212C VA: 0x2B3212C
	private IEnumerator UpdateBuySelfReviveState(NPMINAPLOCJ game) { }

	// RVA: 0x2B35338 Offset: 0x2B35338 VA: 0x2B35338
	private void OnPlayerPhyxStateChanged(GEvent data) { }

	// RVA: 0x2B354D4 Offset: 0x2B354D4 VA: 0x2B354D4
	public Transform GetTokenNumTransform() { }

	// RVA: 0x2B35544 Offset: 0x2B35544 VA: 0x2B35544
	private void OnObserveSwitch(ObserverSwitchContext ctx) { }

	// RVA: 0x2B341FC Offset: 0x2B341FC VA: 0x2B341FC
	private void RefreshObserverTokenNum(Player target) { }

	// RVA: 0x2B35724 Offset: 0x2B35724 VA: 0x2B35724
	private void CloseReviveUI() { }

	// RVA: 0x2B35918 Offset: 0x2B35918 VA: 0x2B35918
	private void OnPinMark() { }

	// RVA: 0x2B359BC Offset: 0x2B359BC VA: 0x2B359BC
	private void Update() { }

	// RVA: 0x2B36F44 Offset: 0x2B36F44 VA: 0x2B36F44
	private void OnPlayerReviveZoneChange(ulong data) { }

	// RVA: 0x2B37314 Offset: 0x2B37314 VA: 0x2B37314
	private void OnReviveZoneRemainCount() { }

	// RVA: 0x2B37374 Offset: 0x2B37374 VA: 0x2B37374
	private void OnReviveZoneCloseTime() { }

	// RVA: 0x2B36FE4 Offset: 0x2B36FE4 VA: 0x2B36FE4
	private void RefreshReviveZoneUI() { }

	// RVA: 0x2B373D4 Offset: 0x2B373D4 VA: 0x2B373D4
	private void TryShowHexReviveZoneCloseTip() { }

	// RVA: 0x2B37A18 Offset: 0x2B37A18 VA: 0x2B37A18
	private void UpdateRemainCountTips() { }

	// RVA: 0x2B30CC8 Offset: 0x2B30CC8 VA: 0x2B30CC8
	private void SetReviveSpriteIcon() { }

	// RVA: 0x2B30B8C Offset: 0x2B30B8C VA: 0x2B30B8C
	private void InitReviveZoneInfo() { }

	// RVA: 0x2B374E4 Offset: 0x2B374E4 VA: 0x2B374E4
	private void ShowFirstEnterReviveZoneEffect() { }

	// RVA: 0x2B37A74 Offset: 0x2B37A74 VA: 0x2B37A74
	private void ShowReviveZoneInfo() { }

	// RVA: 0x2B37CE4 Offset: 0x2B37CE4 VA: 0x2B37CE4
	private void HideScreenUIVfx() { }

	// RVA: 0x2B37DA0 Offset: 0x2B37DA0 VA: 0x2B37DA0
	private void OnAutoSelfReviveTimesChange() { }

	// RVA: 0x2B38100 Offset: 0x2B38100 VA: 0x2B38100
	private void OnTeamBoughtCountChanged(uint itemId, uint id1) { }

	// RVA: 0x2B38338 Offset: 0x2B38338 VA: 0x2B38338
	private void OnIngameShopItemsReady() { }

	// RVA: 0x2B38398 Offset: 0x2B38398 VA: 0x2B38398
	private void OnPlayerDead(Player ctx) { }

	// RVA: 0x2B38588 Offset: 0x2B38588 VA: 0x2B38588
	private void OnPlayerRevive(uint playerId) { }

	// RVA: 0x2B3875C Offset: 0x2B3875C VA: 0x2B3875C
	private void OnPlayerLanded() { }

	// RVA: 0x2B387C4 Offset: 0x2B387C4 VA: 0x2B387C4
	private void RefreshReviveBtn() { }

	// RVA: 0x2B36E00 Offset: 0x2B36E00 VA: 0x2B36E00
	private void ShowSoloRevieTips(string key, object[] param) { }

	// RVA: 0x2B377A8 Offset: 0x2B377A8 VA: 0x2B377A8
	private void ShowZoneRevieTips(string key, object[] param) { }

	// RVA: 0x2B389C8 Offset: 0x2B389C8 VA: 0x2B389C8
	private void ShowReviveTips(string key, ResourceID resID, object[] param) { }

	// RVA: 0x2B38B50 Offset: 0x2B38B50 VA: 0x2B38B50
	private void OnFloatingLandStart() { }

	// RVA: 0x2B38BB0 Offset: 0x2B38BB0 VA: 0x2B38BB0
	private void OnReviveMissionStart(KIAGACENIBN ctx) { }

	// RVA: 0x2B38D9C Offset: 0x2B38D9C VA: 0x2B38D9C
	private void OnObserverStatusChangeCallback(GEvent data) { }

	// RVA: 0x2B38FFC Offset: 0x2B38FFC VA: 0x2B38FFC
	private void OnGetTokenToShow(UiHudGetTokenShowBubbleContext ctx) { }

	// RVA: 0x2B3A15C Offset: 0x2B3A15C VA: 0x2B3A15C
	private void SetGetTokenVFXShow(CGKLNDNABDB type) { }

	// RVA: 0x2B39200 Offset: 0x2B39200 VA: 0x2B39200
	private void OnGetTokenFromTokenMachine(int count, HMGPJFPFGNN playerID, uint indexBitArrayMask, bool showBubbleIcon = true) { }

	// RVA: 0x2B3A1F4 Offset: 0x2B3A1F4 VA: 0x2B3A1F4
	private void RefreshTokenDetailByIndexMask(uint indexBitArrayMask) { }

	// RVA: 0x2B39844 Offset: 0x2B39844 VA: 0x2B39844
	private void OnKingGetToken(int count) { }

	// RVA: 0x2B39B8C Offset: 0x2B39B8C VA: 0x2B39B8C
	private void OnGetTokenFromTreasureHunt(int count, HMGPJFPFGNN playerID) { }

	// RVA: 0x2B369E4 Offset: 0x2B369E4 VA: 0x2B369E4
	private void OnReviveBuffChanged(float value, float value1) { }

	// RVA: 0x2B3A2F4 Offset: 0x2B3A2F4 VA: 0x2B3A2F4
	private void OnGotGlooAirdropToken(uint num) { }

	// RVA: 0x2B3A4EC Offset: 0x2B3A4EC VA: 0x2B3A4EC
	private void OnGotGlooWorldModuleToken(uint num) { }

	// RVA: 0x2B31034 Offset: 0x2B31034 VA: 0x2B31034
	private void HideBubble() { }

	// RVA: 0x2B337A4 Offset: 0x2B337A4 VA: 0x2B337A4
	public bool CheckLocalHaveReviveTimes() { }

	// RVA: 0x2B3A568 Offset: 0x2B3A568 VA: 0x2B3A568
	private void OnPlayerReviveCountChanged() { }

	// RVA: 0x2B3A5D0 Offset: 0x2B3A5D0 VA: 0x2B3A5D0
	private void OnSoloRPReviveChanged(uint newValue, bool isIncrease) { }

	// RVA: 0x2B3A714 Offset: 0x2B3A714 VA: 0x2B3A714
	private void OnCommonCoinsGot(int cnt, int reason) { }

	// RVA: 0x2B311B0 Offset: 0x2B311B0 VA: 0x2B311B0
	private void HideCommonCoinsGot() { }

	// RVA: 0x2B32370 Offset: 0x2B32370 VA: 0x2B32370
	private bool IsNIPTeamAutoReviveMode() { }

	// RVA: 0x2B3ACA8 Offset: 0x2B3ACA8 VA: 0x2B3ACA8
	private void OnLandingFightProtectionInfoChanged(GEvent evt) { }

	// RVA: 0x2B3B1DC Offset: 0x2B3B1DC VA: 0x2B3B1DC
	private void RefreshTeamLandingFightProtectionCount(bool hasProtection) { }

	// RVA: 0x2B3B360 Offset: 0x2B3B360 VA: 0x2B3B360
	public bool TryGetLandingFightProtectStateIconWorldPos(out Vector3 worldPos) { }

	// RVA: 0x2B3B260 Offset: 0x2B3B260 VA: 0x2B3B260
	private void HideCustomRevive() { }

	// RVA: 0x2B314DC Offset: 0x2B314DC VA: 0x2B314DC
	private void RefreshCustomReviveRootState(bool isShowCustome) { }

	// RVA: 0x2B315E0 Offset: 0x2B315E0 VA: 0x2B315E0
	private void RefreshReviveZoneRootState(bool isShowReviveZone) { }

	// RVA: 0x2B3B4A0 Offset: 0x2B3B4A0 VA: 0x2B3B4A0
	private void RefreshGhostCircleState(bool isShowRevive) { }

	// RVA: 0x2B3B654 Offset: 0x2B3B654 VA: 0x2B3B654
	private void RefreshGhostCircleReviveLastCount(int count) { }

	// RVA: 0x2B3B9A8 Offset: 0x2B3B9A8 VA: 0x2B3B9A8
	private void OnAddPlayer() { }

	// RVA: 0x2B37F90 Offset: 0x2B37F90 VA: 0x2B37F90
	private void TryRefreshReviveBtnOnGround() { }

	// RVA: 0x2B316C8 Offset: 0x2B316C8 VA: 0x2B316C8
	private void RefreshLandingFightProtectGroup() { }

	// RVA: 0x2B3291C Offset: 0x2B3291C VA: 0x2B3291C
	private void CheckAndUpdateReviveState() { }

	// RVA: 0x2B3367C Offset: 0x2B3367C VA: 0x2B3367C
	private void SetAndUpdateReviveBtnVisibilityStatus(uint flag, bool value) { }

	// RVA: 0x2B357C8 Offset: 0x2B357C8 VA: 0x2B357C8
	private void HideReviveBtn() { }

	// RVA: 0x2B3BAD4 Offset: 0x2B3BAD4 VA: 0x2B3BAD4
	private void UpdateReviveBtnVisibility() { }

	// RVA: 0x2B31920 Offset: 0x2B31920 VA: 0x2B31920
	public void OnRemainingInfoRatingShow() { }

	// RVA: 0x2B3BC10 Offset: 0x2B3BC10 VA: 0x2B3BC10
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2B3BCF8 Offset: 0x2B3BCF8 VA: 0x2B3BCF8
	private void <OnEnable>b__55_0(GameObject go, bool v) { }

	[CompilerGenerated]
	// RVA: 0x2B3BD24 Offset: 0x2B3BD24 VA: 0x2B3BD24
	private void <RefreshReviveTipsPanel>b__71_0() { }

	[CompilerGenerated]
	// RVA: 0x2B3BD2C Offset: 0x2B3BD2C VA: 0x2B3BD2C
	private void <RefreshReviveBtn>b__123_0() { }

	// RVA: 0x2B3BE24 Offset: 0x2B3BE24 VA: 0x2B3BE24
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2B3BE2C Offset: 0x2B3BE2C VA: 0x2B3BE2C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2B3BE34 Offset: 0x2B3BE34 VA: 0x2B3BE34
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2B3BE3C Offset: 0x2B3BE3C VA: 0x2B3BE3C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ReviveIconState // TypeDefIndex: 19293
{

	// Fields
	public int value__; // 0x0
	public const UIHudTokenController.ReviveIconState None = 0;
	public const UIHudTokenController.ReviveIconState SoloRevive = 1;
	public const UIHudTokenController.ReviveIconState AutoRevive = 2;
	public const UIHudTokenController.ReviveIconState ZoneRevive = 3;
	public const UIHudTokenController.ReviveIconState Finished = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EReviveType // TypeDefIndex: 19294
{

	// Fields
	public int value__; // 0x0
	public const UIHudTokenController.EReviveType SoloRevive = 0;
	public const UIHudTokenController.EReviveType DiwaliBuff = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EReviveCardState // TypeDefIndex: 19295
{

	// Fields
	public int value__; // 0x0
	public const UIHudTokenController.EReviveCardState None = 0;
	public const UIHudTokenController.EReviveCardState CountLimited = 1;
	public const UIHudTokenController.EReviveCardState TimeLimited = 2;
	public const UIHudTokenController.EReviveCardState TimeLimitCountdown = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoPlayPlayEffect>d__68 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19296
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudTokenController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2B3BE44 Offset: 0x2B3BE44 VA: 0x2B3BE44
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2B3BE70 Offset: 0x2B3BE70 VA: 0x2B3BE70 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2B3BE74 Offset: 0x2B3BE74 VA: 0x2B3BE74 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2B3BF84 Offset: 0x2B3BF84 VA: 0x2B3BF84 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2B3BF8C Offset: 0x2B3BF8C VA: 0x2B3BF8C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2B3BFCC Offset: 0x2B3BFCC VA: 0x2B3BFCC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <UpdateBuySelfReviveState>d__84 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19297
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudTokenController <>4__this; // 0x20
	public NPMINAPLOCJ game; // 0x28
	private bool <showPopTip>5__2; // 0x30
	private WaitForSeconds <waitFixedDeltaTime>5__3; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2B3BFD4 Offset: 0x2B3BFD4 VA: 0x2B3BFD4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2B3C000 Offset: 0x2B3C000 VA: 0x2B3C000 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2B3C004 Offset: 0x2B3C004 VA: 0x2B3C004 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2B3C484 Offset: 0x2B3C484 VA: 0x2B3C484 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2B3C48C Offset: 0x2B3C48C VA: 0x2B3C48C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2B3C4CC Offset: 0x2B3C4CC VA: 0x2B3C4CC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
