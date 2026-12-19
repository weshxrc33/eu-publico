// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudReviveSelectController : UIBaseController // TypeDefIndex: 21940
{

	// Fields
	public static readonly Color AvailableConfirmBtnColor; // 0x0
	public static readonly Color UnavailableConfirmBtnColor; // 0x10
	private UIHUDReviveSelectView m_View; // 0xB0
	private bool m_RequestAll; // 0xB8
	private List<InstantKillPlayerData> m_PlayerList; // 0xC0
	private int m_Selected; // 0xC8
	private List<int> m_MultiSelected; // 0xD0
	private int m_CardPrice; // 0xD8
	private int m_TokenCnt; // 0xDC
	private bool m_MultiRevive; // 0xE0
	private JNGDAKAEFCJ m_CurType; // 0xE4
	private UILabel[] m_NameArray; // 0xE8
	private UISprite[] m_SpriteArray; // 0xF0
	private UILabel[] m_TeamIndexArray; // 0xF8
	private bool m_BuffRevivePointShop; // 0x100
	private int mOwnerItemId; // 0x104
	private HPNFKCFLLDJ m_OwnerShopItemInfo; // 0x108
	private List<ulong> m_UserList; // 0x110

	// Methods

	// RVA: 0x388D9B0 Offset: 0x388D9B0 VA: 0x388D9B0
	public static ResourceID GetResourceID() { }

	// RVA: 0x388DA5C Offset: 0x388DA5C VA: 0x388DA5C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x388E124 Offset: 0x388E124 VA: 0x388E124
	public void SetUIData(bool all, HPNFKCFLLDJ shopItemInfo, JNGDAKAEFCJ shopType, bool buffRevivePoint = false) { }

	// RVA: 0x388E634 Offset: 0x388E634 VA: 0x388E634
	private void RefreshPendingReviveTeammates() { }

	// RVA: 0x38901E4 Offset: 0x38901E4 VA: 0x38901E4
	private List<Player> GetTeammatesInGulagBattle(MatchTeam team) { }

	// RVA: 0x388FE28 Offset: 0x388FE28 VA: 0x388FE28
	private void OnPlayer1Click() { }

	// RVA: 0x388FE84 Offset: 0x388FE84 VA: 0x388FE84
	private void OnPlayer2Click() { }

	// RVA: 0x388FEE4 Offset: 0x388FEE4 VA: 0x388FEE4
	private void OnPlayer3Click() { }

	// RVA: 0x3890714 Offset: 0x3890714 VA: 0x3890714
	private void OnPlayerClick() { }

	// RVA: 0x3890A6C Offset: 0x3890A6C VA: 0x3890A6C
	private void OnCancelClick() { }

	// RVA: 0x3890B48 Offset: 0x3890B48 VA: 0x3890B48
	private void OnConfirmClick() { }

	// RVA: 0x38911A4 Offset: 0x38911A4 VA: 0x38911A4
	private void ReviveSelectedPlayers(List<int> indexes, int multiBuyIndex = -1) { }

	// RVA: 0x388FDD0 Offset: 0x388FDD0 VA: 0x388FDD0
	private bool IsMultiRevive() { }

	// RVA: 0x388FF44 Offset: 0x388FF44 VA: 0x388FF44
	private void RefreshTokenNum(int playerCount) { }

	// RVA: 0x3891854 Offset: 0x3891854 VA: 0x3891854 Slot: 40
	public override void Hide() { }

	// RVA: 0x38918F0 Offset: 0x38918F0 VA: 0x38918F0
	private void OnReviveCardDiscountChanged() { }

	// RVA: 0x38919C8 Offset: 0x38919C8 VA: 0x38919C8
	public void .ctor() { }

	// RVA: 0x3891B34 Offset: 0x3891B34 VA: 0x3891B34
	private static void .cctor() { }

	// RVA: 0x3891BB4 Offset: 0x3891BB4 VA: 0x3891BB4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3891BBC Offset: 0x3891BBC VA: 0x3891BBC
	public void <>iFixBaseProxy_Hide() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21939
{

	// Fields
	public static readonly UIHudReviveSelectController.<>c <>9; // 0x0
	public static Comparison<InstantKillPlayerData> <>9__20_0; // 0x8

	// Methods

	// RVA: 0x3891BC4 Offset: 0x3891BC4 VA: 0x3891BC4
	private static void .cctor() { }

	// RVA: 0x3891C28 Offset: 0x3891C28 VA: 0x3891C28
	public void .ctor() { }

	// RVA: 0x3891C30 Offset: 0x3891C30 VA: 0x3891C30
	internal int <RefreshPendingReviveTeammates>b__20_0(InstantKillPlayerData x, InstantKillPlayerData y) { }
}
