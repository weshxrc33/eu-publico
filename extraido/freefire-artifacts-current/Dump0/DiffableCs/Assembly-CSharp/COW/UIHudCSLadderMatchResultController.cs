// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudCSLadderMatchResultController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 17811
{

	// Fields
	private UIHudCSLadderMatchResultView m_View; // 0xF0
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
	private UIHudFirstReachLabelController m_FirstReachLabel; // 0x100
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
	private UIModelPeriodicLadderMatch m_ModelLadderPeriodic; // 0x230
	private UIModelCSLadderMatch m_ModelLadderCS; // 0x238
	private uint m_SkipedExtraStarNum; // 0x240
	private bool m_IsWinNoStar; // 0x244
	private bool m_IsTeamingStarSuppressed; // 0x245
	private UIHudMatchResultPointsItemController m_AchieveScoreCtr; // 0x248
	private UIHudMatchResultSpecialBonusItemController m_ExtraStarBounsCtr; // 0x250
	private bool m_CanCloseFlag; // 0x258
	private bool m_CanSetFinalStateFlag; // 0x259
	private uint m_GroupBeforeStarCnt; // 0x25C
	private uint m_GroupAfterStarCnt; // 0x260
	private bool m_IsVeteranCallBackBuffEffected; // 0x264
	private bool m_IsBattlePointsRankUpgrade; // 0x265
	private bool m_NeedShieldAnim; // 0x266
	private int m_BigUpGradeAnimPanelDepth; // 0x268
	private CSRankData m_CSMinHeriocRankData; // 0x270
	private bool m_WaitSeasonYearData; // 0x278
	private UIBaseController m_SeasonYearMatchResultCtrl; // 0x280
	private UICSPeakTournamentMatchResultController m_CSPeakTournamentMatchResultCtrl; // 0x288
	private bool m_IsFirstReach; // 0x290
	private uint m_EighthTrainRoundProtectPoint; // 0x294
	private MatchIncome m_MatchIncome; // 0x298
	private MatchStats m_MatchStats; // 0x2A0
	private bool m_BehaviorBanDrop; // 0x2A8
	private uint m_CsSpecialModeProtectionPoints; // 0x2AC
	private UIHudCrossModeTipController m_CrossModeTipCtrl; // 0x2B0
	private int m_RateBySummaryLV; // 0x2B8

	// Methods

	// RVA: 0x2451DF8 Offset: 0x2451DF8 VA: 0x2451DF8
	public static ResourceID GetResourceID() { }

	// RVA: 0x24409DC Offset: 0x24409DC VA: 0x24409DC
	public void SetResultData(MatchIncome incomeData, MatchStats statsData, JAOINJHFCPM matchMode = 6) { }

	// RVA: 0x2452E50 Offset: 0x2452E50 VA: 0x2452E50
	private void SetCSHeroicStarMaxLabel() { }

	// RVA: 0x2453B8C Offset: 0x2453B8C VA: 0x2453B8C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x24540F4 Offset: 0x24540F4 VA: 0x24540F4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x24541F4 Offset: 0x24541F4 VA: 0x24541F4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2454364 Offset: 0x2454364 VA: 0x2454364 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2451EA4 Offset: 0x2451EA4 VA: 0x2451EA4
	private bool IsCSRanking() { }

	// RVA: 0x24543C8 Offset: 0x24543C8 VA: 0x24543C8
	private bool isReachHeroic(CSRankData data) { }

	// RVA: 0x245443C Offset: 0x245443C VA: 0x245443C
	private void OnProtectTitleTipClick() { }

	// RVA: 0x245451C Offset: 0x245451C VA: 0x245451C
	private void OnWeaponPowerTitleTip() { }

	// RVA: 0x24545FC Offset: 0x24545FC VA: 0x24545FC
	private void OnOccupationUpdateTipClick() { }

	// RVA: 0x2454728 Offset: 0x2454728 VA: 0x2454728
	private void OnLargeRankGapNoStarTipClick() { }

	// RVA: 0x24548E0 Offset: 0x24548E0 VA: 0x24548E0
	private void SetOccupationUpdate() { }

	// RVA: 0x2451F0C Offset: 0x2451F0C VA: 0x2451F0C
	private CSRankData GetRankDataByRank(int rank) { }

	// RVA: 0x2454B44 Offset: 0x2454B44 VA: 0x2454B44
	private void OnMaskClick() { }

	// RVA: 0x24552C4 Offset: 0x24552C4 VA: 0x24552C4
	private void GenareteFirstReachLabel() { }

	[IteratorStateMachine]
	// RVA: 0x2455418 Offset: 0x2455418 VA: 0x2455418
	private IEnumerator PlayUpStarAnim(LadderMatchStarGroup currentStarGroup, bool needExtraAnim) { }

	[IteratorStateMachine]
	// RVA: 0x24554FC Offset: 0x24554FC VA: 0x24554FC
	private IEnumerator PlayLoseStarAnim(LadderMatchStarGroup currentStarGroup) { }

	[IteratorStateMachine]
	// RVA: 0x24555D4 Offset: 0x24555D4 VA: 0x24555D4
	private IEnumerator PlayProtectPointExtraStarAnim(Vector3 endPos) { }

	[IteratorStateMachine]
	// RVA: 0x24556C0 Offset: 0x24556C0 VA: 0x24556C0
	private IEnumerator StartLadderResultAnimation() { }

	// RVA: 0x2455774 Offset: 0x2455774 VA: 0x2455774
	private void PlayCircleAnimAfterStarAnim() { }

	[IteratorStateMachine]
	// RVA: 0x2455958 Offset: 0x2455958 VA: 0x2455958
	private IEnumerator PlayShieldAnim() { }

	// RVA: 0x2455A0C Offset: 0x2455A0C VA: 0x2455A0C
	private void SetSettlementContentVisible(bool visible) { }

	[IteratorStateMachine]
	// RVA: 0x2455AB0 Offset: 0x2455AB0 VA: 0x2455AB0
	private IEnumerator PlayBigUpgradeAnimation() { }

	// RVA: 0x2453AD8 Offset: 0x2453AD8 VA: 0x2453AD8
	private void SetCSCrossModeTip() { }

	// RVA: 0x2455B64 Offset: 0x2455B64 VA: 0x2455B64
	private void PlayCrossModeAnim() { }

	// RVA: 0x24538B0 Offset: 0x24538B0 VA: 0x24538B0
	private void InitGrandMasterPos() { }

	// RVA: 0x2452034 Offset: 0x2452034 VA: 0x2452034
	private void SetOldRankUIGroup() { }

	// RVA: 0x245266C Offset: 0x245266C VA: 0x245266C
	private void SetCurrentRankUIGroup() { }

	[IteratorStateMachine]
	// RVA: 0x2455E80 Offset: 0x2455E80 VA: 0x2455E80
	private IEnumerator PlayAndWaitingForAnimationOver(Animation animationCom, string animation) { }

	// RVA: 0x2453474 Offset: 0x2453474 VA: 0x2453474
	private void SetSpecialTips() { }

	// RVA: 0x2455F60 Offset: 0x2455F60 VA: 0x2455F60
	private bool IsInvalidMatch() { }

	// RVA: 0x24536A0 Offset: 0x24536A0 VA: 0x24536A0
	private void SetNotifyInfo() { }

	// RVA: 0x2453290 Offset: 0x2453290 VA: 0x2453290
	private void SetScoreInfoPanel() { }

	// RVA: 0x2456A7C Offset: 0x2456A7C VA: 0x2456A7C
	private void SetProtectionPointsCircle() { }

	// RVA: 0x2459078 Offset: 0x2459078 VA: 0x2459078
	private void GetRankBeforeBaseScore() { }

	// RVA: 0x2456C54 Offset: 0x2456C54 VA: 0x2456C54
	private void SetProtectionPoints() { }

	// RVA: 0x2456014 Offset: 0x2456014 VA: 0x2456014
	private void SetSpecialBonus() { }

	// RVA: 0x24593A0 Offset: 0x24593A0 VA: 0x24593A0
	private void SetRankRelocationUIState() { }

	// RVA: 0x2459160 Offset: 0x2459160 VA: 0x2459160
	private void SetSpecialBonusItemViewData(uint bounsType, UIHudMatchResultSpecialBonusItemController ItemCtr) { }

	// RVA: 0x24592F0 Offset: 0x24592F0 VA: 0x24592F0
	private void SetSpecialBonusType(uint bounsType) { }

	// RVA: 0x2452CEC Offset: 0x2452CEC VA: 0x2452CEC
	private void SetBigUpgradeRankState() { }

	// RVA: 0x24565A0 Offset: 0x24565A0 VA: 0x24565A0
	private void SetWeaponPower() { }

	// RVA: 0x2454BD8 Offset: 0x2454BD8 VA: 0x2454BD8
	private void SetToFinalState() { }

	// RVA: 0x24596D4 Offset: 0x24596D4 VA: 0x24596D4
	private void CheckAndPopSeasonYearWindow() { }

	// RVA: 0x2459AF0 Offset: 0x2459AF0 VA: 0x2459AF0
	private void PopSeasonYearWindow(uint seasonYearId) { }

	// RVA: 0x245981C Offset: 0x245981C VA: 0x245981C
	private void CheckAndPopCSPeakWindow() { }

	// RVA: 0x2459C58 Offset: 0x2459C58 VA: 0x2459C58 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2459DC4 Offset: 0x2459DC4 VA: 0x2459DC4 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2459E50 Offset: 0x2459E50 VA: 0x2459E50
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2459E60 Offset: 0x2459E60 VA: 0x2459E60
	private void <PlayBigUpgradeAnimation>b__124_0() { }

	[CompilerGenerated]
	// RVA: 0x2459F4C Offset: 0x2459F4C VA: 0x2459F4C
	private void <PlayBigUpgradeAnimation>b__124_1() { }

	// RVA: 0x2459F50 Offset: 0x2459F50 VA: 0x2459F50
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2459F58 Offset: 0x2459F58 VA: 0x2459F58
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2459F60 Offset: 0x2459F60 VA: 0x2459F60
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2459F68 Offset: 0x2459F68 VA: 0x2459F68
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayAndWaitingForAnimationOver>d__130 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17804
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
	// RVA: 0x2459F70 Offset: 0x2459F70 VA: 0x2459F70
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2459F9C Offset: 0x2459F9C VA: 0x2459F9C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2459FA0 Offset: 0x2459FA0 VA: 0x2459FA0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x245A138 Offset: 0x245A138 VA: 0x245A138 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x245A140 Offset: 0x245A140 VA: 0x245A140 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x245A180 Offset: 0x245A180 VA: 0x245A180 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayBigUpgradeAnimation>d__124 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17805
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudCSLadderMatchResultController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x245A188 Offset: 0x245A188 VA: 0x245A188
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x245A1B4 Offset: 0x245A1B4 VA: 0x245A1B4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x245A208 Offset: 0x245A208 VA: 0x245A208 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x245A7FC Offset: 0x245A7FC VA: 0x245A7FC
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x245A874 Offset: 0x245A874 VA: 0x245A874 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x245A87C Offset: 0x245A87C VA: 0x245A87C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x245A8BC Offset: 0x245A8BC VA: 0x245A8BC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayLoseStarAnim>d__118 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17806
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LadderMatchStarGroup currentStarGroup; // 0x20
	public UIHudCSLadderMatchResultController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x245A8C4 Offset: 0x245A8C4 VA: 0x245A8C4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x245A8F0 Offset: 0x245A8F0 VA: 0x245A8F0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x245A8F4 Offset: 0x245A8F4 VA: 0x245A8F4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x245AA2C Offset: 0x245AA2C VA: 0x245AA2C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x245AA34 Offset: 0x245AA34 VA: 0x245AA34 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x245AA74 Offset: 0x245AA74 VA: 0x245AA74 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayProtectPointExtraStarAnim>d__119 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17807
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudCSLadderMatchResultController <>4__this; // 0x20
	public Vector3 endPos; // 0x28
	private float <deltaTime>5__2; // 0x34

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x245AA7C Offset: 0x245AA7C VA: 0x245AA7C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x245AAA8 Offset: 0x245AAA8 VA: 0x245AAA8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x245AAAC Offset: 0x245AAAC VA: 0x245AAAC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x245ACF4 Offset: 0x245ACF4 VA: 0x245ACF4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x245ACFC Offset: 0x245ACFC VA: 0x245ACFC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x245AD3C Offset: 0x245AD3C VA: 0x245AD3C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayShieldAnim>d__122 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17808
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudCSLadderMatchResultController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x245AD44 Offset: 0x245AD44 VA: 0x245AD44
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x245AD70 Offset: 0x245AD70 VA: 0x245AD70 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x245AD74 Offset: 0x245AD74 VA: 0x245AD74 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x245AE94 Offset: 0x245AE94 VA: 0x245AE94 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x245AE9C Offset: 0x245AE9C VA: 0x245AE9C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x245AEDC Offset: 0x245AEDC VA: 0x245AEDC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayUpStarAnim>d__117 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17809
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LadderMatchStarGroup currentStarGroup; // 0x20
	public bool needExtraAnim; // 0x28
	public UIHudCSLadderMatchResultController <>4__this; // 0x30
	private LadderMatchStar <starNeedGain>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x245AEE4 Offset: 0x245AEE4 VA: 0x245AEE4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x245AF10 Offset: 0x245AF10 VA: 0x245AF10 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x245AF14 Offset: 0x245AF14 VA: 0x245AF14 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x245B244 Offset: 0x245B244 VA: 0x245B244 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x245B24C Offset: 0x245B24C VA: 0x245B24C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x245B28C Offset: 0x245B28C VA: 0x245B28C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartLadderResultAnimation>d__120 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17810
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudCSLadderMatchResultController <>4__this; // 0x20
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
	// RVA: 0x245B294 Offset: 0x245B294 VA: 0x245B294
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x245B2C0 Offset: 0x245B2C0 VA: 0x245B2C0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x245B2C4 Offset: 0x245B2C4 VA: 0x245B2C4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x245BD6C Offset: 0x245BD6C VA: 0x245BD6C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x245BD74 Offset: 0x245BD74 VA: 0x245BD74 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x245BDB4 Offset: 0x245BDB4 VA: 0x245BDB4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
