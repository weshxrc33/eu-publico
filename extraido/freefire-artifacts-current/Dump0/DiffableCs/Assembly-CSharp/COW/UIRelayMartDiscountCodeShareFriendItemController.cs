// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRelayMartDiscountCodeShareFriendItemController : UIEasyListItemController // TypeDefIndex: 18409
{

	// Fields
	private UIRelayMartDiscountCodeShareFriendItemView m_View; // 0xC8
	private ERelayMartDiscountCodeShareChannelType m_ChannelType; // 0xD0
	private FriendAccountInfo m_Data; // 0xD8
	private UIBaseProfileInfoController m_BaseProfile; // 0xE0
	private UIModelFriends m_ModelFriend; // 0xE8
	private UIModelChat m_ModelChat; // 0xF0
	private UIModelRelayMart m_ModelRelayMart; // 0xF8
	private ulong m_AccountId; // 0x100
	private bool m_IsCoolingDown; // 0x108
	private UIRelayMartDiscountCodeShareController m_ParentCtrl; // 0x110
	public Action InviteCallback; // 0x118

	// Properties
	private bool IsCollingDown { set; }
	private UIRelayMartDiscountCodeShareController ParentCtrl { get; }

	// Methods

	// RVA: 0x275EDAC Offset: 0x275EDAC VA: 0x275EDAC
	private void set_IsCollingDown(bool value) { }

	// RVA: 0x275EEF8 Offset: 0x275EEF8 VA: 0x275EEF8
	private UIRelayMartDiscountCodeShareController get_ParentCtrl() { }

	// RVA: 0x275F098 Offset: 0x275F098 VA: 0x275F098
	public static ResourceID GetResourceID() { }

	// RVA: 0x275F14C Offset: 0x275F14C VA: 0x275F14C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x275F530 Offset: 0x275F530 VA: 0x275F530 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x275EE18 Offset: 0x275EE18 VA: 0x275EE18
	private void RefreshButtonState() { }

	// RVA: 0x275FB24 Offset: 0x275FB24 VA: 0x275FB24
	private void OnBtnShareClick() { }

	// RVA: 0x27600A0 Offset: 0x27600A0 VA: 0x27600A0
	public void .ctor() { }

	// RVA: 0x27600B0 Offset: 0x27600B0 VA: 0x27600B0
	public void <>iFixBaseProxy_OnUIInit() { }
}
