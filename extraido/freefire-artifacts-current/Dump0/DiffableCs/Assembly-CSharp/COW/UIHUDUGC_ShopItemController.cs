// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDUGC_ShopItemController : UIBaseController // TypeDefIndex: 22220
{

	// Fields
	private UIHUDUGC_ShopItemView m_View; // 0xB0
	private DDHMKKKNLCG m_ShopRunner; // 0xB8
	private UGCShopItemRepItem m_BindUGCShopItemRepItem; // 0xC0
	private bool m_Selected; // 0xC8
	private BitArrayBoolean m_ShowGrayMask; // 0xD0
	private const uint MASK_LIMIT_INDEX = 1;
	private const uint MASK_COIN_INDEX = 2;
	private Dictionary<int, string> m_Wallet; // 0xD8
	private UGCMoneyRepItem m_BindMoneyComponent; // 0xE0

	// Methods

	// RVA: 0x39BFF50 Offset: 0x39BFF50 VA: 0x39BFF50
	public static ResourceID GetResourceID() { }

	// RVA: 0x39BFFFC Offset: 0x39BFFFC VA: 0x39BFFFC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39C03C0 Offset: 0x39C03C0 VA: 0x39C03C0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x39C043C Offset: 0x39C043C VA: 0x39C043C
	public void DestroyEntity() { }

	// RVA: 0x39C04E4 Offset: 0x39C04E4 VA: 0x39C04E4
	public void BindItemEntity(string entity) { }

	// RVA: 0x39C0550 Offset: 0x39C0550 VA: 0x39C0550
	private void RefreshUI(string entityID) { }

	// RVA: 0x39C0D60 Offset: 0x39C0D60 VA: 0x39C0D60
	private void RefreshContent(List<object> list) { }

	// RVA: 0x39C175C Offset: 0x39C175C VA: 0x39C175C
	private void OnCanPurchasChanged(bool data) { }

	// RVA: 0x39C18C4 Offset: 0x39C18C4 VA: 0x39C18C4
	private void OnCurPriceChanged(int data) { }

	// RVA: 0x39C1C08 Offset: 0x39C1C08 VA: 0x39C1C08
	public void SetWallet(Dictionary<int, string> wallet) { }

	// RVA: 0x39C1C78 Offset: 0x39C1C78 VA: 0x39C1C78
	private void OnMoneyTypeChanged(int data) { }

	// RVA: 0x39C1388 Offset: 0x39C1388 VA: 0x39C1388
	private void BindMoneyEntity() { }

	// RVA: 0x39C1DF8 Offset: 0x39C1DF8 VA: 0x39C1DF8
	private void OnCountChangeEvent(ExactNumber cur) { }

	// RVA: 0x39C1CE0 Offset: 0x39C1CE0 VA: 0x39C1CE0
	private void OnMoneyIconChangeEvent(string cur) { }

	// RVA: 0x39C19EC Offset: 0x39C19EC VA: 0x39C19EC
	public void RefreshMoney() { }

	// RVA: 0x39C1E74 Offset: 0x39C1E74 VA: 0x39C1E74
	private void OnCurTotalPurchaseLimitChangeEvent(int cur) { }

	// RVA: 0x39C21E8 Offset: 0x39C21E8 VA: 0x39C21E8
	private void OnItemBtnClick() { }

	// RVA: 0x39C2404 Offset: 0x39C2404 VA: 0x39C2404
	private void OnItemSelected(UiHudIngameShopItemSelectedContext ctx) { }

	// RVA: 0x39C2384 Offset: 0x39C2384 VA: 0x39C2384
	private void SetSelected(bool v) { }

	// RVA: 0x39C24AC Offset: 0x39C24AC VA: 0x39C24AC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x39C2568 Offset: 0x39C2568 VA: 0x39C2568
	private void <RefreshUI>b__14_0(string icon) { }

	[CompilerGenerated]
	// RVA: 0x39C2570 Offset: 0x39C2570 VA: 0x39C2570
	private void <RefreshUI>b__14_1(string name) { }

	[CompilerGenerated]
	// RVA: 0x39C2578 Offset: 0x39C2578 VA: 0x39C2578
	private void <RefreshUI>b__14_2(string desc) { }

	[CompilerGenerated]
	// RVA: 0x39C2580 Offset: 0x39C2580 VA: 0x39C2580
	private void <RefreshContent>b__15_1(UIAtlas atlasData, string spriteData) { }

	[CompilerGenerated]
	// RVA: 0x39C2688 Offset: 0x39C2688 VA: 0x39C2688
	private void <RefreshContent>b__15_0(UIAtlas atlasData, string spriteData) { }

	[CompilerGenerated]
	// RVA: 0x39C2790 Offset: 0x39C2790 VA: 0x39C2790
	private void <OnMoneyIconChangeEvent>b__22_0(UIAtlas atlas, string spriteName) { }

	// RVA: 0x39C2904 Offset: 0x39C2904 VA: 0x39C2904
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39C290C Offset: 0x39C290C VA: 0x39C290C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
