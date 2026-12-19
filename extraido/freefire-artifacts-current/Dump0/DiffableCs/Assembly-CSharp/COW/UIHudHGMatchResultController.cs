// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudHGMatchResultController : UIHudNormalMatchResultController // TypeDefIndex: 17022
{

	// Methods

	// RVA: 0x205612C Offset: 0x205612C VA: 0x205612C
	public static ResourceID GetResourceID() { }

	// RVA: 0x20561D8 Offset: 0x20561D8 VA: 0x20561D8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20562E8 Offset: 0x20562E8 VA: 0x20562E8 Slot: 122
	protected override int[] GetInfoTypes() { }

	// RVA: 0x20563A0 Offset: 0x20563A0 VA: 0x20563A0 Slot: 101
	protected override uint GetKillCount(TeammateStats stats) { }

	// RVA: 0x205640C Offset: 0x205640C VA: 0x205640C Slot: 102
	protected override uint GetDamage(TeammateStats stats) { }

	// RVA: 0x2056478 Offset: 0x2056478 VA: 0x2056478 Slot: 117
	protected override void SetResultDescTextByRank(MatchStats stats) { }

	// RVA: 0x2056A40 Offset: 0x2056A40 VA: 0x2056A40
	private void ShowNewRecordNode() { }

	// RVA: 0x2056B18 Offset: 0x2056B18 VA: 0x2056B18 Slot: 125
	protected override void RefreshDetailUI(MatchStats stats) { }

	// RVA: 0x2056F00 Offset: 0x2056F00 VA: 0x2056F00 Slot: 119
	protected override int SortPlayerData(PlayerData player1, PlayerData player2) { }

	// RVA: 0x2057048 Offset: 0x2057048 VA: 0x2057048 Slot: 120
	protected override int SortTeammateData(TeammateStats player1, TeammateStats player2) { }

	// RVA: 0x20570C8 Offset: 0x20570C8 VA: 0x20570C8
	public static int SortHGTeammateData(TeammateStats player1, TeammateStats player2) { }

	// RVA: 0x20571E4 Offset: 0x20571E4 VA: 0x20571E4 Slot: 131
	protected override EMatchResultIsWin CheckIsWin(MatchStats stats) { }

	// RVA: 0x2057268 Offset: 0x2057268 VA: 0x2057268
	public void .ctor() { }

	// RVA: 0x2057270 Offset: 0x2057270 VA: 0x2057270
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2057278 Offset: 0x2057278 VA: 0x2057278
	public int[] <>iFixBaseProxy_GetInfoTypes() { }

	// RVA: 0x2057280 Offset: 0x2057280 VA: 0x2057280
	public uint <>iFixBaseProxy_GetKillCount(TeammateStats P0) { }

	// RVA: 0x2057288 Offset: 0x2057288 VA: 0x2057288
	public uint <>iFixBaseProxy_GetDamage(TeammateStats P0) { }

	// RVA: 0x2057290 Offset: 0x2057290 VA: 0x2057290
	public void <>iFixBaseProxy_SetResultDescTextByRank(MatchStats P0) { }

	// RVA: 0x2057298 Offset: 0x2057298 VA: 0x2057298
	public void <>iFixBaseProxy_RefreshDetailUI(MatchStats P0) { }

	// RVA: 0x20572A0 Offset: 0x20572A0 VA: 0x20572A0
	public int <>iFixBaseProxy_SortPlayerData(PlayerData P0, PlayerData P1) { }

	// RVA: 0x20572A8 Offset: 0x20572A8 VA: 0x20572A8
	public int <>iFixBaseProxy_SortTeammateData(TeammateStats P0, TeammateStats P1) { }

	// RVA: 0x20572B0 Offset: 0x20572B0 VA: 0x20572B0
	public EMatchResultIsWin <>iFixBaseProxy_CheckIsWin(MatchStats P0) { }
}
