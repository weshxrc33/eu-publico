// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudFootballMatchResultController : UIHudTeamBattleMatchResultController // TypeDefIndex: 17767
{

	// Methods

	// RVA: 0x243AB08 Offset: 0x243AB08 VA: 0x243AB08
	public static ResourceID GetResourceID() { }

	// RVA: 0x243ABB4 Offset: 0x243ABB4 VA: 0x243ABB4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x243AC24 Offset: 0x243AC24 VA: 0x243AC24 Slot: 122
	protected override int[] GetInfoTypes() { }

	// RVA: 0x243ACDC Offset: 0x243ACDC VA: 0x243ACDC Slot: 117
	protected override void SetResultDescTextByRank(MatchStats stats) { }

	// RVA: 0x243AE40 Offset: 0x243AE40 VA: 0x243AE40 Slot: 119
	protected override int SortPlayerData(PlayerData player1, PlayerData player2) { }

	// RVA: 0x243AF4C Offset: 0x243AF4C VA: 0x243AF4C Slot: 120
	protected override int SortTeammateData(TeammateStats player1, TeammateStats player2) { }

	// RVA: 0x243AFCC Offset: 0x243AFCC VA: 0x243AFCC
	public static int SortFootballTeammateData(TeammateStats player1, TeammateStats player2) { }

	// RVA: 0x243B0BC Offset: 0x243B0BC VA: 0x243B0BC Slot: 131
	protected override EMatchResultIsWin CheckIsWin(MatchStats stats) { }

	// RVA: 0x243B1E0 Offset: 0x243B1E0 VA: 0x243B1E0 Slot: 97
	protected override UIHudResultShowBaseController.AvatarProfileInfo GetAvatarProfileData(PlayerData data) { }

	// RVA: 0x243B368 Offset: 0x243B368 VA: 0x243B368 Slot: 100
	protected override bool IsShowWin() { }

	// RVA: 0x243B3D0 Offset: 0x243B3D0 VA: 0x243B3D0 Slot: 145
	protected override void UpdateTeammateInfo(bool localTeam, List<TeammateStats> players) { }

	// RVA: 0x243B788 Offset: 0x243B788 VA: 0x243B788
	public void .ctor() { }

	// RVA: 0x243B790 Offset: 0x243B790 VA: 0x243B790
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x243B798 Offset: 0x243B798 VA: 0x243B798
	public int[] <>iFixBaseProxy_GetInfoTypes() { }

	// RVA: 0x243B7A0 Offset: 0x243B7A0 VA: 0x243B7A0
	public void <>iFixBaseProxy_SetResultDescTextByRank(MatchStats P0) { }

	// RVA: 0x243B7A8 Offset: 0x243B7A8 VA: 0x243B7A8
	public int <>iFixBaseProxy_SortPlayerData(PlayerData P0, PlayerData P1) { }

	// RVA: 0x243B7B0 Offset: 0x243B7B0 VA: 0x243B7B0
	public int <>iFixBaseProxy_SortTeammateData(TeammateStats P0, TeammateStats P1) { }

	// RVA: 0x243B7B8 Offset: 0x243B7B8 VA: 0x243B7B8
	public EMatchResultIsWin <>iFixBaseProxy_CheckIsWin(MatchStats P0) { }

	// RVA: 0x243B7C0 Offset: 0x243B7C0 VA: 0x243B7C0
	public UIHudResultShowBaseController.AvatarProfileInfo <>iFixBaseProxy_GetAvatarProfileData(PlayerData P0) { }

	// RVA: 0x243B7C8 Offset: 0x243B7C8 VA: 0x243B7C8
	public bool <>iFixBaseProxy_IsShowWin() { }

	// RVA: 0x243B7D0 Offset: 0x243B7D0 VA: 0x243B7D0
	public void <>iFixBaseProxy_UpdateTeammateInfo(bool P0, List<TeammateStats> P1) { }
}
