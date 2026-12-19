// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCSLeaderboardController : UIHUDTeamBattleScoreBoardController<UIHudCSLeaderboardItemController> // TypeDefIndex: 16263
{

	// Fields
	private bool m_IsSetSelfTeamInfo; // 0x110
	private bool m_IsSetOppoTeamInfo; // 0x111
	private bool m_InitClanWarShowState; // 0x112
	private uint m_WinStreakScrollDelayCallId; // 0x114
	private int m_WinStreakScrollIndex; // 0x118
	private bool m_ShowTeamRank; // 0x11C
	private bool m_ShowAvgRank; // 0x11D
	private int m_PlayerRankWeight_1; // 0x120
	private int m_PlayerRankWeight_2; // 0x124
	private int m_PlayerRankWeight_3; // 0x128
	private int m_PlayerRankWeight_4; // 0x12C
	private List<int> m_LeftRanks; // 0x130
	private List<int> m_RightRanks; // 0x138
	private const string MAX_RANK_TIP = "T_42_TSY_TEAMRANKMAX";
	private const string AVG_RANK_TIP = "T_42_TSY_TEAMRANKWAVG";
	private Vector3 m_LeftOffset; // 0x140
	private Vector3 m_RightOffset; // 0x14C
	private UIDetailTipsInGameController m_TipCtrl; // 0x158

	// Methods

	// RVA: 0x1CB9358 Offset: 0x1CB9358 VA: 0x1CB9358
	public static ResourceID GetResourceID() { }

	// RVA: 0x1CB93FC Offset: 0x1CB93FC VA: 0x1CB93FC
	public static bool KillCamDontDestroy() { }

	// RVA: 0x1CB9440 Offset: 0x1CB9440 VA: 0x1CB9440 Slot: 11
	public override bool KillCamRecyleDontDestroy() { }

	// RVA: 0x1CB9498 Offset: 0x1CB9498 VA: 0x1CB9498 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1CB951C Offset: 0x1CB951C VA: 0x1CB951C Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x1CBA7A0 Offset: 0x1CBA7A0 VA: 0x1CBA7A0
	private void RefreshCSPeakInfo() { }

	// RVA: 0x1CBA930 Offset: 0x1CBA930 VA: 0x1CBA930 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1CB9E54 Offset: 0x1CB9E54 VA: 0x1CB9E54
	protected void RefreshClanInfoInTeamboard() { }

	// RVA: 0x1CBABA4 Offset: 0x1CBABA4 VA: 0x1CBABA4 Slot: 56
	protected override void SetInfoType() { }

	// RVA: 0x1CBADF0 Offset: 0x1CBADF0 VA: 0x1CBADF0 Slot: 58
	public override void RegisterUIEvent() { }

	// RVA: 0x1CBB214 Offset: 0x1CBB214 VA: 0x1CBB214 Slot: 59
	public override void UnRegisterUIEvent() { }

	// RVA: 0x1CBB638 Offset: 0x1CBB638 VA: 0x1CBB638
	private void OnPlayerJoin(uint playerID) { }

	// RVA: 0x1CBBA68 Offset: 0x1CBBA68 VA: 0x1CBBA68 Slot: 62
	protected override bool IsTeamOnLeft(HMGPJFPFGNN pId) { }

	// RVA: 0x1CBBCD8 Offset: 0x1CBBCD8 VA: 0x1CBBCD8 Slot: 64
	protected override int SortPlayerData(Transform item2, Transform item1) { }

	// RVA: 0x1CBC060 Offset: 0x1CBC060 VA: 0x1CBC060
	private void Sort(HMGPJFPFGNN pId) { }

	// RVA: 0x1CBC160 Offset: 0x1CBC160 VA: 0x1CBC160 Slot: 69
	protected override void OnKillCountChanged(uint playerID, int value) { }

	// RVA: 0x1CBC278 Offset: 0x1CBC278 VA: 0x1CBC278 Slot: 70
	protected override void OnDeadCountChanged(uint playerID, int value) { }

	// RVA: 0x1CBC390 Offset: 0x1CBC390 VA: 0x1CBC390 Slot: 71
	protected override void OnTotalDamageChanged(uint playerID, int value) { }

	// RVA: 0x1CBC4A8 Offset: 0x1CBC4A8 VA: 0x1CBC4A8
	private void OnCSNewPhaseStarted(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x1CBC598 Offset: 0x1CBC598 VA: 0x1CBC598
	private void OnToggleRoundInfo() { }

	// RVA: 0x1CBC64C Offset: 0x1CBC64C VA: 0x1CBC64C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1CBCC60 Offset: 0x1CBCC60 VA: 0x1CBCC60
	private void OnTeamScoreChange(uint playerId, int score) { }

	// RVA: 0x1CBCC04 Offset: 0x1CBCC04 VA: 0x1CBCC04
	private void EndWinStreakScroll() { }

	// RVA: 0x1CBC8FC Offset: 0x1CBC8FC VA: 0x1CBC8FC
	private void BeginWinStreakScroll() { }

	// RVA: 0x1CBAA20 Offset: 0x1CBAA20 VA: 0x1CBAA20
	private void DoStreakScroll(bool needScrollStreakIcon) { }

	// RVA: 0x1CBD08C Offset: 0x1CBD08C VA: 0x1CBD08C
	private void StreakScroll() { }

	// RVA: 0x1CBD320 Offset: 0x1CBD320 VA: 0x1CBD320 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x1CBD3B0 Offset: 0x1CBD3B0 VA: 0x1CBD3B0 Slot: 61
	public override void OnAddPlayer(GEvent param) { }

	// RVA: 0x1CBDBE4 Offset: 0x1CBDBE4 VA: 0x1CBDBE4
	private void SetTeamCSPeakPoints(List<UIHudCSLeaderboardItemController> items, UILabel label, UISprite sprite) { }

	// RVA: 0x1CBD5C4 Offset: 0x1CBD5C4 VA: 0x1CBD5C4
	private void RefreshTeamRank(GEvent param) { }

	// RVA: 0x1CBE7C4 Offset: 0x1CBE7C4 VA: 0x1CBE7C4
	private int GetAverageRank(List<int> ranks) { }

	// RVA: 0x1CBE4B0 Offset: 0x1CBE4B0 VA: 0x1CBE4B0
	private bool SetIcon(List<int> ranks, UISprite sprite) { }

	// RVA: 0x1CBE974 Offset: 0x1CBE974 VA: 0x1CBE974
	public int SortDescending(int x, int y) { }

	// RVA: 0x1CBE9E8 Offset: 0x1CBE9E8 VA: 0x1CBE9E8
	private void PressTeamRankBtnTip_Left(GameObject go, bool state) { }

	// RVA: 0x1CBEDBC Offset: 0x1CBEDBC VA: 0x1CBEDBC
	private void PressTeamRankBtnTip_Right(GameObject go, bool state) { }

	// RVA: 0x1CBF190 Offset: 0x1CBF190 VA: 0x1CBF190
	public void .ctor() { }

	// RVA: 0x1CBF27C Offset: 0x1CBF27C VA: 0x1CBF27C
	public bool <>iFixBaseProxy_KillCamRecyleDontDestroy() { }

	// RVA: 0x1CBF284 Offset: 0x1CBF284 VA: 0x1CBF284
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1CBF308 Offset: 0x1CBF308 VA: 0x1CBF308
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x1CBF30C Offset: 0x1CBF30C VA: 0x1CBF30C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1CBF310 Offset: 0x1CBF310 VA: 0x1CBF310
	public void <>iFixBaseProxy_SetInfoType() { }

	// RVA: 0x1CBF314 Offset: 0x1CBF314 VA: 0x1CBF314
	public void <>iFixBaseProxy_RegisterUIEvent() { }

	// RVA: 0x1CBF318 Offset: 0x1CBF318 VA: 0x1CBF318
	public void <>iFixBaseProxy_UnRegisterUIEvent() { }

	// RVA: 0x1CBF31C Offset: 0x1CBF31C VA: 0x1CBF31C
	public bool <>iFixBaseProxy_IsTeamOnLeft(HMGPJFPFGNN P0) { }

	// RVA: 0x1CBF34C Offset: 0x1CBF34C VA: 0x1CBF34C
	public int <>iFixBaseProxy_SortPlayerData(Transform P0, Transform P1) { }

	// RVA: 0x1CBF350 Offset: 0x1CBF350 VA: 0x1CBF350
	public void <>iFixBaseProxy_OnKillCountChanged(uint P0, int P1) { }

	// RVA: 0x1CBF354 Offset: 0x1CBF354 VA: 0x1CBF354
	public void <>iFixBaseProxy_OnDeadCountChanged(uint P0, int P1) { }

	// RVA: 0x1CBF358 Offset: 0x1CBF358 VA: 0x1CBF358
	public void <>iFixBaseProxy_OnTotalDamageChanged(uint P0, int P1) { }

	// RVA: 0x1CBF35C Offset: 0x1CBF35C VA: 0x1CBF35C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x1CBF360 Offset: 0x1CBF360 VA: 0x1CBF360
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x1CBF364 Offset: 0x1CBF364 VA: 0x1CBF364
	public void <>iFixBaseProxy_OnAddPlayer(GEvent P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16261
{

	// Fields
	public static readonly UIHudCSLeaderboardController.<>c <>9; // 0x0
	public static Comparison<int> <>9__46_1; // 0x8

	// Methods

	// RVA: 0x1CBF368 Offset: 0x1CBF368 VA: 0x1CBF368
	private static void .cctor() { }

	// RVA: 0x1CBF3CC Offset: 0x1CBF3CC VA: 0x1CBF3CC
	public void .ctor() { }

	// RVA: 0x1CBF3D4 Offset: 0x1CBF3D4 VA: 0x1CBF3D4
	internal int <SetTeamCSPeakPoints>b__46_1(int a, int b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass46_0 // TypeDefIndex: 16262
{

	// Fields
	public int validItemCount; // 0x10

	// Methods

	// RVA: 0x1CBE468 Offset: 0x1CBE468 VA: 0x1CBE468
	public void .ctor() { }

	// RVA: 0x1CBF3FC Offset: 0x1CBF3FC VA: 0x1CBF3FC
	internal bool <SetTeamCSPeakPoints>b__0(CSPeakPreTeamPointDesc x) { }
}
