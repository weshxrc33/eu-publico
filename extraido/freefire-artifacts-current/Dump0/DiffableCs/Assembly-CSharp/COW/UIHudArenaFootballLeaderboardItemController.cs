// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudArenaFootballLeaderboardItemController : UIHUDTeamBattleScoreBoardItemController // TypeDefIndex: 16714
{

	// Fields
	private LeaderboardData m_Data; // 0x188

	// Properties
	public LeaderboardData DataInfo { get; }

	// Methods

	// RVA: 0x1F03818 Offset: 0x1F03818 VA: 0x1F03818
	public LeaderboardData get_DataInfo() { }

	// RVA: 0x1F042D4 Offset: 0x1F042D4 VA: 0x1F042D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F043E8 Offset: 0x1F043E8 VA: 0x1F043E8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F04494 Offset: 0x1F04494 VA: 0x1F04494 Slot: 62
	protected override void OnFootballScoreChange(int goal) { }

	// RVA: 0x1F04504 Offset: 0x1F04504 VA: 0x1F04504 Slot: 63
	protected override void OnFootballAssistChange(int assist) { }

	// RVA: 0x1F04574 Offset: 0x1F04574 VA: 0x1F04574
	private void PlayerSkillChanged(uint id) { }

	// RVA: 0x1F04724 Offset: 0x1F04724 VA: 0x1F04724
	public void .ctor() { }

	// RVA: 0x1F0472C Offset: 0x1F0472C VA: 0x1F0472C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F04734 Offset: 0x1F04734 VA: 0x1F04734
	public void <>iFixBaseProxy_OnFootballScoreChange(int P0) { }

	// RVA: 0x1F0473C Offset: 0x1F0473C VA: 0x1F0473C
	public void <>iFixBaseProxy_OnFootballAssistChange(int P0) { }
}
