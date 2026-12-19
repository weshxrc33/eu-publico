// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIProfileRecentVisitorItemController : UIEasyListItemController // TypeDefIndex: 23149
{

	// Fields
	private UIProfileRecentVisitorItemView m_View; // 0xC8
	private CSGetVisitorsRes.VisitorRecord m_PlayerVisitorInfo; // 0xD0
	private UIBaseProfileInfoController m_BaseProfileInfo; // 0xD8
	private UIProfileRecentVisitorPopWndController m_Parent; // 0xE0
	private AccountInfoBasic m_VisitorAccountInfo; // 0xE8
	private uint m_VisitGameMode; // 0xF0
	private uint m_VisitMatchMode; // 0xF4
	private bool m_VisitorIsFriend; // 0xF8
	private bool m_VisitorIsLiked; // 0xF9
	private bool m_VisitorIsGifted; // 0xFA
	private UIModelProfile m_ModelProfile; // 0x100
	private UIModelFriends m_ModelFriend; // 0x108
	private ulong m_LastInteractionTime; // 0x110
	private uint m_RewardTotalCoinsNum; // 0x118
	private UIProfileRecentVisitorPopWndController.EVisitorTabType m_Type; // 0x11C

	// Methods

	// RVA: 0x3E54B60 Offset: 0x3E54B60 VA: 0x3E54B60
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E54C0C Offset: 0x3E54C0C VA: 0x3E54C0C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E54F2C Offset: 0x3E54F2C VA: 0x3E54F2C
	private void SetDefaultView() { }

	// RVA: 0x3E54FAC Offset: 0x3E54FAC VA: 0x3E54FAC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3E55010 Offset: 0x3E55010 VA: 0x3E55010 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3E55074 Offset: 0x3E55074 VA: 0x3E55074 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3E55398 Offset: 0x3E55398 VA: 0x3E55398
	private void RefreshVisitorView() { }

	// RVA: 0x3E55BC8 Offset: 0x3E55BC8 VA: 0x3E55BC8
	public void SetParent(UIProfileRecentVisitorPopWndController parent) { }

	// RVA: 0x3E55804 Offset: 0x3E55804 VA: 0x3E55804
	public string GetLastVisitTime(ulong lastLoginAt) { }

	// RVA: 0x3E55C38 Offset: 0x3E55C38 VA: 0x3E55C38
	private void OnAddFriendBtnClick() { }

	// RVA: 0x3E55E8C Offset: 0x3E55E8C VA: 0x3E55E8C
	private void OnShowBriefBoxClickShow() { }

	// RVA: 0x3E561CC Offset: 0x3E561CC VA: 0x3E561CC
	public void .ctor() { }

	// RVA: 0x3E561D4 Offset: 0x3E561D4 VA: 0x3E561D4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E561DC Offset: 0x3E561DC VA: 0x3E561DC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3E561E4 Offset: 0x3E561E4 VA: 0x3E561E4
	public void <>iFixBaseProxy_OnUIClose() { }
}
