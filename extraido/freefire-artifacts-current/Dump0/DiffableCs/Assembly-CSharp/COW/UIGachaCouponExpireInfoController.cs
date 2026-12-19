// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaCouponExpireInfoController : UIPopupWindowController, IEasyList // TypeDefIndex: 20874
{

	// Fields
	private const string PREFS_KEY_PREFIX = "GACHA_COUPON_EXPIRATION_NOTI";
	protected UIGachaCouponExpireInfoView m_View; // 0xF0
	protected ulong m_AccountId; // 0xF8

	// Methods

	// RVA: 0x32C20BC Offset: 0x32C20BC VA: 0x32C20BC
	public static ResourceID GetResourceID() { }

	// RVA: 0x32C2168 Offset: 0x32C2168 VA: 0x32C2168 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32C2438 Offset: 0x32C2438 VA: 0x32C2438 Slot: 80
	protected virtual void RefreshData() { }

	// RVA: 0x32C293C Offset: 0x32C293C VA: 0x32C293C Slot: 81
	protected virtual List<Item> GetExpiringCouponItems() { }

	// RVA: 0x32C29E8 Offset: 0x32C29E8 VA: 0x32C29E8
	protected Item GetSelectedItem(List<Item> items) { }

	// RVA: 0x32C2B3C Offset: 0x32C2B3C VA: 0x32C2B3C Slot: 82
	protected virtual int FindSelectItemChestID() { }

	// RVA: 0x32C2EA8 Offset: 0x32C2EA8 VA: 0x32C2EA8 Slot: 83
	protected virtual UINavigationUtil.UINavigationPageType GetNavigationPageType() { }

	// RVA: 0x32C2F00 Offset: 0x32C2F00 VA: 0x32C2F00 Slot: 84
	protected virtual UINavigationUtil.UINavigationFrom GetNavigationFrom() { }

	// RVA: 0x32C2F58 Offset: 0x32C2F58 VA: 0x32C2F58 Slot: 85
	protected virtual string GetPrefsKeyPrefix() { }

	// RVA: 0x32C2FD8 Offset: 0x32C2FD8 VA: 0x32C2FD8 Slot: 86
	protected virtual void OnBtnClick() { }

	// RVA: 0x32C3148 Offset: 0x32C3148 VA: 0x32C3148
	private void OnToggleClick() { }

	// RVA: 0x32C32FC Offset: 0x32C32FC VA: 0x32C32FC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x32C33B0 Offset: 0x32C33B0 VA: 0x32C33B0 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x32C34F0 Offset: 0x32C34F0 VA: 0x32C34F0 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x32C3560 Offset: 0x32C3560 VA: 0x32C3560
	public void .ctor() { }

	// RVA: 0x32C3568 Offset: 0x32C3568 VA: 0x32C3568
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x32C3570 Offset: 0x32C3570 VA: 0x32C3570
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20873
{

	// Fields
	public static readonly UIGachaCouponExpireInfoController.<>c <>9; // 0x0
	public static Comparison<Item> <>9__5_0; // 0x8

	// Methods

	// RVA: 0x32C3578 Offset: 0x32C3578 VA: 0x32C3578
	private static void .cctor() { }

	// RVA: 0x32C35DC Offset: 0x32C35DC VA: 0x32C35DC
	public void .ctor() { }

	// RVA: 0x32C35E4 Offset: 0x32C35E4 VA: 0x32C35E4
	internal int <RefreshData>b__5_0(Item a, Item b) { }
}
