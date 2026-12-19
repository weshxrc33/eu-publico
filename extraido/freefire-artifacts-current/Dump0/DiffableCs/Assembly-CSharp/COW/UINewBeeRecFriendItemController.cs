// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINewBeeRecFriendItemController : UIBaseController // TypeDefIndex: 22804
{

	// Fields
	private UINewBeeRecFriendItemView m_View; // 0xB0
	private UIModelFriends m_ModelFriend; // 0xB8
	private UIBaseProfileInfoController m_BaseProfile; // 0xC0
	private CSRecommendFriendsToFreshPlayerRes.Player m_PlayerData; // 0xC8
	private FriendAccountInfo m_FriendInfo; // 0xD0
	private FriendAccountInfoData m_FriendInfoData; // 0xD8

	// Methods

	// RVA: 0x3C69E98 Offset: 0x3C69E98 VA: 0x3C69E98
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C69F4C Offset: 0x3C69F4C VA: 0x3C69F4C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C6A338 Offset: 0x3C6A338 VA: 0x3C6A338 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3C6A39C Offset: 0x3C6A39C VA: 0x3C6A39C
	public void SetViewData(CSRecommendFriendsToFreshPlayerRes.Player data, int dataIndex) { }

	// RVA: 0x3C6AD44 Offset: 0x3C6AD44 VA: 0x3C6AD44
	public ulong GetAccountId() { }

	// RVA: 0x3C6ADBC Offset: 0x3C6ADBC VA: 0x3C6ADBC
	public EFriendAddFrom GetNewBeeRecAddFrom() { }

	// RVA: 0x3C6A594 Offset: 0x3C6A594 VA: 0x3C6A594
	private void ClearUIData() { }

	// RVA: 0x3C6A864 Offset: 0x3C6A864 VA: 0x3C6A864
	private void RefreshData() { }

	// RVA: 0x3C6AF28 Offset: 0x3C6AF28 VA: 0x3C6AF28
	private void OnBgBtnClick() { }

	// RVA: 0x3C6B188 Offset: 0x3C6B188 VA: 0x3C6B188
	private void OnAddFriendBtnClick() { }

	// RVA: 0x3C6A688 Offset: 0x3C6A688 VA: 0x3C6A688
	private ERecommandReason SelectRecommandReason(CSRecommendFriendsToFreshPlayerRes.Player data) { }

	// RVA: 0x3C6B350 Offset: 0x3C6B350 VA: 0x3C6B350
	private ERecommandReason SelectBestTeamUpReason(CSRecommendFriendsToFreshPlayerRes.Player data) { }

	// RVA: 0x3C6AE9C Offset: 0x3C6AE9C VA: 0x3C6AE9C
	public EFriendAddFrom GetNewBeeRecAddFromByReason(ERecommandReason reason) { }

	// RVA: 0x3C6B43C Offset: 0x3C6B43C VA: 0x3C6B43C
	public void .ctor() { }

	// RVA: 0x3C6B4C4 Offset: 0x3C6B4C4 VA: 0x3C6B4C4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C6B4CC Offset: 0x3C6B4CC VA: 0x3C6B4CC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
