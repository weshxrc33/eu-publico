// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMemberShipTabItemController : UIBaseController // TypeDefIndex: 22758
{

	// Fields
	private const string PRICE_TEMPLATE = "${0}";
	private UIMemberShipTabItemView m_View; // 0xB0
	private UIModelMemberShip m_Model; // 0xB8
	private ClientMemberShipCardData m_MemberShipCardData; // 0xC0
	private EVipCard.VipCardType m_VipCardType; // 0xC8
	private UITipsNormalController m_TipsNormalCtrl; // 0xD0
	private UICountDownController m_CDController; // 0xD8
	private bool m_IsPreferSubscription; // 0xE0

	// Methods

	// RVA: 0x3C4D474 Offset: 0x3C4D474 VA: 0x3C4D474
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C4D520 Offset: 0x3C4D520 VA: 0x3C4D520 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C4D804 Offset: 0x3C4D804 VA: 0x3C4D804 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3C4D868 Offset: 0x3C4D868 VA: 0x3C4D868
	public void SetViewData(EVipCard.VipCardType vipCardType) { }

	// RVA: 0x3C4DC0C Offset: 0x3C4DC0C VA: 0x3C4DC0C
	public void OnItemBtnSelect() { }

	// RVA: 0x3C4E09C Offset: 0x3C4E09C VA: 0x3C4E09C
	public void OnItemBtnUnSelect() { }

	// RVA: 0x3C4E11C Offset: 0x3C4E11C VA: 0x3C4E11C
	private void RefreshTitle() { }

	// RVA: 0x3C4E360 Offset: 0x3C4E360 VA: 0x3C4E360
	private void RefreshUnSubscriptionTitle() { }

	// RVA: 0x3C4D900 Offset: 0x3C4D900 VA: 0x3C4D900
	private void RefreshSubscription() { }

	// RVA: 0x3C4E8B8 Offset: 0x3C4E8B8 VA: 0x3C4E8B8
	private void RefreshUnSubscriptionDesc() { }

	// RVA: 0x3C4E9A8 Offset: 0x3C4E9A8 VA: 0x3C4E9A8
	private void RefreshPrice(bool IsPreferSubscription) { }

	// RVA: 0x3C4E5A4 Offset: 0x3C4E5A4 VA: 0x3C4E5A4
	private void RefreshSubscriptionDesc() { }

	// RVA: 0x3C4ED88 Offset: 0x3C4ED88 VA: 0x3C4ED88
	private void CountDownRefresh() { }

	// RVA: 0x3C4DA3C Offset: 0x3C4DA3C VA: 0x3C4DA3C
	private void RefreshRedDot() { }

	// RVA: 0x3C4E014 Offset: 0x3C4E014 VA: 0x3C4E014
	private ETipsType GetCurrentTabTipsType() { }

	// RVA: 0x3C4EEF0 Offset: 0x3C4EEF0 VA: 0x3C4EEF0
	private void RefreshMembershipTabPrice(int vipCardType, bool isPreferSubscription) { }

	// RVA: 0x3C4EF90 Offset: 0x3C4EF90 VA: 0x3C4EF90
	public void .ctor() { }

	// RVA: 0x3C4F028 Offset: 0x3C4F028 VA: 0x3C4F028
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C4F030 Offset: 0x3C4F030 VA: 0x3C4F030
	public void <>iFixBaseProxy_OnUIDestory() { }
}
