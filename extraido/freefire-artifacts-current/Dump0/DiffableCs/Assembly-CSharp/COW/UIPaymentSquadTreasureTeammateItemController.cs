// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPaymentSquadTreasureTeammateItemController : UIBaseController // TypeDefIndex: 16836
{

	// Fields
	private UIPaymentSquadTreasureTeammateItemView m_View; // 0xB0
	private UIModelClan m_ModelClan; // 0xB8
	private UIModelFriends m_ModelFriends; // 0xC0
	private UIModelSquadTreasure m_ModelSquadTreasure; // 0xC8
	private UIModelUser m_ModelUser; // 0xD0
	private ulong m_AccountId; // 0xD8
	private TopUpMember m_Info; // 0xE0
	private ESquadTreasureTeammateItemType m_ItemType; // 0xE8
	private bool m_IsEmpty; // 0xEC
	private bool m_IsLeader; // 0xED

	// Properties
	public ulong AccountId { get; }
	public ulong SelfAccountId { get; }

	// Methods

	// RVA: 0x1F5ECE4 Offset: 0x1F5ECE4 VA: 0x1F5ECE4
	public ulong get_AccountId() { }

	// RVA: 0x1F5ED44 Offset: 0x1F5ED44 VA: 0x1F5ED44
	public ulong get_SelfAccountId() { }

	// RVA: 0x1F5EDAC Offset: 0x1F5EDAC VA: 0x1F5EDAC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F5EE60 Offset: 0x1F5EE60 VA: 0x1F5EE60 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F578C0 Offset: 0x1F578C0 VA: 0x1F578C0
	public void SetViewData(TopUpMember info, ESquadTreasureTeammateItemType itemType, bool isEmpty = false, bool isLeader = false) { }

	// RVA: 0x1F5E0C4 Offset: 0x1F5E0C4 VA: 0x1F5E0C4
	public void RefreshRoleView() { }

	// RVA: 0x1F5F568 Offset: 0x1F5F568 VA: 0x1F5F568
	public void RefreshLeaderIcon(bool isLeader) { }

	// RVA: 0x1F5E048 Offset: 0x1F5E048 VA: 0x1F5E048
	public void SetDepth(int depth) { }

	// RVA: 0x1F5F710 Offset: 0x1F5F710 VA: 0x1F5F710
	public ulong GetAccountId() { }

	// RVA: 0x1F5F770 Offset: 0x1F5F770 VA: 0x1F5F770
	public void RefreshJoinFlush() { }

	// RVA: 0x1F5F83C Offset: 0x1F5F83C VA: 0x1F5F83C
	public void PlayBlastVFX() { }

	// RVA: 0x1F5F908 Offset: 0x1F5F908 VA: 0x1F5F908
	public void PlayTopUpFinishInEffect() { }

	// RVA: 0x1F5F9A4 Offset: 0x1F5F9A4 VA: 0x1F5F9A4
	public void PlayTopUpFinishOutEffect() { }

	// RVA: 0x1F5FA40 Offset: 0x1F5FA40 VA: 0x1F5FA40
	public void PlayUnLockEffect() { }

	// RVA: 0x1F5FB0C Offset: 0x1F5FB0C VA: 0x1F5FB0C
	public void ResetVFX() { }

	// RVA: 0x1F5F114 Offset: 0x1F5F114 VA: 0x1F5F114
	private void InitView() { }

	// RVA: 0x1F5F314 Offset: 0x1F5F314 VA: 0x1F5F314
	private void InitEvent() { }

	// RVA: 0x1F5F62C Offset: 0x1F5F62C VA: 0x1F5F62C
	private void RefreshView() { }

	// RVA: 0x1F5FBF4 Offset: 0x1F5FBF4 VA: 0x1F5FBF4
	private void ResetView() { }

	// RVA: 0x1F5FCA4 Offset: 0x1F5FCA4 VA: 0x1F5FCA4
	private void RefreshMainPageView() { }

	// RVA: 0x1F60CA8 Offset: 0x1F60CA8 VA: 0x1F60CA8
	private void RefreshTeammateName() { }

	// RVA: 0x1F600D4 Offset: 0x1F600D4 VA: 0x1F600D4
	private void RefreshTeamListView() { }

	// RVA: 0x1F6031C Offset: 0x1F6031C VA: 0x1F6031C
	private void RefreshTeamInfoView() { }

	// RVA: 0x1F60748 Offset: 0x1F60748 VA: 0x1F60748
	private void RefreshNoticeWndView() { }

	// RVA: 0x1F60A28 Offset: 0x1F60A28 VA: 0x1F60A28
	private void RefreshInviteItemView() { }

	// RVA: 0x1F60F28 Offset: 0x1F60F28 VA: 0x1F60F28
	private void RefreshHeadIcon(AccountInfoBasic accountInfoBasic) { }

	// RVA: 0x1F61114 Offset: 0x1F61114 VA: 0x1F61114
	private void RefreshMainPageProgressView(uint topUpAmount, ulong unlockDeadlineTimestamp) { }

	// RVA: 0x1F613D8 Offset: 0x1F613D8 VA: 0x1F613D8
	private void RefreshProgressViewOnlyCheckFinish(uint topUpAmount) { }

	// RVA: 0x1F61514 Offset: 0x1F61514 VA: 0x1F61514
	private void RefreshUnFinishView(uint currentNum, ulong endTime) { }

	// RVA: 0x1F61750 Offset: 0x1F61750 VA: 0x1F61750
	private void OnCountDownFinished() { }

	// RVA: 0x1F61850 Offset: 0x1F61850 VA: 0x1F61850
	private void OnBtnOpenBriefBoxClick() { }

	// RVA: 0x1F61C90 Offset: 0x1F61C90 VA: 0x1F61C90
	private void OnBtnJoinClick() { }

	// RVA: 0x1F61EB4 Offset: 0x1F61EB4 VA: 0x1F61EB4
	private void OnBtnFriendClick() { }

	// RVA: 0x1F61FF8 Offset: 0x1F61FF8 VA: 0x1F61FF8
	private void OnBtnClanClick() { }

	// RVA: 0x1F6213C Offset: 0x1F6213C VA: 0x1F6213C
	private void OnBtnAddFriendClick() { }

	// RVA: 0x1F62300 Offset: 0x1F62300 VA: 0x1F62300
	public void .ctor() { }

	// RVA: 0x1F62388 Offset: 0x1F62388 VA: 0x1F62388
	public void <>iFixBaseProxy_OnUIInit() { }
}
