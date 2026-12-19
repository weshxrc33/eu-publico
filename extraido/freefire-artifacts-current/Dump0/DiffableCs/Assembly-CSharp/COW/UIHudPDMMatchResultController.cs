// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPDMMatchResultController : UIHudSingleFightMatchResultController // TypeDefIndex: 18183
{

	// Methods

	// RVA: 0x267251C Offset: 0x267251C VA: 0x267251C
	public static ResourceID GetResourceID() { }

	// RVA: 0x26725C8 Offset: 0x26725C8 VA: 0x26725C8 Slot: 122
	protected override int[] GetInfoTypes() { }

	[IDTag(0)]
	// RVA: 0x2672680 Offset: 0x2672680 VA: 0x2672680 Slot: 142
	public override UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x267285C Offset: 0x267285C VA: 0x267285C
	protected ExtraPlayerDataForMatchResult GetExtraPlayerDataIncludingBotForMatchResult(ulong accountID, string nickName) { }

	[IDTag(1)]
	// RVA: 0x2672980 Offset: 0x2672980 VA: 0x2672980 Slot: 140
	protected override UIHudSingleFightMatchResultItemController OpenItemController(TeammateStats data, bool single) { }

	// RVA: 0x2672A3C Offset: 0x2672A3C VA: 0x2672A3C Slot: 139
	protected override PlayerData GetPlayerData(TeammateStats stats) { }

	// RVA: 0x2672AC4 Offset: 0x2672AC4 VA: 0x2672AC4 Slot: 117
	protected override void SetResultDescTextByRank(MatchStats stats) { }

	// RVA: 0x2672C88 Offset: 0x2672C88 VA: 0x2672C88
	public void .ctor() { }

	// RVA: 0x2672C90 Offset: 0x2672C90 VA: 0x2672C90
	public int[] <>iFixBaseProxy_GetInfoTypes() { }

	// RVA: 0x2672C98 Offset: 0x2672C98 VA: 0x2672C98
	public UIEasyListItemController <>iFixBaseProxy_OpenItemController(Transform P0) { }

	// RVA: 0x2672CA0 Offset: 0x2672CA0 VA: 0x2672CA0
	public UIHudSingleFightMatchResultItemController <>iFixBaseProxy_OpenItemController(TeammateStats P0, bool P1) { }

	// RVA: 0x2672CA8 Offset: 0x2672CA8 VA: 0x2672CA8
	public PlayerData <>iFixBaseProxy_GetPlayerData(TeammateStats P0) { }

	// RVA: 0x2672CB0 Offset: 0x2672CB0 VA: 0x2672CB0
	public void <>iFixBaseProxy_SetResultDescTextByRank(MatchStats P0) { }
}
