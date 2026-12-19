// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudLadderMatchResult_2027Controller : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 17852
{

	// Fields
	private UIHudLadderMatchResult_2027View m_View; // 0xF0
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
	private SeasonYearScoreProgress m_SeasonYearScoreProgress; // 0x110
	private int DeltaPoint; // 0x118
	private string DeltaStr; // 0x120
	private int BeforePoint; // 0x128
	private uint BeforeRank; // 0x12C
	private uint BeforeRankBRStar; // 0x130
	private float BeforeProgressValue; // 0x134
	private LadderLevelData BeforeLevelData; // 0x138
	private int AfterPoint; // 0x140
	private uint AfterRank; // 0x144
	private uint AfterRankBRStar; // 0x148
	private float AfterProgressValue; // 0x14C
	private LadderLevelData AfterLevelData; // 0x150
	private Color m_ColorSpecialPoint; // 0x158
	private Color m_ColorTeamIsolationDeduct; // 0x168
	private int TimesUpgrade; // 0x178
	private bool CanCloseFlag; // 0x17C
	private UIHudCommonlTipsController m_TokenTipCtrl; // 0x180
	private UIHudMatchResultRatingBoardController m_RatingBoardCtrl; // 0x188
	private bool ShowBigUpgradeAnimation; // 0x190
	private GameObject[] BeforeStar; // 0x198
	private GameObject[] AfterStar; // 0x1A0
	private uint m_FirstSpecialBonusType; // 0x1A8
	private uint m_SecondSpecialBonusType; // 0x1AC
	private string m_WeaponPowerTipsDesc; // 0x1B0
	private UIModelLadderMatch m_ModelLadderBR; // 0x1B8
	private bool m_NeedShieldAnim; // 0x1C0
	private bool m_IsFirstReach; // 0x1C1
	private UIHudFirstReachLabel_2027Controller m_FirstReachLabel; // 0x1C8
	private UIHudCrossModeTipController m_CrossModeTipCtrl; // 0x1D0
	private int m_BigUpGradeAnimPanelDepth; // 0x1D8
	private bool m_CanSetFinalStateFlag; // 0x1DC
	private bool m_IsBattlePointsRankUpgrade; // 0x1DD
	private bool m_IsRatingMedalQuickUpgrade; // 0x1DE
	private JAOINJHFCPM m_MatchMode; // 0x1E0
	private UIHudLadderMatchSeasonCertificationItemController m_SeasonCertItemCtrl; // 0x1E8
	private Transform m_SeasonCertLargeParent; // 0x1F0
	private UIHudLadderMatchSeasonCertificationController m_SeasonCertLargeCtrl; // 0x1F8
	private bool m_IsSeasonCertBtnHidden; // 0x200
	private GameObject m_BgContentGlowUIFX; // 0x208
	private GameObject m_MedalBgUIFX; // 0x210
	private ResourceID m_MedalBgUIFXRes; // 0x218
	private VisualInstanceHolder m_TrailEffectHolder; // 0x220
	private GameObject m_TrailEffectObj; // 0x228
	private bool m_CanPlayRatingTrailAnim; // 0x230

	// Methods

	// RVA: 0x247A6B4 Offset: 0x247A6B4 VA: 0x247A6B4
	public static ResourceID GetResourceID() { }

	// RVA: 0x247A768 Offset: 0x247A768 VA: 0x247A768
	public void SetResultData(MatchIncome incomeData, MatchStats statsData) { }

	// RVA: 0x247EEC4 Offset: 0x247EEC4 VA: 0x247EEC4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x247F344 Offset: 0x247F344 VA: 0x247F344 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x247F42C Offset: 0x247F42C VA: 0x247F42C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x247F550 Offset: 0x247F550 VA: 0x247F550 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x247F6C4 Offset: 0x247F6C4 VA: 0x247F6C4 Slot: 59
	public override int GlassDelay() { }

	// RVA: 0x247ACFC Offset: 0x247ACFC VA: 0x247ACFC
	private void InitResultPageBG() { }

	// RVA: 0x247F724 Offset: 0x247F724 VA: 0x247F724
	private void RefreshMedalBgUIFX() { }

	// RVA: 0x247F9DC Offset: 0x247F9DC VA: 0x247F9DC
	private void OnAnimEvt(string animEvtName) { }

	// RVA: 0x247EAD8 Offset: 0x247EAD8 VA: 0x247EAD8
	private void InitBgGlowUIFX() { }

	// RVA: 0x247EDA4 Offset: 0x247EDA4 VA: 0x247EDA4
	private void SendLog() { }

	// RVA: 0x247FC64 Offset: 0x247FC64 VA: 0x247FC64
	private void OnClickMask() { }

	// RVA: 0x247DCA0 Offset: 0x247DCA0 VA: 0x247DCA0
	private void InitRankYearChest() { }

	// RVA: 0x247FED4 Offset: 0x247FED4 VA: 0x247FED4
	private void InitOccupationUpdate() { }

	// RVA: 0x247E8EC Offset: 0x247E8EC VA: 0x247E8EC
	private void InitGrandMasterPos() { }

	// RVA: 0x247AB5C Offset: 0x247AB5C VA: 0x247AB5C
	private void InitRankInfo(MatchIncome income) { }

	// RVA: 0x2480AF0 Offset: 0x2480AF0 VA: 0x2480AF0
	private void SetRankRelocationUIState() { }

	// RVA: 0x24802E0 Offset: 0x24802E0 VA: 0x24802E0
	private void SetBeforeRankUIView() { }

	// RVA: 0x2480D0C Offset: 0x2480D0C VA: 0x2480D0C
	private void SetBeforeRankStarView(uint starNum, bool isPeakRank = false) { }

	// RVA: 0x248061C Offset: 0x248061C VA: 0x248061C
	private void SetAfterRankUIView() { }

	// RVA: 0x2480FE4 Offset: 0x2480FE4 VA: 0x2480FE4
	private void SetAfterRankStarView(uint starNum) { }

	// RVA: 0x24807A8 Offset: 0x24807A8 VA: 0x24807A8
	private void SetProcessBarValue() { }

	// RVA: 0x2480A38 Offset: 0x2480A38 VA: 0x2480A38
	private void SetBigUpgradeShowState() { }

	// RVA: 0x2480138 Offset: 0x2480138 VA: 0x2480138
	private LadderLevelData GetLevelDataByRank(int rank) { }

	// RVA: 0x2480208 Offset: 0x2480208 VA: 0x2480208
	private uint GetStarNum(int rank, int rankPoint) { }

	// RVA: 0x24812B0 Offset: 0x24812B0 VA: 0x24812B0
	private int GetMultiScoreRadio(uint[] multiScoreType, int multiScoreRadio, uint scoreType) { }

	// RVA: 0x247A9DC Offset: 0x247A9DC VA: 0x247A9DC
	private void SetMatchModeView() { }

	// RVA: 0x247AE1C Offset: 0x247AE1C VA: 0x247AE1C
	private void InitScoreInfo(MatchIncome income, MatchStats stats) { }

	// RVA: 0x247E5B8 Offset: 0x247E5B8 VA: 0x247E5B8
	private void SetBRCrossModeTip() { }

	// RVA: 0x2481374 Offset: 0x2481374 VA: 0x2481374
	private void PlayCrossModeAnim() { }

	// RVA: 0x247D81C Offset: 0x247D81C VA: 0x247D81C
	private void SetSpecialBonus(MatchIncome income, MatchStats stats) { }

	// RVA: 0x248174C Offset: 0x248174C VA: 0x248174C
	private void FillSpecialBounsViewParam(uint bounsType, MatchIncome income, out uint param) { }

	// RVA: 0x2481674 Offset: 0x2481674 VA: 0x2481674
	private void SetSpecialBonusType(uint bounsType) { }

	// RVA: 0x248180C Offset: 0x248180C VA: 0x248180C
	private void GenareteFirstReachLabel() { }

	// RVA: 0x247EC70 Offset: 0x247EC70 VA: 0x247EC70
	private void InitAntiHackProtect(MatchIncome income) { }

	// RVA: 0x247E31C Offset: 0x247E31C VA: 0x247E31C
	private void InitSeasonCertification() { }

	// RVA: 0x247FA9C Offset: 0x247FA9C VA: 0x247FA9C
	private void OpenSeasonCertificationLarge() { }

	// RVA: 0x2481960 Offset: 0x2481960 VA: 0x2481960
	private void SetSeasonCertificationBtnHidden(bool hidden) { }

	// RVA: 0x247DE44 Offset: 0x247DE44 VA: 0x247DE44
	private void InitWeaponPower() { }

	// RVA: 0x247FCF8 Offset: 0x247FCF8 VA: 0x247FCF8
	private void SetToFinalState() { }

	// RVA: 0x2481AB8 Offset: 0x2481AB8 VA: 0x2481AB8
	private void CheckAndPopSeasonYearWindow() { }

	// RVA: 0x2481BB0 Offset: 0x2481BB0 VA: 0x2481BB0
	private void PopSeasonYearWindow(uint seasonYearId) { }

	// RVA: 0x247E67C Offset: 0x247E67C VA: 0x247E67C
	private void FitScrollViewHeightToContent(UIScrollView scrollView, UITable contentTable) { }

	// RVA: 0x2481D18 Offset: 0x2481D18 VA: 0x2481D18
	public void TestPopSeasonYearWindow(uint seasonYearId) { }

	[IteratorStateMachine]
	// RVA: 0x2481D84 Offset: 0x2481D84 VA: 0x2481D84
	private IEnumerator PlayRatingBoardAnim() { }

	// RVA: 0x2481E38 Offset: 0x2481E38 VA: 0x2481E38
	private void OnTrailEffectLoaded(GameObject obj) { }

	[IteratorStateMachine]
	// RVA: 0x2482178 Offset: 0x2482178 VA: 0x2482178
	private IEnumerator PlayBigUpgradeAnimation() { }

	[IteratorStateMachine]
	// RVA: 0x248222C Offset: 0x248222C VA: 0x248222C
	private IEnumerator StartLadderResultAnimation() { }

	[IteratorStateMachine]
	// RVA: 0x24822E0 Offset: 0x24822E0 VA: 0x24822E0
	private IEnumerator PlayShieldAnim() { }

	[IteratorStateMachine]
	// RVA: 0x2482394 Offset: 0x2482394 VA: 0x2482394
	private IEnumerator PlayScoreAnimation() { }

	[IteratorStateMachine]
	// RVA: 0x2482448 Offset: 0x2482448 VA: 0x2482448
	private IEnumerator PlayProgressAnimation(UIHudLadderMatchResult_2027Controller.ProgressInfo info) { }

	[IteratorStateMachine]
	// RVA: 0x248253C Offset: 0x248253C VA: 0x248253C
	private IEnumerator PlayAndWaitingForAnimationOver(Animation animationCom, string animation) { }

	// RVA: 0x248261C Offset: 0x248261C VA: 0x248261C Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x248278C Offset: 0x248278C VA: 0x248278C Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2482818 Offset: 0x2482818 VA: 0x2482818
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x24828E4 Offset: 0x24828E4 VA: 0x24828E4
	private void <OnTrailEffectLoaded>b__111_0(TweenPositionArc arc) { }

	[CompilerGenerated]
	// RVA: 0x2482A34 Offset: 0x2482A34 VA: 0x2482A34
	private void <PlayBigUpgradeAnimation>b__112_0() { }

	[CompilerGenerated]
	// RVA: 0x2482B60 Offset: 0x2482B60 VA: 0x2482B60
	private void <PlayBigUpgradeAnimation>b__112_1() { }

	// RVA: 0x2482B64 Offset: 0x2482B64 VA: 0x2482B64
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2482B6C Offset: 0x2482B6C VA: 0x2482B6C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2482B74 Offset: 0x2482B74 VA: 0x2482B74
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2482B7C Offset: 0x2482B7C VA: 0x2482B7C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2482B84 Offset: 0x2482B84 VA: 0x2482B84
	public int <>iFixBaseProxy_GlassDelay() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct ProgressInfo // TypeDefIndex: 17844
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
private sealed class <PlayAndWaitingForAnimationOver>d__117 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17845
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
	// RVA: 0x249AAE0 Offset: 0x249AAE0 VA: 0x249AAE0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x249AB0C Offset: 0x249AB0C VA: 0x249AB0C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x249AB10 Offset: 0x249AB10 VA: 0x249AB10 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x249AC84 Offset: 0x249AC84 VA: 0x249AC84 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x249AC8C Offset: 0x249AC8C VA: 0x249AC8C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x249ACCC Offset: 0x249ACCC VA: 0x249ACCC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayBigUpgradeAnimation>d__112 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17846
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudLadderMatchResult_2027Controller <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x249ACD4 Offset: 0x249ACD4 VA: 0x249ACD4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x249AD00 Offset: 0x249AD00 VA: 0x249AD00 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x249AD04 Offset: 0x249AD04 VA: 0x249AD04 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x249B130 Offset: 0x249B130 VA: 0x249B130 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x249B138 Offset: 0x249B138 VA: 0x249B138 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x249B178 Offset: 0x249B178 VA: 0x249B178 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayProgressAnimation>d__116 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17847
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudLadderMatchResult_2027Controller.ProgressInfo info; // 0x20
	public UIHudLadderMatchResult_2027Controller <>4__this; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x249B180 Offset: 0x249B180 VA: 0x249B180
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x249B1AC Offset: 0x249B1AC VA: 0x249B1AC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x249B1B0 Offset: 0x249B1B0 VA: 0x249B1B0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x249B440 Offset: 0x249B440 VA: 0x249B440 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x249B448 Offset: 0x249B448 VA: 0x249B448 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x249B488 Offset: 0x249B488 VA: 0x249B488 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayRatingBoardAnim>d__110 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17848
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudLadderMatchResult_2027Controller <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x249B490 Offset: 0x249B490 VA: 0x249B490
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x249B4BC Offset: 0x249B4BC VA: 0x249B4BC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x249B4C0 Offset: 0x249B4C0 VA: 0x249B4C0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x249B838 Offset: 0x249B838 VA: 0x249B838 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x249B840 Offset: 0x249B840 VA: 0x249B840 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x249B880 Offset: 0x249B880 VA: 0x249B880 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayScoreAnimation>d__115 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17849
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudLadderMatchResult_2027Controller <>4__this; // 0x20
	private int <num>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x249B888 Offset: 0x249B888 VA: 0x249B888
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x249B8B4 Offset: 0x249B8B4 VA: 0x249B8B4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x249B8B8 Offset: 0x249B8B8 VA: 0x249B8B8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x249BA60 Offset: 0x249BA60 VA: 0x249BA60 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x249BA68 Offset: 0x249BA68 VA: 0x249BA68 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x249BAA8 Offset: 0x249BAA8 VA: 0x249BAA8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayShieldAnim>d__114 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17850
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudLadderMatchResult_2027Controller <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x249BAB0 Offset: 0x249BAB0 VA: 0x249BAB0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x249BADC Offset: 0x249BADC VA: 0x249BADC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x249BAE0 Offset: 0x249BAE0 VA: 0x249BAE0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x249BC00 Offset: 0x249BC00 VA: 0x249BC00 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x249BC08 Offset: 0x249BC08 VA: 0x249BC08 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x249BC48 Offset: 0x249BC48 VA: 0x249BC48 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartLadderResultAnimation>d__113 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17851
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudLadderMatchResult_2027Controller <>4__this; // 0x20
	private bool <canNotPlayScoreAnimAtFirst>5__2; // 0x28
	private bool <upgrade>5__3; // 0x29
	private int <i>5__4; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x249BC50 Offset: 0x249BC50 VA: 0x249BC50
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x249BC7C Offset: 0x249BC7C VA: 0x249BC7C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x249BC80 Offset: 0x249BC80 VA: 0x249BC80 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x249C804 Offset: 0x249C804 VA: 0x249C804 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x249C80C Offset: 0x249C80C VA: 0x249C80C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x249C84C Offset: 0x249C84C VA: 0x249C84C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
