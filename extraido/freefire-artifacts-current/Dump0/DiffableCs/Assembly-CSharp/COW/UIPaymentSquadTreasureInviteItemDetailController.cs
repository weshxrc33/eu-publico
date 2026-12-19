// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPaymentSquadTreasureInviteItemDetailController : UIBaseController // TypeDefIndex: 16801
{

	// Fields
	private UIPaymentSquadTreasureInviteItemDetailView m_View; // 0xB0
	private UIModelSquadTreasure m_ModelSquadTreasure; // 0xB8
	private FastSquadTreasureTeamShareMessage m_Message; // 0xC0
	private EChannel.ChannelType m_ChannelType; // 0xC8
	private TopUpTeamInvitation m_TeamInvitation; // 0xD0
	private TopUpTeam m_ChannelTeam; // 0xD8
	private ESquadTreasureInviteItemDetailType m_ItemType; // 0xE0
	private List<UIPaymentSquadTreasureTeammateItemController> m_TeammateItemList; // 0xE8
	private int m_ChatChannelShareItemDetailDepth; // 0xF0
	private const int TEAMMATE_ITEM_DEPTH_TEAM_LIST_INVITE = 24;

	// Methods

	// RVA: 0x1F457AC Offset: 0x1F457AC VA: 0x1F457AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F45860 Offset: 0x1F45860 VA: 0x1F45860 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F44980 Offset: 0x1F44980 VA: 0x1F44980
	public void SetUIData(object info) { }

	// RVA: 0x1F466F8 Offset: 0x1F466F8 VA: 0x1F466F8
	public void SetTeamListInviteItemDetailDepth(int depth) { }

	// RVA: 0x1F45C3C Offset: 0x1F45C3C VA: 0x1F45C3C
	private void InitTeammateItem() { }

	// RVA: 0x1F45EA4 Offset: 0x1F45EA4 VA: 0x1F45EA4
	private void RefreshTeamName(string leaderName, ulong leaderAccountId) { }

	// RVA: 0x1F461C0 Offset: 0x1F461C0 VA: 0x1F461C0
	private void RefreshMemberList(List<TopUpMember> memberList) { }

	// RVA: 0x1F46820 Offset: 0x1F46820 VA: 0x1F46820
	private void OnBtnRejectClick() { }

	// RVA: 0x1F468B8 Offset: 0x1F468B8 VA: 0x1F468B8
	private void OnBtnAcceptClick() { }

	// RVA: 0x1F469AC Offset: 0x1F469AC VA: 0x1F469AC
	private void OnBtnViewClick() { }

	// RVA: 0x1F46BC8 Offset: 0x1F46BC8 VA: 0x1F46BC8
	private void OnBtnJoinClick() { }

	// RVA: 0x1F4652C Offset: 0x1F4652C VA: 0x1F4652C
	private void RefreshButtonView() { }

	// RVA: 0x1F46C28 Offset: 0x1F46C28 VA: 0x1F46C28
	public void .ctor() { }

	// RVA: 0x1F46CEC Offset: 0x1F46CEC VA: 0x1F46CEC
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16799
{

	// Fields
	public static readonly UIPaymentSquadTreasureInviteItemDetailController.<>c <>9; // 0x0
	public static Comparison<TopUpMember> <>9__16_0; // 0x8

	// Methods

	// RVA: 0x1F46CF4 Offset: 0x1F46CF4 VA: 0x1F46CF4
	private static void .cctor() { }

	// RVA: 0x1F46D58 Offset: 0x1F46D58 VA: 0x1F46D58
	public void .ctor() { }

	// RVA: 0x1F46D60 Offset: 0x1F46D60 VA: 0x1F46D60
	internal int <RefreshMemberList>b__16_0(TopUpMember a, TopUpMember b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 16800
{

	// Fields
	public TopUpTeamInvitation data; // 0x10

	// Methods

	// RVA: 0x1F45E9C Offset: 0x1F45E9C VA: 0x1F45E9C
	public void .ctor() { }

	// RVA: 0x1F46D8C Offset: 0x1F46D8C VA: 0x1F46D8C
	internal bool <SetUIData>b__0(TopUpMember x) { }
}
