// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudMultiTeamMatchResultController : UIHudSingleFightMatchResultController // TypeDefIndex: 17889
{

	// Methods

	// RVA: 0x24BC5AC Offset: 0x24BC5AC VA: 0x24BC5AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x24BC658 Offset: 0x24BC658 VA: 0x24BC658 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x24BC6E4 Offset: 0x24BC6E4 VA: 0x24BC6E4 Slot: 99
	protected override bool IsShowDetailBtn() { }

	// RVA: 0x24BC740 Offset: 0x24BC740 VA: 0x24BC740 Slot: 128
	protected override void OnShowAvatarInfoUI() { }

	// RVA: 0x24BC870 Offset: 0x24BC870 VA: 0x24BC870 Slot: 138
	protected override void UpdateInfoTitles() { }

	// RVA: 0x24BCB60 Offset: 0x24BCB60 VA: 0x24BCB60 Slot: 122
	protected override int[] GetInfoTypes() { }

	// RVA: 0x24BCC58 Offset: 0x24BCC58 VA: 0x24BCC58 Slot: 125
	protected override void RefreshDetailUI(MatchStats stats) { }

	// RVA: 0x24BD61C Offset: 0x24BD61C VA: 0x24BD61C
	private int SortForRank(List<TeammateStats> a, List<TeammateStats> b) { }

	// RVA: 0x24BD81C Offset: 0x24BD81C VA: 0x24BD81C
	private uint GetKill(List<TeammateStats> a) { }

	// RVA: 0x24BD9B4 Offset: 0x24BD9B4 VA: 0x24BD9B4
	private uint GetDamage(List<TeammateStats> a) { }

	// RVA: 0x24BDB4C Offset: 0x24BDB4C VA: 0x24BDB4C Slot: 142
	public override UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x24BDD08 Offset: 0x24BDD08 VA: 0x24BDD08
	public UIHudMultiTeamMatchResultPlayerItemController BuildPlayerItem(Transform parent, TeammateStats player, bool single) { }

	// RVA: 0x24BDDD0 Offset: 0x24BDDD0 VA: 0x24BDDD0 Slot: 130
	protected override List<PlayerData> CreateShowAvatarPlayerData() { }

	// RVA: 0x24BE0A4 Offset: 0x24BE0A4 VA: 0x24BE0A4 Slot: 131
	protected override EMatchResultIsWin CheckIsWin(MatchStats stats) { }

	// RVA: 0x24BE128 Offset: 0x24BE128 VA: 0x24BE128
	public void .ctor() { }

	// RVA: 0x24BE130 Offset: 0x24BE130 VA: 0x24BE130
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x24BE138 Offset: 0x24BE138 VA: 0x24BE138
	public bool <>iFixBaseProxy_IsShowDetailBtn() { }

	// RVA: 0x24BE140 Offset: 0x24BE140 VA: 0x24BE140
	public void <>iFixBaseProxy_OnShowAvatarInfoUI() { }

	// RVA: 0x24BE148 Offset: 0x24BE148 VA: 0x24BE148
	public void <>iFixBaseProxy_UpdateInfoTitles() { }

	// RVA: 0x24BE150 Offset: 0x24BE150 VA: 0x24BE150
	public int[] <>iFixBaseProxy_GetInfoTypes() { }

	// RVA: 0x24BE158 Offset: 0x24BE158 VA: 0x24BE158
	public void <>iFixBaseProxy_RefreshDetailUI(MatchStats P0) { }

	// RVA: 0x24BE160 Offset: 0x24BE160 VA: 0x24BE160
	public UIEasyListItemController <>iFixBaseProxy_OpenItemController(Transform P0) { }

	// RVA: 0x24BE168 Offset: 0x24BE168 VA: 0x24BE168
	public List<PlayerData> <>iFixBaseProxy_CreateShowAvatarPlayerData() { }

	// RVA: 0x24BE170 Offset: 0x24BE170 VA: 0x24BE170
	public EMatchResultIsWin <>iFixBaseProxy_CheckIsWin(MatchStats P0) { }
}
