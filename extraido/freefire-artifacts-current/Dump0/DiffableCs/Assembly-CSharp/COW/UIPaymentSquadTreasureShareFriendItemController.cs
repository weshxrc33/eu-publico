// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPaymentSquadTreasureShareFriendItemController : UIEasyListItemController // TypeDefIndex: 16819
{

	// Fields
	private UIPaymentSquadTreasureShareFriendItemView m_View; // 0xC8
	private FriendAccountInfo m_Data; // 0xD0
	private UIBaseProfileInfoController m_BaseProfile; // 0xD8
	private UIModelFriends m_ModelFriend; // 0xE0
	private UIModelChat m_ModelChat; // 0xE8
	private UIModelSquadTreasure m_ModelSquadTreasure; // 0xF0
	private ulong m_AccountId; // 0xF8
	private bool m_IsCoolingDown; // 0x100
	public Action InviteCallback; // 0x108
	private ESquadTreasureShareChannelType m_ChannelType; // 0x110
	private bool m_IsInTeam; // 0x114
	private UIPaymentSquadTreasureShareController m_ParentCtrl; // 0x118

	// Properties
	private bool IsCollingDown { set; }
	private UIPaymentSquadTreasureShareController ParentCtrl { get; }

	// Methods

	// RVA: 0x1F51B70 Offset: 0x1F51B70 VA: 0x1F51B70
	private void set_IsCollingDown(bool value) { }

	// RVA: 0x1F51DA4 Offset: 0x1F51DA4 VA: 0x1F51DA4
	private UIPaymentSquadTreasureShareController get_ParentCtrl() { }

	// RVA: 0x1F51F44 Offset: 0x1F51F44 VA: 0x1F51F44
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F51FF8 Offset: 0x1F51FF8 VA: 0x1F51FF8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F523D4 Offset: 0x1F523D4 VA: 0x1F523D4 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x1F51BDC Offset: 0x1F51BDC VA: 0x1F51BDC
	private void RefreshButtonState() { }

	// RVA: 0x1F52914 Offset: 0x1F52914 VA: 0x1F52914
	private void OnBtnInviteClick() { }

	// RVA: 0x1F52E0C Offset: 0x1F52E0C VA: 0x1F52E0C
	public void .ctor() { }

	// RVA: 0x1F52E1C Offset: 0x1F52E1C VA: 0x1F52E1C
	public void <>iFixBaseProxy_OnUIInit() { }
}
