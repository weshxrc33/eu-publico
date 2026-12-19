// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDrawShopCouponExpireInfoController : UIGachaCouponExpireInfoController // TypeDefIndex: 16511
{

	// Fields
	private const string PREFS_KEY_PREFIX = "DRAWSHOP_COUPON_EXPIRATION_NOTI";
	private UIModelDrawShop m_ModelDrawShop; // 0x100

	// Methods

	// RVA: 0x1DF6904 Offset: 0x1DF6904 VA: 0x1DF6904
	public static ResourceID GetResourceID() { }

	// RVA: 0x1DF69A8 Offset: 0x1DF69A8 VA: 0x1DF69A8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1DF6AC4 Offset: 0x1DF6AC4 VA: 0x1DF6AC4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1DF6B58 Offset: 0x1DF6B58 VA: 0x1DF6B58 Slot: 81
	protected override List<Item> GetExpiringCouponItems() { }

	// RVA: 0x1DF6C04 Offset: 0x1DF6C04 VA: 0x1DF6C04 Slot: 82
	protected override int FindSelectItemChestID() { }

	// RVA: 0x1DF6EB8 Offset: 0x1DF6EB8 VA: 0x1DF6EB8 Slot: 86
	protected override void OnBtnClick() { }

	// RVA: 0x1DF6FEC Offset: 0x1DF6FEC VA: 0x1DF6FEC Slot: 85
	protected override string GetPrefsKeyPrefix() { }

	// RVA: 0x1DF706C Offset: 0x1DF706C VA: 0x1DF706C
	public void .ctor() { }

	// RVA: 0x1DF7074 Offset: 0x1DF7074 VA: 0x1DF7074
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1DF707C Offset: 0x1DF707C VA: 0x1DF707C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1DF7084 Offset: 0x1DF7084 VA: 0x1DF7084
	public List<Item> <>iFixBaseProxy_GetExpiringCouponItems() { }

	// RVA: 0x1DF708C Offset: 0x1DF708C VA: 0x1DF708C
	public int <>iFixBaseProxy_FindSelectItemChestID() { }

	// RVA: 0x1DF7094 Offset: 0x1DF7094 VA: 0x1DF7094
	public void <>iFixBaseProxy_OnBtnClick() { }

	// RVA: 0x1DF709C Offset: 0x1DF709C VA: 0x1DF709C
	public string <>iFixBaseProxy_GetPrefsKeyPrefix() { }
}
