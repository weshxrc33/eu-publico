// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudCSLadderMatchResult_2027Controller : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 17819
{

	// Fields
	private UIHudCSLadderMatchResult_2027View m_View; // 0xF0
	private const string ANIMATION_ENTER = "UIHudCSLadderMatchResult_In";
	private const string ANIMATION_RANK_UP = "UILadderCSMatchRankUp";
	private const string ANIMATION_RANK_DOWN = "UILadderCSMatchRankDown";
	private const string ANIMATION_RANK_GREAT_UP_NEXT = "UIHudCSLadderMatchResult_Hide002";
	private const string ANIMATION_SHIELD = "UIFXShield3";
	private const string ANIMATION_FIRST_REACH = "UILadderCSMatchRankUpFirstReach";
	private const string ANIMATION_FIRST_REACH_BIG_UPGRADE = "UIHudCSLadderMatchResult_InFirstReach";
	private const float RANK_UPDATE_WAIT_TIME = 0.1;
	private const float PROTECT_FLY_STAR_ANIM_TIME = 0.5;
	private JAOINJHFCPM m_MatchMode; // 0xF8
	private uint m_GameMode; // 0xFC
	private UIHudFirstReachLabel_2027Controller m_FirstReachLabel; // 0x100
	private bool IsWin; // 0x108
	private int RankBefore; // 0x10C
	private int RankAfter; // 0x110
	private int PointsBefore; // 0x114
	private int PointsAfter; // 0x118
	private int PointsVeteran; // 0x11C
	private uint PreProtect; // 0x120
	private uint CurProtect; // 0x124
	private uint ProtectBeforeMultiMapBonus; // 0x128
	private bool MultiMapBonus; // 0x12C
	private float CsMultiMapBonusRadio; // 0x130
	private CSRankData CurrentLevelData; // 0x138
	private CSRankData OldLevelData; // 0x140
	private LadderMatchStarGroup StarGroupBefore; // 0x148
	private LadderMatchStarGroup StarGroupAfter; // 0x150
	private bool IsInProtect; // 0x158
	private bool IsInAntiHackProtect; // 0x159
	private bool m_IsSpecialModeProtect; // 0x15A
	private uint m_NoDeductCardId; // 0x15C
	private bool ShowBigUpgradeAnimation; // 0x160
	private uint m_RankDValuePoints; // 0x164
	private uint m_AchieveProtectionScore; // 0x168
	private uint m_BadBehaviorCompensation; // 0x16C
	private uint m_DaliyFirstWin; // 0x170
	private int m_AFKPunish; // 0x174
	private int m_NegativePoint; // 0x178
	private uint m_BattlePoints; // 0x17C
	private int m_BaseProtectPoints; // 0x180
	private uint m_MVPPoints; // 0x184
	private uint m_ReviveAndHealPoints; // 0x188
	private uint m_StreakWinPoints; // 0x18C
	private uint m_CSDailyTaskPoints; // 0x190
	private uint m_CSSpecialTaskProtectPoints; // 0x194
	private uint m_KingScore; // 0x198
	private uint m_ProtectionBattlePoints; // 0x19C
	private uint m_HackerProtectionPoints; // 0x1A0
	private uint m_LongGameProtectPoints; // 0x1A4
	private uint m_MedalProtectPoints; // 0x1A8
	private Color m_ColorDeductPoint; // 0x1AC
	private Color m_ColorTeamIsolationDeduct; // 0x1BC
	private Color m_ColorSpecialPoint; // 0x1CC
	private uint m_ProtectPointsAddStars; // 0x1DC
	private bool m_IsUseDoubleBonusCard; // 0x1E0
	private bool m_IsCsLoserProtectStar; // 0x1E1
	private bool m_IsCsLoserAddStar; // 0x1E2
	private bool m_IsNewMapProtect; // 0x1E3
	private bool m_HasFinishMapTask; // 0x1E4
	private uint m_FirstSpecialBonusType; // 0x1E8
	private uint m_SecondSpecialBonusType; // 0x1EC
	private uint m_StreakWins; // 0x1F0
	private uint m_MultiMapPoints; // 0x1F4
	private uint m_CrossModeBounsPoints; // 0x1F8
	private int m_ClanBonusCardPoints; // 0x1FC
	private uint m_ClanBonusCardId; // 0x200
	private string m_ProtectTitleTipDesc; // 0x208
	private string m_WeaponPowerTipDesc; // 0x210
	private UIProtectionPointCircleController m_ProtectCircleCtr; // 0x218
	private bool m_NeedBigUpgradeAnim; // 0x220
	private uint m_ProtectPointBefAnim; // 0x224
	private uint m_RankBeforeBaseScore; // 0x228
	private UIModelCSLadderMatch m_ModelLadderCS; // 0x230
	private uint m_SkipedExtraStarNum; // 0x238
	private bool m_IsWinNoStar; // 0x23C
	private bool m_IsTeamingStarSuppressed; // 0x23D
	private UIHudMatchResultPointsItemController m_AchieveScoreCtr; // 0x240
	private UIHudMatchResultSpecialBonusItemController m_ExtraStarBounsCtr; // 0x248
	private bool m_CanCloseFlag; // 0x250
	private UIHudLadderMatchSeasonCertificationItemController m_SeasonCertItemCtrl; // 0x258
	private Transform m_SeasonCertLargeParent; // 0x260
	private UIHudLadderMatchSeasonCertificationController m_SeasonCertLargeCtrl; // 0x268
	private bool m_IsSeasonCertBtnHidden; // 0x270
	private bool m_CanSetFinalStateFlag; // 0x271
	private uint m_GroupBeforeStarCnt; // 0x274
	private uint m_GroupAfterStarCnt; // 0x278
	private bool m_IsVeteranCallBackBuffEffected; // 0x27C
	private bool m_IsBattlePointsRankUpgrade; // 0x27D
	private bool m_NeedShieldAnim; // 0x27E
	private int m_BigUpGradeAnimPanelDepth; // 0x280
	private CSRankData m_CSMinHeriocRankData; // 0x288
	private bool m_WaitSeasonYearData; // 0x290
	private UIBaseController m_SeasonYearMatchResultCtrl; // 0x298
	private UICSPeakTournamentMatchResultController m_CSPeakTournamentMatchResultCtrl; // 0x2A0
	private bool m_IsFirstReach; // 0x2A8
	private uint m_EighthTrainRoundProtectPoint; // 0x2AC
	private MatchIncome m_MatchIncome; // 0x2B0
	private MatchStats m_MatchStats; // 0x2B8
	private bool m_BehaviorBanDrop; // 0x2C0
	private uint m_CsSpecialModeProtectionPoints; // 0x2C4
	private UIHudCrossModeTipController m_CrossModeTipCtrl; // 0x2C8
	private int m_RateBySummaryLV; // 0x2D0
	private GameObject m_BgPanelGlowUIFX; // 0x2D8
	private GameObject m_MedalBgUIFX; // 0x2E0
	private ResourceID m_MedalBgUIFXRes; // 0x2E8

	// Methods

	// RVA: 0x245BDBC Offset: 0x245BDBC VA: 0x245BDBC
	public static ResourceID GetResourceID() { }

	// RVA: 0x245BE70 Offset: 0x245BE70 VA: 0x245BE70
	public void SetResultData(MatchIncome incomeData, MatchStats statsData) { }

	// RVA: 0x245D044 Offset: 0x245D044 VA: 0x245D044
	private void SetCSHeroicStarMaxLabel() { }

	// RVA: 0x245DEB8 Offset: 0x245DEB8 VA: 0x245DEB8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x245E35C Offset: 0x245E35C VA: 0x245E35C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x245E45C Offset: 0x245E45C VA: 0x245E45C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x245E560 Offset: 0x245E560 VA: 0x245E560 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x245CF24 Offset: 0x245CF24 VA: 0x245CF24
	private void InitResultPageBG() { }

	// RVA: 0x245E5C4 Offset: 0x245E5C4 VA: 0x245E5C4
	private void RefreshMedalBgUIFX() { }

	// RVA: 0x245E87C Offset: 0x245E87C VA: 0x245E87C
	private void OnAnimEvt(string animEvtName) { }

	// RVA: 0x245DD34 Offset: 0x245DD34 VA: 0x245DD34
	private void InitBgGlowUIFX() { }

	// RVA: 0x245EB04 Offset: 0x245EB04 VA: 0x245EB04
	private bool isReachHeroic(CSRankData data) { }

	// RVA: 0x245EB78 Offset: 0x245EB78 VA: 0x245EB78
	private void OnLargeRankGapNoStarTipClick() { }

	// RVA: 0x245ED30 Offset: 0x245ED30 VA: 0x245ED30
	private void SetOccupationUpdate() { }

	// RVA: 0x245C2D0 Offset: 0x245C2D0 VA: 0x245C2D0
	private CSRankData GetRankDataByRank(int rank) { }

	// RVA: 0x245EF94 Offset: 0x245EF94 VA: 0x245EF94
	private void OnMaskClick() { }

	// RVA: 0x245F668 Offset: 0x245F668 VA: 0x245F668
	private void GenareteFirstReachLabel() { }

	[IteratorStateMachine]
	// RVA: 0x245F7BC Offset: 0x245F7BC VA: 0x245F7BC
	private IEnumerator PlayUpStarAnim(LadderMatchStarGroup currentStarGroup, bool needExtraAnim) { }

	[IteratorStateMachine]
	// RVA: 0x245F8C8 Offset: 0x245F8C8 VA: 0x245F8C8
	private IEnumerator PlayLoseStarAnim(LadderMatchStarGroup currentStarGroup) { }

	[IteratorStateMachine]
	// RVA: 0x245F9C8 Offset: 0x245F9C8 VA: 0x245F9C8
	private IEnumerator PlayProtectPointExtraStarAnim(Vector3 endPos) { }

	[IteratorStateMachine]
	// RVA: 0x245FADC Offset: 0x245FADC VA: 0x245FADC
	private IEnumerator StartLadderResultAnimation() { }

	// RVA: 0x245FBB8 Offset: 0x245FBB8 VA: 0x245FBB8
	private void PlayCircleAnimAfterStarAnim() { }

	[IteratorStateMachine]
	// RVA: 0x245FD9C Offset: 0x245FD9C VA: 0x245FD9C
	private IEnumerator PlayShieldAnim() { }

	[IteratorStateMachine]
	// RVA: 0x245FE78 Offset: 0x245FE78 VA: 0x245FE78
	private IEnumerator PlayBigUpgradeAnimation() { }

	// RVA: 0x245DC80 Offset: 0x245DC80 VA: 0x245DC80
	private void SetCSCrossModeTip() { }

	// RVA: 0x245FF54 Offset: 0x245FF54 VA: 0x245FF54
	private void PlayCrossModeAnim() { }

	// RVA: 0x245DAA0 Offset: 0x245DAA0 VA: 0x245DAA0
	private void InitGrandMasterPos() { }

	// RVA: 0x245C380 Offset: 0x245C380 VA: 0x245C380
	private void SetOldRankUIGroup() { }

	// RVA: 0x245C8A0 Offset: 0x245C8A0 VA: 0x245C8A0
	private void SetCurrentRankUIGroup() { }

	[IteratorStateMachine]
	// RVA: 0x2460270 Offset: 0x2460270 VA: 0x2460270
	private IEnumerator PlayAndWaitingForAnimationOver(Animation animationCom, string animation) { }

	// RVA: 0x245D65C Offset: 0x245D65C VA: 0x245D65C
	private void SetSpecialTips() { }

	// RVA: 0x2460378 Offset: 0x2460378 VA: 0x2460378
	private bool IsInvalidMatch() { }

	// RVA: 0x245D88C Offset: 0x245D88C VA: 0x245D88C
	private void SetNotifyInfo() { }

	// RVA: 0x245D42C Offset: 0x245D42C VA: 0x245D42C
	private void SetScoreInfoPanel() { }

	// RVA: 0x2460E08 Offset: 0x2460E08 VA: 0x2460E08
	private void InitSeasonCertification() { }

	// RVA: 0x245E93C Offset: 0x245E93C VA: 0x245E93C
	private void OpenSeasonCertificationLarge() { }

	// RVA: 0x24639AC Offset: 0x24639AC VA: 0x24639AC
	private void SetSeasonCertificationBtnHidden(bool hidden) { }

	// RVA: 0x24610F0 Offset: 0x24610F0 VA: 0x24610F0
	private void FitScrollViewHeightToContent(UIScrollView scrollView, UITable contentTable) { }

	// RVA: 0x2461360 Offset: 0x2461360 VA: 0x2461360
	private void SetProtectionPointsCircle() { }

	// RVA: 0x2463B04 Offset: 0x2463B04 VA: 0x2463B04
	private void GetRankBeforeBaseScore() { }

	// RVA: 0x2461588 Offset: 0x2461588 VA: 0x2461588
	private void SetProtectionPoints() { }

	// RVA: 0x246042C Offset: 0x246042C VA: 0x246042C
	private void SetSpecialBonus() { }

	// RVA: 0x2463D80 Offset: 0x2463D80 VA: 0x2463D80
	private void SetRankRelocationUIState() { }

	// RVA: 0x2463C30 Offset: 0x2463C30 VA: 0x2463C30
	private void SetSpecialBonusItemViewData(uint bounsType, UIHudMatchResultSpecialBonusItemController ItemCtr) { }

	// RVA: 0x2463B80 Offset: 0x2463B80 VA: 0x2463B80
	private void SetSpecialBonusType(uint bounsType) { }

	// RVA: 0x245CE08 Offset: 0x245CE08 VA: 0x245CE08
	private void SetBigUpgradeRankState() { }

	// RVA: 0x246092C Offset: 0x246092C VA: 0x246092C
	private void SetWeaponPower() { }

	// RVA: 0x245F028 Offset: 0x245F028 VA: 0x245F028
	private void SetToFinalState() { }

	// RVA: 0x246408C Offset: 0x246408C VA: 0x246408C
	private void CheckAndPopSeasonYearWindow() { }

	// RVA: 0x2464418 Offset: 0x2464418 VA: 0x2464418
	private void PopSeasonYearWindow(uint seasonYearId) { }

	// RVA: 0x2464184 Offset: 0x2464184 VA: 0x2464184
	private void CheckAndPopCSPeakWindow() { }

	// RVA: 0x2464588 Offset: 0x2464588 VA: 0x2464588 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x24646F4 Offset: 0x24646F4 VA: 0x24646F4 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2464780 Offset: 0x2464780 VA: 0x2464780
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x24647FC Offset: 0x24647FC VA: 0x24647FC
	private void <PlayBigUpgradeAnimation>b__129_0() { }

	[CompilerGenerated]
	// RVA: 0x24648F8 Offset: 0x24648F8 VA: 0x24648F8
	private void <PlayBigUpgradeAnimation>b__129_1() { }

	// RVA: 0x24648FC Offset: 0x24648FC VA: 0x24648FC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2464904 Offset: 0x2464904 VA: 0x2464904
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x246490C Offset: 0x246490C VA: 0x246490C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2464914 Offset: 0x2464914 VA: 0x2464914
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayAndWaitingForAnimationOver>d__135 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17812
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Animation animationCom; // 0x20
	public string animation; // 0x28
	private float <aniamtionTime>5__2; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x246034C Offset: 0x246034C VA: 0x246034C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x246491C Offset: 0x246491C VA: 0x246491C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2464920 Offset: 0x2464920 VA: 0x2464920 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2464AB8 Offset: 0x2464AB8 VA: 0x2464AB8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2464AC0 Offset: 0x2464AC0 VA: 0x2464AC0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2464B00 Offset: 0x2464B00 VA: 0x2464B00 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayBigUpgradeAnimation>d__129 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17813
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudCSLadderMatchResult_2027Controller <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x245FF28 Offset: 0x245FF28 VA: 0x245FF28
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2464B08 Offset: 0x2464B08 VA: 0x2464B08 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2464B0C Offset: 0x2464B0C VA: 0x2464B0C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2464EE4 Offset: 0x2464EE4 VA: 0x2464EE4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2464EEC Offset: 0x2464EEC VA: 0x2464EEC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2464F2C Offset: 0x2464F2C VA: 0x2464F2C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayLoseStarAnim>d__124 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17814
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LadderMatchStarGroup currentStarGroup; // 0x20
	public UIHudCSLadderMatchResult_2027Controller <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x245F99C Offset: 0x245F99C VA: 0x245F99C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2464F34 Offset: 0x2464F34 VA: 0x2464F34 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2464F38 Offset: 0x2464F38 VA: 0x2464F38 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x246506C Offset: 0x246506C VA: 0x246506C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2465074 Offset: 0x2465074 VA: 0x2465074 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x24650B4 Offset: 0x24650B4 VA: 0x24650B4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayProtectPointExtraStarAnim>d__125 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17815
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudCSLadderMatchResult_2027Controller <>4__this; // 0x20
	public Vector3 endPos; // 0x28
	private float <deltaTime>5__2; // 0x34

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x245FAB0 Offset: 0x245FAB0 VA: 0x245FAB0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x24650BC Offset: 0x24650BC VA: 0x24650BC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x24650C0 Offset: 0x24650C0 VA: 0x24650C0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2465308 Offset: 0x2465308 VA: 0x2465308 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2465310 Offset: 0x2465310 VA: 0x2465310 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2465350 Offset: 0x2465350 VA: 0x2465350 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayShieldAnim>d__128 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17816
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudCSLadderMatchResult_2027Controller <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x245FE4C Offset: 0x245FE4C VA: 0x245FE4C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2465358 Offset: 0x2465358 VA: 0x2465358 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x246535C Offset: 0x246535C VA: 0x246535C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2465478 Offset: 0x2465478 VA: 0x2465478 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2465480 Offset: 0x2465480 VA: 0x2465480 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x24654C0 Offset: 0x24654C0 VA: 0x24654C0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayUpStarAnim>d__123 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17817
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LadderMatchStarGroup currentStarGroup; // 0x20
	public bool needExtraAnim; // 0x28
	public UIHudCSLadderMatchResult_2027Controller <>4__this; // 0x30
	private LadderMatchStar <starNeedGain>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x245F89C Offset: 0x245F89C VA: 0x245F89C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x24654C8 Offset: 0x24654C8 VA: 0x24654C8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x24654CC Offset: 0x24654CC VA: 0x24654CC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x24657EC Offset: 0x24657EC VA: 0x24657EC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x24657F4 Offset: 0x24657F4 VA: 0x24657F4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2465834 Offset: 0x2465834 VA: 0x2465834 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartLadderResultAnimation>d__126 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17818
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudCSLadderMatchResult_2027Controller <>4__this; // 0x20
	private int <pointsDelta>5__2; // 0x28
	private int <starNeedPlayExtraAnim>5__3; // 0x2C
	private bool <isUpStar>5__4; // 0x30
	private bool <isLevelChange>5__5; // 0x31
	private LadderMatchStarGroup <currentStarGroup>5__6; // 0x38
	private int <star>5__7; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x245FB8C Offset: 0x245FB8C VA: 0x245FB8C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x246583C Offset: 0x246583C VA: 0x246583C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2465840 Offset: 0x2465840 VA: 0x2465840 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x24662F8 Offset: 0x24662F8 VA: 0x24662F8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2466300 Offset: 0x2466300 VA: 0x2466300 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2466340 Offset: 0x2466340 VA: 0x2466340 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
