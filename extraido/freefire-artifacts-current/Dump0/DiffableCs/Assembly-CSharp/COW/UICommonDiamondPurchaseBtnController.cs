// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICommonDiamondPurchaseBtnController : UIBaseController // TypeDefIndex: 20178
{

	// Fields
	private const string PERCENT_OFF_FORMAT_STRING = "-{0}%";
	private bool m_Ready; // 0xAA
	private bool m_HideDiscountVFX; // 0xAB
	private UICommonDiamondPurchaseBtnView m_View; // 0xB0
	private int m_BpDiscountSpriteWidth; // 0xB8
	private int m_SaleBgWidth; // 0xBC
	private UIModelPrime m_ModelPrime; // 0xC0
	private UIModelInventory m_ModelInventory; // 0xC8
	private bool m_PrimeGemsAware; // 0xD0
	private string m_CurrencyIconDefaultSprite; // 0xD8
	private uint m_CurrencyPrice; // 0xE0

	// Methods

	// RVA: 0x2F80540 Offset: 0x2F80540 VA: 0x2F80540
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F805EC Offset: 0x2F805EC VA: 0x2F805EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F8094C Offset: 0x2F8094C VA: 0x2F8094C
	private void SetupDefaultState() { }

	// RVA: 0x2F80A7C Offset: 0x2F80A7C VA: 0x2F80A7C
	private void SetButtonStateInternal(bool enable) { }

	// RVA: 0x2F80C6C Offset: 0x2F80C6C VA: 0x2F80C6C
	private void SetPurchasePrice(uint originalPrice, uint discountPrice) { }

	// RVA: 0x2F80B5C Offset: 0x2F80B5C VA: 0x2F80B5C
	private void SetDiscountVFXActive(bool active) { }

	// RVA: 0x2F80FFC Offset: 0x2F80FFC VA: 0x2F80FFC
	public void SetSpecialIconView(string iconName) { }

	// RVA: 0x2F81360 Offset: 0x2F81360 VA: 0x2F81360
	private void RefreshDiscountVFXGroup(uint originalPrice, uint discountPrice, bool assignPercentage, uint percentage) { }

	// RVA: 0x2F8085C Offset: 0x2F8085C VA: 0x2F8085C
	private void CacheDefaultCurrencyIcon() { }

	// RVA: 0x2F80E68 Offset: 0x2F80E68 VA: 0x2F80E68
	private void RefreshCurrencyIcon() { }

	// RVA: 0x2F81534 Offset: 0x2F81534 VA: 0x2F81534
	private static bool ValidityCheck(uint originalPrice, uint discountPrice, bool assignPercentage, uint percentage) { }

	// RVA: 0x2F81720 Offset: 0x2F81720 VA: 0x2F81720
	private void SetDepth(int depth) { }

	// RVA: 0x2F818F8 Offset: 0x2F818F8 VA: 0x2F818F8
	private void SetBackgroundWidth(int width) { }

	// RVA: 0x2F81990 Offset: 0x2F81990 VA: 0x2F81990
	private void BindOnPurchaseBtnClick(EventDelegate.Callback onPurchaseBtnClick) { }

	[IDTag(0)]
	// RVA: 0x2F81A6C Offset: 0x2F81A6C VA: 0x2F81A6C
	public void SetViewData(int depth, int width, uint originalPrice, uint discountPrice = 0, bool hideDiscountVFX = false, bool assignPercentage = false, uint percentage = 0, EventDelegate.Callback onPurchaseBtnClick) { }

	[IDTag(1)]
	// RVA: 0x2F81BB4 Offset: 0x2F81BB4 VA: 0x2F81BB4
	public void SetViewData(int depth, int width, bool hideDiscountVFX = false, EventDelegate.Callback onPurchaseBtnClick) { }

	// RVA: 0x2F81C74 Offset: 0x2F81C74 VA: 0x2F81C74
	public void SetPrimeGems(bool aware) { }

	// RVA: 0x2F81CE0 Offset: 0x2F81CE0 VA: 0x2F81CE0
	public void SetButtonState(bool enable) { }

	// RVA: 0x2F81D4C Offset: 0x2F81D4C VA: 0x2F81D4C
	public void SetDisableMsgKey(string locKey) { }

	// RVA: 0x2F81E18 Offset: 0x2F81E18 VA: 0x2F81E18
	public void UpdatePurchasePrice(uint originalPrice, uint discountPrice = 0, bool assignPercentage = false, uint percentage = 0) { }

	// RVA: 0x2F81EFC Offset: 0x2F81EFC VA: 0x2F81EFC
	public void .ctor() { }

	// RVA: 0x2F81F84 Offset: 0x2F81F84 VA: 0x2F81F84
	public void <>iFixBaseProxy_OnUIInit() { }
}
