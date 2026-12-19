// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudBombMatchResultController : UIHudTeamBattleMatchResultController // TypeDefIndex: 17756
{

	// Methods

	// RVA: 0x2433048 Offset: 0x2433048 VA: 0x2433048
	public static ResourceID GetResourceID() { }

	// RVA: 0x24330F4 Offset: 0x24330F4 VA: 0x24330F4 Slot: 122
	protected override int[] GetInfoTypes() { }

	// RVA: 0x24331FC Offset: 0x24331FC VA: 0x24331FC Slot: 119
	protected override int SortPlayerData(PlayerData player1, PlayerData player2) { }

	// RVA: 0x2433308 Offset: 0x2433308 VA: 0x2433308 Slot: 120
	protected override int SortTeammateData(TeammateStats player1, TeammateStats player2) { }

	// RVA: 0x2433458 Offset: 0x2433458 VA: 0x2433458
	public static int SortBombTeammateData(TeammateStats player1, TeammateStats player2) { }

	// RVA: 0x2433540 Offset: 0x2433540 VA: 0x2433540 Slot: 130
	protected override List<PlayerData> CreateShowAvatarPlayerData() { }

	// RVA: 0x2433B30 Offset: 0x2433B30 VA: 0x2433B30 Slot: 133
	protected override bool CheckIsWinTeamPlayerForSpectator(HMGPJFPFGNN playerID) { }

	// RVA: 0x2433DC0 Offset: 0x2433DC0 VA: 0x2433DC0
	public void .ctor() { }

	// RVA: 0x2433DC8 Offset: 0x2433DC8 VA: 0x2433DC8
	public int[] <>iFixBaseProxy_GetInfoTypes() { }

	// RVA: 0x2433DD0 Offset: 0x2433DD0 VA: 0x2433DD0
	public int <>iFixBaseProxy_SortPlayerData(PlayerData P0, PlayerData P1) { }

	// RVA: 0x2433DD8 Offset: 0x2433DD8 VA: 0x2433DD8
	public int <>iFixBaseProxy_SortTeammateData(TeammateStats P0, TeammateStats P1) { }

	// RVA: 0x2433DE0 Offset: 0x2433DE0 VA: 0x2433DE0
	public List<PlayerData> <>iFixBaseProxy_CreateShowAvatarPlayerData() { }

	// RVA: 0x2433DE8 Offset: 0x2433DE8 VA: 0x2433DE8
	public bool <>iFixBaseProxy_CheckIsWinTeamPlayerForSpectator(HMGPJFPFGNN P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass6_0 // TypeDefIndex: 17755
{

	// Fields
	public HMGPJFPFGNN playerID; // 0x10

	// Methods

	// RVA: 0x2433DB8 Offset: 0x2433DB8 VA: 0x2433DB8
	public void .ctor() { }

	// RVA: 0x2433E1C Offset: 0x2433E1C VA: 0x2433E1C
	internal bool <CheckIsWinTeamPlayerForSpectator>b__0(TeamData t) { }
}
