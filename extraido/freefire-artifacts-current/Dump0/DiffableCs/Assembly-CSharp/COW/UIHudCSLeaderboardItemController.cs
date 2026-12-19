// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCSLeaderboardItemController : UIHUDTeamBattleScoreBoardItemController // TypeDefIndex: 16264
{

	// Fields
	private LeaderboardData m_Data; // 0x188
	private float m_ScrollSize; // 0x190

	// Properties
	public LeaderboardData DataInfo { get; }

	// Methods

	// RVA: 0x1CBC008 Offset: 0x1CBC008 VA: 0x1CBC008
	public LeaderboardData get_DataInfo() { }

	// RVA: 0x1CBF420 Offset: 0x1CBF420 VA: 0x1CBF420
	public static bool KillCamDontDestroy() { }

	// RVA: 0x1CBF464 Offset: 0x1CBF464 VA: 0x1CBF464 Slot: 11
	public override bool KillCamRecyleDontDestroy() { }

	// RVA: 0x1CBF4BC Offset: 0x1CBF4BC VA: 0x1CBF4BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1CBF518 Offset: 0x1CBF518 VA: 0x1CBF518 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x1CBD014 Offset: 0x1CBD014 VA: 0x1CBD014
	public void RepositionPanelSkillRoot() { }

	// RVA: 0x1CBF658 Offset: 0x1CBF658 VA: 0x1CBF658 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1CBF6CC Offset: 0x1CBF6CC VA: 0x1CBF6CC Slot: 56
	protected override void OnInitData(Player player) { }

	// RVA: 0x1CC01BC Offset: 0x1CC01BC VA: 0x1CC01BC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1CC0260 Offset: 0x1CC0260 VA: 0x1CC0260 Slot: 59
	protected override void OnKillChange(int kill) { }

	// RVA: 0x1CC02D8 Offset: 0x1CC02D8 VA: 0x1CC02D8 Slot: 60
	protected override void OnDeadChange(int dead) { }

	// RVA: 0x1CC0350 Offset: 0x1CC0350 VA: 0x1CC0350 Slot: 61
	protected override void OnDamageChange(uint damage) { }

	// RVA: 0x1CBF880 Offset: 0x1CBF880 VA: 0x1CBF880
	public void SetRankInfo(int rankLevel, int peakRankPos, int rankPoint) { }

	// RVA: 0x1CC050C Offset: 0x1CC050C VA: 0x1CC050C
	private bool IsTeamOnLeft(HMGPJFPFGNN pId) { }

	// RVA: 0x1CC07C8 Offset: 0x1CC07C8 VA: 0x1CC07C8
	private bool IsLocalTeam(HMGPJFPFGNN pId) { }

	// RVA: 0x1CBFDF0 Offset: 0x1CBFDF0 VA: 0x1CBFDF0
	private void SetWinStreak(uint winStreak) { }

	// RVA: 0x1CC03C8 Offset: 0x1CC03C8 VA: 0x1CC03C8
	private void RefreshRankIcon(ResourceID resId) { }

	// RVA: 0x1CBCE04 Offset: 0x1CBCE04 VA: 0x1CBCE04
	public bool BothShowRankAndWinStreak() { }

	// RVA: 0x1CBD28C Offset: 0x1CBD28C VA: 0x1CBD28C
	public void StreakScroll(int winStreakScrollIndex) { }

	// RVA: 0x1CC0A40 Offset: 0x1CC0A40 VA: 0x1CC0A40
	private void ScrollFinish() { }

	// RVA: 0x1CC0B70 Offset: 0x1CC0B70 VA: 0x1CC0B70
	private void ResetScrollView() { }

	// RVA: 0x1CBCEC8 Offset: 0x1CBCEC8 VA: 0x1CBCEC8
	public void ResetScrollItemPos() { }

	// RVA: 0x1CC0C8C Offset: 0x1CC0C8C VA: 0x1CC0C8C
	public void .ctor() { }

	// RVA: 0x1CC0C94 Offset: 0x1CC0C94 VA: 0x1CC0C94
	public bool <>iFixBaseProxy_KillCamRecyleDontDestroy() { }

	// RVA: 0x1CC0C9C Offset: 0x1CC0C9C VA: 0x1CC0C9C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1CC0CA4 Offset: 0x1CC0CA4 VA: 0x1CC0CA4
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x1CC0CAC Offset: 0x1CC0CAC VA: 0x1CC0CAC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1CC0CB4 Offset: 0x1CC0CB4 VA: 0x1CC0CB4
	public void <>iFixBaseProxy_OnInitData(Player P0) { }

	// RVA: 0x1CC0CBC Offset: 0x1CC0CBC VA: 0x1CC0CBC
	public void <>iFixBaseProxy_OnKillChange(int P0) { }

	// RVA: 0x1CC0CC4 Offset: 0x1CC0CC4 VA: 0x1CC0CC4
	public void <>iFixBaseProxy_OnDeadChange(int P0) { }

	// RVA: 0x1CC0CCC Offset: 0x1CC0CCC VA: 0x1CC0CCC
	public void <>iFixBaseProxy_OnDamageChange(uint P0) { }
}
