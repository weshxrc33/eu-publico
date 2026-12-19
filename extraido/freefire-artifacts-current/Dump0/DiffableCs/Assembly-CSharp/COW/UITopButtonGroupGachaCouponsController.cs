// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UITopButtonGroupGachaCouponsController : UIBaseController // TypeDefIndex: 23596
{

	// Fields
	protected UITopButtonGroupGachaCouponsView m_View; // 0xB0
	private UIModelGacha m_ModelGacha; // 0xB8
	private UIModelInventory m_ModelInventory; // 0xC0
	private List<UISprite> CouponList; // 0xC8
	private const int MaxShowCount = 3;
	protected uint m_ChestId; // 0xD0
	protected UIGachaCouponTipsNewController m_CouponTipsNewCtrl; // 0xD8

	// Methods

	// RVA: 0x4049250 Offset: 0x4049250 VA: 0x4049250
	public static ResourceID GetResourceID() { }

	// RVA: 0x40478CC Offset: 0x40478CC VA: 0x40478CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4048C70 Offset: 0x4048C70 VA: 0x4048C70 Slot: 56
	protected virtual void OnCouponButtonClick() { }

	// RVA: 0x4045AE0 Offset: 0x4045AE0 VA: 0x4045AE0
	public void SetViewData(uint chestId) { }

	// RVA: 0x4048EDC Offset: 0x4048EDC VA: 0x4048EDC Slot: 57
	protected virtual void GetData(out List<ResourceID> resList, out uint couponCount) { }

	// RVA: 0x4047E20 Offset: 0x4047E20 VA: 0x4047E20 Slot: 58
	protected virtual void Reset() { }

	// RVA: 0x4046AAC Offset: 0x4046AAC VA: 0x4046AAC
	public UIWidget GetCouponGuideWidget() { }

	// RVA: 0x4046BF0 Offset: 0x4046BF0 VA: 0x4046BF0
	public UIWidget GetCouponIconsWidget() { }

	// RVA: 0x4046D34 Offset: 0x4046D34 VA: 0x4046D34
	public UIButton GetCouponButton() { }

	// RVA: 0x4048BA8 Offset: 0x4048BA8 VA: 0x4048BA8
	public void .ctor() { }

	// RVA: 0x4049304 Offset: 0x4049304 VA: 0x4049304
	public void <>iFixBaseProxy_OnUIInit() { }
}
