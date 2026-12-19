// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCHudInternalPurchaseItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 19503
{

	// Fields
	private static readonly Color32 m_PurchaseLimitedTextColor; // 0x0
	private static readonly Color32 m_PurchaseNotLimitedTextColor; // 0x4
	private static readonly Color32 m_PurchaseLimitedBgColor; // 0x8
	private static readonly Color32 m_PurchaseNotLimitedBgColor; // 0xC
	private static readonly Color32 m_ContrastItemNameColor; // 0x10
	private static readonly Color32 m_DefaultItemNameColor; // 0x14
	private const float m_UnderMaskGroupActiveMaskAlpha = 0.7;
	private const float m_UnderMaskGroupNoMaskAlpha = 1;
	private UIUGCHudInternalPurchaseItemView m_View; // 0xB0
	private UIModelUGCCommerceIAP m_Model; // 0xB8
	private WorkshopProductInfo m_Data; // 0xC0
	private UITimeLabelHelper m_LimitTimer; // 0xC8
	private Action<bool> m_OnGrayMaskActiveStateChanged; // 0xD0
	private readonly BitArrayBoolean m_GrayMaskVisibility; // 0xD8
	private bool m_CanPurchase; // 0xE0

	// Methods

	// RVA: 0x2C040BC Offset: 0x2C040BC VA: 0x2C040BC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C04170 Offset: 0x2C04170 VA: 0x2C04170 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C0465C Offset: 0x2C0465C VA: 0x2C0465C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2C046D0 Offset: 0x2C046D0 VA: 0x2C046D0
	private void Update() { }

	// RVA: 0x2C047D4 Offset: 0x2C047D4 VA: 0x2C047D4 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x2C04A60 Offset: 0x2C04A60 VA: 0x2C04A60 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x2C04AF8 Offset: 0x2C04AF8 VA: 0x2C04AF8 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x2C04558 Offset: 0x2C04558 VA: 0x2C04558
	private void AddEventDelegates() { }

	// RVA: 0x2C04B68 Offset: 0x2C04B68 VA: 0x2C04B68
	private void OnItemBtnClicked() { }

	// RVA: 0x2C04E44 Offset: 0x2C04E44 VA: 0x2C04E44
	private static string GetDisplayedPriceContent(int priceForDisplay) { }

	// RVA: 0x2C04F28 Offset: 0x2C04F28 VA: 0x2C04F28
	private void OnLimitTimerFinish() { }

	// RVA: 0x2C04FEC Offset: 0x2C04FEC VA: 0x2C04FEC
	private UITimeLabelHelper EnsureLimitTimerCreated() { }

	// RVA: 0x2C04910 Offset: 0x2C04910 VA: 0x2C04910
	private void ResetMembersBeforePopulate() { }

	// RVA: 0x2C043CC Offset: 0x2C043CC VA: 0x2C043CC
	private void SetupDefaultState() { }

	// RVA: 0x2C05140 Offset: 0x2C05140 VA: 0x2C05140
	private UIUGCHudInternalPurchaseItemController.BackgroundStyle GetBackgroundStyle() { }

	// RVA: 0x2C0519C Offset: 0x2C0519C VA: 0x2C0519C
	private Color GetItemNameColor() { }

	// RVA: 0x2C052D8 Offset: 0x2C052D8 VA: 0x2C052D8
	private void CheckLimitLackGrayCondition() { }

	// RVA: 0x2C05374 Offset: 0x2C05374 VA: 0x2C05374
	private void UpdateGrayCondition(uint condType, bool condValue) { }

	// RVA: 0x2C05574 Offset: 0x2C05574 VA: 0x2C05574
	private void OnGrayMaskActiveStateChanged(bool active) { }

	// RVA: 0x2C054DC Offset: 0x2C054DC VA: 0x2C054DC
	private void OnGrayConditionValueUpdated(uint condType, bool condValue) { }

	// RVA: 0x2C059A8 Offset: 0x2C059A8 VA: 0x2C059A8
	private void UpdateItemName() { }

	// RVA: 0x2C05A48 Offset: 0x2C05A48 VA: 0x2C05A48
	private void UpdateIcon() { }

	// RVA: 0x2C05C54 Offset: 0x2C05C54 VA: 0x2C05C54
	private void UpdateBackground() { }

	// RVA: 0x2C05DA8 Offset: 0x2C05DA8 VA: 0x2C05DA8
	private void UpdatePriceContent() { }

	// RVA: 0x2C05F2C Offset: 0x2C05F2C VA: 0x2C05F2C
	private void UpdateTimeLimitContent() { }

	// RVA: 0x2C0563C Offset: 0x2C0563C VA: 0x2C0563C
	private void UpdateLimitations(bool isLimited) { }

	// RVA: 0x2C061E0 Offset: 0x2C061E0 VA: 0x2C061E0
	private void CheckAllGrayConditions() { }

	// RVA: 0x2C049B0 Offset: 0x2C049B0 VA: 0x2C049B0
	private void PopulateShopItem() { }

	// RVA: 0x2C02830 Offset: 0x2C02830 VA: 0x2C02830
	public void CheckGrayConditionExternal(uint conditionType) { }

	// RVA: 0x2C027D0 Offset: 0x2C027D0 VA: 0x2C027D0
	public void UpdatePriceContentExternal() { }

	// RVA: 0x2C06240 Offset: 0x2C06240 VA: 0x2C06240
	public void .ctor() { }

	// RVA: 0x2C062F8 Offset: 0x2C062F8 VA: 0x2C062F8
	private static void .cctor() { }

	// RVA: 0x2C06394 Offset: 0x2C06394 VA: 0x2C06394
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C0639C Offset: 0x2C0639C VA: 0x2C0639C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum BackgroundStyle // TypeDefIndex: 19502
{

	// Fields
	public int value__; // 0x0
	public const UIUGCHudInternalPurchaseItemController.BackgroundStyle Default = 0;
	public const UIUGCHudInternalPurchaseItemController.BackgroundStyle Highlight = 1;
}
