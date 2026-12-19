// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudFootballGameLeaderBoardItemController : UIHUDFootballGameLeaderBoardItemBaseController // TypeDefIndex: 14503
{

	// Fields
	private const uint ColorTeam1 = 377997311;
	private const uint ColorTeam2 = 285161074;
	private bool m_IsChildOfMatchResult; // 0x110
	private bool m_FriendAdded; // 0x111

	// Methods

	// RVA: 0x163D798 Offset: 0x163D798 VA: 0x163D798
	public static ResourceID GetResourceID() { }

	// RVA: 0x163D83C Offset: 0x163D83C VA: 0x163D83C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x163C324 Offset: 0x163C324 VA: 0x163C324
	public void SetChildOfMatchResult() { }

	// RVA: 0x163DA24 Offset: 0x163DA24 VA: 0x163DA24 Slot: 56
	protected override void SetInfoLabelList() { }

	// RVA: 0x163DBF8 Offset: 0x163DBF8 VA: 0x163DBF8 Slot: 58
	protected override void OnInitData(Player player) { }

	// RVA: 0x163E0C8 Offset: 0x163E0C8 VA: 0x163E0C8 Slot: 63
	protected override void OnPlayerAliveStateChanged(uint data) { }

	// RVA: 0x163DC74 Offset: 0x163DC74 VA: 0x163DC74
	private void SetTeamColor(Player player) { }

	// RVA: 0x163DDC0 Offset: 0x163DDC0 VA: 0x163DDC0
	public void SetBg(Player player) { }

	// RVA: 0x163DED8 Offset: 0x163DED8 VA: 0x163DED8
	private void SetBtnAddFriend(Player player) { }

	// RVA: 0x163E2C0 Offset: 0x163E2C0 VA: 0x163E2C0
	protected void OnAddFriendBtnClick() { }

	// RVA: 0x163E50C Offset: 0x163E50C VA: 0x163E50C
	private void OnPlayerZoneChange(uint data0, uint data1) { }

	// RVA: 0x163E890 Offset: 0x163E890 VA: 0x163E890
	private void OnPlayerTeamChange(uint id, int value1) { }

	// RVA: 0x163E68C Offset: 0x163E68C VA: 0x163E68C
	protected void RebindPlayer() { }

	// RVA: 0x163E9A8 Offset: 0x163E9A8 VA: 0x163E9A8
	public void .ctor() { }

	// RVA: 0x163E9B0 Offset: 0x163E9B0 VA: 0x163E9B0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x163E9B8 Offset: 0x163E9B8 VA: 0x163E9B8
	public void <>iFixBaseProxy_SetInfoLabelList() { }

	// RVA: 0x163E9C0 Offset: 0x163E9C0 VA: 0x163E9C0
	public void <>iFixBaseProxy_OnInitData(Player P0) { }

	// RVA: 0x163E9C8 Offset: 0x163E9C8 VA: 0x163E9C8
	public void <>iFixBaseProxy_OnPlayerAliveStateChanged(uint P0) { }
}
