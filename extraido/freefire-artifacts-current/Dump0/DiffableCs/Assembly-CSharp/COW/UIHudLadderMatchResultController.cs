// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudLadderMatchResultController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 17842
{

	// Fields
	private UIHudLadderMatchResultView m_View; // 0xF0
	private UIHudAdminAbuseMatchResultBoardController m_AdminAbuseBonusBoard; // 0xF8
	private const int SCORE_ADD_NUM = 1;
	private const float PROGRESS_ANIM_SPEED_1 = 2;
	private const float PROGRESS_ANIM_SPEED_2 = 4;
	private const uint PROGRESS_OFFSET = 30;
	private const int RANK_SCORE_REDUCE_MAX_SCALE = 100;
	private const string ANIMATION_ENTER = "UIHudLadderMatchResult_In";
	private const string ANIMATION_RANK_UP = "UILadderMatchRankUp";
	private const string ANIMATION_RANK_DOWN = "UILadderMatchRankDown";
	private const string ANIMATION_RANK_STAR = "UILadderMatchRankStar";
	private const string ANIMATION_RANK_GREAT_UP_NEXT = "UIHudLadderMatchResult_Hide002";
	private const string ANIMATION_SHIELD = "UIFXShield3";
	private const string ANIMATION_FIRST_REACH = "UILadderMatchRankUpFirstReach";
	private const string ANIMATION_FIRST_REACH_BIG_UPGRADE = "UIHudLadderMatchResult_InFirstReach";
	private const string RATING_RANK_BUBBLE_LABEL_GOLD = "T_52_TSY_NEXT_GOLD_MEDAL_RANKUP";
	private const string RATING_RANK_BUBBLE_LABEL_SILVER = "T_52_TSY_NEXT_SILVER_MEDAL_RANKUP";
	private bool m_WaitSeasonYearData; // 0x100
	private UIBaseController m_SeasonYearMatchResultCtrl; // 0x108
	private int DeltaPoint; // 0x110
	private string DeltaStr; // 0x118
	private int BeforePoint; // 0x120
	private uint BeforeRank; // 0x124
	private uint BeforeRankBRStar; // 0x128
	private float BeforeProgressValue; // 0x12C
	private LadderLevelData BeforeLevelData; // 0x130
	private int AfterPoint; // 0x138
	private uint AfterRank; // 0x13C
	private uint AfterRankBRStar; // 0x140
	private float AfterProgressValue; // 0x144
	private LadderLevelData AfterLevelData; // 0x148
	private Color m_ColorSpecialPoint; // 0x150
	private Color m_ColorTeamIsolationDeduct; // 0x160
	private int TimesUpgrade; // 0x170
	private bool CanCloseFlag; // 0x174
	private UIHudCommonlTipsController m_TokenTipCtrl; // 0x178
	private UIHudMatchResultRatingBoardController m_RatingBoardCtrl; // 0x180
	private bool ShowBigUpgradeAnimation; // 0x188
	private GameObject[] BeforeStar; // 0x190
	private GameObject[] AfterStar; // 0x198
	private uint m_FirstSpecialBonusType; // 0x1A0
	private uint m_SecondSpecialBonusType; // 0x1A4
	private string m_WeaponPowerTipsDesc; // 0x1A8
	private UIModelLadderMatch m_ModelLadderBR; // 0x1B0
	private bool m_NeedShieldAnim; // 0x1B8
	private bool m_IsFirstReach; // 0x1B9
	private UIHudFirstReachLabelController m_FirstReachLabel; // 0x1C0
	private UIHudCrossModeTipController m_CrossModeTipCtrl; // 0x1C8
	private int m_BigUpGradeAnimPanelDepth; // 0x1D0
	private bool m_CanSetFinalStateFlag; // 0x1D4
	private bool m_IsBattlePointsRankUpgrade; // 0x1D5
	private bool m_IsRatingMedalQuickUpgrade; // 0x1D6
	private JAOINJHFCPM m_MatchMode; // 0x1D8
	private GameObject m_NormalFlagUIFX; // 0x1E0
	private GameObject m_HippoCrisisFlagUIFX; // 0x1E8
	private ResourceID m_NormalFlagUIFXRes; // 0x1F0
	private ResourceID m_HippoCrisisFlagUIFXRes; // 0x1F4
	private GameObject m_HippoCrisisFlag; // 0x1F8
	private ResourceID m_HippoCrisisFlagRes; // 0x200
	private VisualInstanceHolder m_TrailEffectHolder; // 0x208
	private GameObject m_TrailEffectObj; // 0x210
	private bool m_CanPlayRatingTrailAnim; // 0x218

	// Methods

	// RVA: 0x246FB00 Offset: 0x246FB00 VA: 0x246FB00
	public static ResourceID GetResourceID() { }

	// RVA: 0x246FBAC Offset: 0x246FBAC VA: 0x246FBAC
	public void SetResultData(MatchIncome incomeData, MatchStats statsData, JAOINJHFCPM matchMode = 2) { }

	// RVA: 0x2474984 Offset: 0x2474984 VA: 0x2474984 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2474E70 Offset: 0x2474E70 VA: 0x2474E70 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2474FB4 Offset: 0x2474FB4 VA: 0x2474FB4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x24750D8 Offset: 0x24750D8 VA: 0x24750D8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x247524C Offset: 0x247524C VA: 0x247524C Slot: 59
	public override int GlassDelay() { }

	// RVA: 0x2474864 Offset: 0x2474864 VA: 0x2474864
	private void SendLog() { }

	// RVA: 0x24752AC Offset: 0x24752AC VA: 0x24752AC
	private void OnClickMask() { }

	// RVA: 0x247551C Offset: 0x247551C VA: 0x247551C
	private void OnWeaponPowerTitleTip() { }

	// RVA: 0x24755F0 Offset: 0x24755F0 VA: 0x24755F0
	private void OnOccupationUpdateTipClick() { }

	// RVA: 0x2473BA0 Offset: 0x2473BA0 VA: 0x2473BA0
	private void InitRankYearChest() { }

	// RVA: 0x247421C Offset: 0x247421C VA: 0x247421C
	private void InitOccupationUpdate() { }

	// RVA: 0x2474544 Offset: 0x2474544 VA: 0x2474544
	private void InitGrandMasterPos() { }

	// RVA: 0x24703F0 Offset: 0x24703F0 VA: 0x24703F0
	private void InitRankInfo(MatchIncome income) { }

	// RVA: 0x2476344 Offset: 0x2476344 VA: 0x2476344
	private void SetRankRelocationUIState() { }

	// RVA: 0x2475934 Offset: 0x2475934 VA: 0x2475934
	private void SetBeforeRankUIView() { }

	// RVA: 0x2476560 Offset: 0x2476560 VA: 0x2476560
	private void SetBeforeRankStarView(uint starNum, bool isPeakRank = false) { }

	// RVA: 0x2475D54 Offset: 0x2475D54 VA: 0x2475D54
	private void SetAfterRankUIView() { }

	// RVA: 0x24769C0 Offset: 0x24769C0 VA: 0x24769C0
	private void SetAfterRankStarView(uint starNum) { }

	// RVA: 0x2475F98 Offset: 0x2475F98 VA: 0x2475F98
	private void SetProcessBarValue() { }

	// RVA: 0x2476260 Offset: 0x2476260 VA: 0x2476260
	private void SetBigUpgradeShowState() { }

	// RVA: 0x247571C Offset: 0x247571C VA: 0x247571C
	private LadderLevelData GetLevelDataByRank(int rank) { }

	// RVA: 0x247585C Offset: 0x247585C VA: 0x247585C
	private uint GetStarNum(int rank, int rankPoint) { }

	// RVA: 0x2476C8C Offset: 0x2476C8C VA: 0x2476C8C
	private int GetMultiScoreRadio(uint[] multiScoreType, int multiScoreRadio, uint scoreType) { }

	// RVA: 0x246FD98 Offset: 0x246FD98 VA: 0x246FD98
	private void SetMatchModeView() { }

	// RVA: 0x2470590 Offset: 0x2470590 VA: 0x2470590
	private void InitScoreInfo(MatchIncome income, MatchStats stats) { }

	// RVA: 0x2474480 Offset: 0x2474480 VA: 0x2474480
	private void SetBRCrossModeTip() { }

	// RVA: 0x2476D50 Offset: 0x2476D50 VA: 0x2476D50
	private void PlayCrossModeAnim() { }

	// RVA: 0x2473758 Offset: 0x2473758 VA: 0x2473758
	private void SetSpecialBonus(MatchIncome income, MatchStats stats) { }

	// RVA: 0x2477128 Offset: 0x2477128 VA: 0x2477128
	private void FillSpecialBounsViewParam(uint bounsType, MatchIncome income, out uint param) { }

	// RVA: 0x2477050 Offset: 0x2477050 VA: 0x2477050
	private void SetSpecialBonusType(uint bounsType) { }

	// RVA: 0x24771E8 Offset: 0x24771E8 VA: 0x24771E8
	private void GenareteFirstReachLabel() { }

	// RVA: 0x2474730 Offset: 0x2474730 VA: 0x2474730
	private void InitAntiHackProtect(MatchIncome income) { }

	// RVA: 0x2473D44 Offset: 0x2473D44 VA: 0x2473D44
	private void InitWeaponPower() { }

	// RVA: 0x2475340 Offset: 0x2475340 VA: 0x2475340
	private void SetToFinalState() { }

	// RVA: 0x24773B8 Offset: 0x24773B8 VA: 0x24773B8
	private void CheckAndPopSeasonYearWindow() { }

	// RVA: 0x24774B0 Offset: 0x24774B0 VA: 0x24774B0
	private void PopSeasonYearWindow(uint seasonYearId) { }

	// RVA: 0x2477618 Offset: 0x2477618 VA: 0x2477618
	public void TestPopSeasonYearWindow(uint seasonYearId) { }

	[IteratorStateMachine]
	// RVA: 0x2477684 Offset: 0x2477684 VA: 0x2477684
	private IEnumerator PlayRatingBoardAnim() { }

	// RVA: 0x2477760 Offset: 0x2477760 VA: 0x2477760
	private void OnTrailEffectLoaded(GameObject obj) { }

	// RVA: 0x247733C Offset: 0x247733C VA: 0x247733C
	private void SetSettlementContentVisible(bool visible) { }

	[IteratorStateMachine]
	// RVA: 0x2477AA0 Offset: 0x2477AA0 VA: 0x2477AA0
	private IEnumerator PlayBigUpgradeAnimation() { }

	[IteratorStateMachine]
	// RVA: 0x2477B7C Offset: 0x2477B7C VA: 0x2477B7C
	private IEnumerator StartLadderResultAnimation() { }

	[IteratorStateMachine]
	// RVA: 0x2477C58 Offset: 0x2477C58 VA: 0x2477C58
	private IEnumerator PlayShieldAnim() { }

	[IteratorStateMachine]
	// RVA: 0x2477D34 Offset: 0x2477D34 VA: 0x2477D34
	private IEnumerator PlayScoreAnimation() { }

	[IteratorStateMachine]
	// RVA: 0x2477E10 Offset: 0x2477E10 VA: 0x2477E10
	private IEnumerator PlayProgressAnimation(UIHudLadderMatchResultController.ProgressInfo info) { }

	[IteratorStateMachine]
	// RVA: 0x2477F2C Offset: 0x2477F2C VA: 0x2477F2C
	private IEnumerator PlayAndWaitingForAnimationOver(Animation animationCom, string animation) { }

	// RVA: 0x2478034 Offset: 0x2478034 VA: 0x2478034 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x24781A4 Offset: 0x24781A4 VA: 0x24781A4 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2478230 Offset: 0x2478230 VA: 0x2478230
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x247830C Offset: 0x247830C VA: 0x247830C
	private void <OnTrailEffectLoaded>b__103_0(TweenPositionArc arc) { }

	[CompilerGenerated]
	// RVA: 0x247845C Offset: 0x247845C VA: 0x247845C
	private void <PlayBigUpgradeAnimation>b__105_0() { }

	[CompilerGenerated]
	// RVA: 0x2478594 Offset: 0x2478594 VA: 0x2478594
	private void <PlayBigUpgradeAnimation>b__105_1() { }

	// RVA: 0x2478598 Offset: 0x2478598 VA: 0x2478598
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x24785A0 Offset: 0x24785A0 VA: 0x24785A0
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x24785A8 Offset: 0x24785A8 VA: 0x24785A8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x24785B0 Offset: 0x24785B0 VA: 0x24785B0
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x24785B8 Offset: 0x24785B8 VA: 0x24785B8
	public int <>iFixBaseProxy_GlassDelay() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct ProgressInfo // TypeDefIndex: 17834
{

	// Fields
	public float CurPercentage; // 0x0
	public float StartProgressValue; // 0x4
	public float EndProgressValue; // 0x8
	public float speedValue; // 0xC
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayAndWaitingForAnimationOver>d__110 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17835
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
	// RVA: 0x2478008 Offset: 0x2478008 VA: 0x2478008
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x24785C0 Offset: 0x24785C0 VA: 0x24785C0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x24785C4 Offset: 0x24785C4 VA: 0x24785C4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2478738 Offset: 0x2478738 VA: 0x2478738 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2478740 Offset: 0x2478740 VA: 0x2478740 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2478780 Offset: 0x2478780 VA: 0x2478780 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayBigUpgradeAnimation>d__105 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17836
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudLadderMatchResultController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2477B50 Offset: 0x2477B50 VA: 0x2477B50
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2478788 Offset: 0x2478788 VA: 0x2478788 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x24787D8 Offset: 0x24787D8 VA: 0x24787D8 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x2478DA0 Offset: 0x2478DA0 VA: 0x2478DA0
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x2478E14 Offset: 0x2478E14 VA: 0x2478E14 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2478E1C Offset: 0x2478E1C VA: 0x2478E1C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2478E5C Offset: 0x2478E5C VA: 0x2478E5C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayProgressAnimation>d__109 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17837
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudLadderMatchResultController.ProgressInfo info; // 0x20
	public UIHudLadderMatchResultController <>4__this; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2477F00 Offset: 0x2477F00 VA: 0x2477F00
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2478E64 Offset: 0x2478E64 VA: 0x2478E64 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2478E68 Offset: 0x2478E68 VA: 0x2478E68 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x24790F8 Offset: 0x24790F8 VA: 0x24790F8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2479100 Offset: 0x2479100 VA: 0x2479100 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2479140 Offset: 0x2479140 VA: 0x2479140 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayRatingBoardAnim>d__102 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17838
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudLadderMatchResultController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2477734 Offset: 0x2477734 VA: 0x2477734
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2479148 Offset: 0x2479148 VA: 0x2479148 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x247914C Offset: 0x247914C VA: 0x247914C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x24794C4 Offset: 0x24794C4 VA: 0x24794C4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x24794CC Offset: 0x24794CC VA: 0x24794CC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x247950C Offset: 0x247950C VA: 0x247950C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayScoreAnimation>d__108 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17839
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudLadderMatchResultController <>4__this; // 0x20
	private int <num>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2477DE4 Offset: 0x2477DE4 VA: 0x2477DE4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2479514 Offset: 0x2479514 VA: 0x2479514 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2479518 Offset: 0x2479518 VA: 0x2479518 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x24796C0 Offset: 0x24796C0 VA: 0x24796C0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x24796C8 Offset: 0x24796C8 VA: 0x24796C8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2479708 Offset: 0x2479708 VA: 0x2479708 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayShieldAnim>d__107 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17840
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudLadderMatchResultController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2477D08 Offset: 0x2477D08 VA: 0x2477D08
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2479710 Offset: 0x2479710 VA: 0x2479710 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2479714 Offset: 0x2479714 VA: 0x2479714 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2479830 Offset: 0x2479830 VA: 0x2479830 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2479838 Offset: 0x2479838 VA: 0x2479838 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2479878 Offset: 0x2479878 VA: 0x2479878 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartLadderResultAnimation>d__106 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17841
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudLadderMatchResultController <>4__this; // 0x20
	private bool <canNotPlayScoreAnimAtFirst>5__2; // 0x28
	private bool <upgrade>5__3; // 0x29
	private int <i>5__4; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2477C2C Offset: 0x2477C2C VA: 0x2477C2C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2479880 Offset: 0x2479880 VA: 0x2479880 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2479884 Offset: 0x2479884 VA: 0x2479884 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x247A38C Offset: 0x247A38C VA: 0x247A38C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x247A394 Offset: 0x247A394 VA: 0x247A394 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x247A3D4 Offset: 0x247A3D4 VA: 0x247A3D4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
