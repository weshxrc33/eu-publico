// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPaymentSquadTreasureFriendListItemController : UIEasyListItemController // TypeDefIndex: 16796
{

	// Fields
	private UIPaymentSquadTreasureFriendListItemView m_View; // 0xC8
	private FriendAccountInfo m_Data; // 0xD0
	private UIBaseProfileInfoController m_BaseProfile; // 0xD8
	private UIModelFriends m_ModelFriend; // 0xE0
	private ulong m_AccountId; // 0xE8
	private bool m_IsCoolingDown; // 0xF0
	public Action InviteCallback; // 0xF8
	public ulong CurrentGroupId; // 0x100
	private bool m_IsInTeam; // 0x108
	private UIPaymentSquadTreasureShareController m_ParentCtrl; // 0x110

	// Properties
	private bool IsCollingDown { set; }
	private UIPaymentSquadTreasureShareController ParentCtrl { get; }

	// Methods

	// RVA: 0x1F43000 Offset: 0x1F43000 VA: 0x1F43000
	private void set_IsCollingDown(bool value) { }

	// RVA: 0x1F43224 Offset: 0x1F43224 VA: 0x1F43224
	private UIPaymentSquadTreasureShareController get_ParentCtrl() { }

	// RVA: 0x1F433C4 Offset: 0x1F433C4 VA: 0x1F433C4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F43478 Offset: 0x1F43478 VA: 0x1F43478 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F437E0 Offset: 0x1F437E0 VA: 0x1F437E0 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x1F4306C Offset: 0x1F4306C VA: 0x1F4306C
	private void RefreshButtonState() { }

	// RVA: 0x1F43B8C Offset: 0x1F43B8C VA: 0x1F43B8C
	private void OnBtnInviteClick() { }

	// RVA: 0x1F44000 Offset: 0x1F44000 VA: 0x1F44000
	public void .ctor() { }

	// RVA: 0x1F44010 Offset: 0x1F44010 VA: 0x1F44010
	public void <>iFixBaseProxy_OnUIInit() { }
}
