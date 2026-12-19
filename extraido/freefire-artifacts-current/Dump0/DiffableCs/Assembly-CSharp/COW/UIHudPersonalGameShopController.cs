// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPersonalGameShopController : UIHudInGameShopController // TypeDefIndex: 21756
{

	// Fields
	private bool m_HaveBought; // 0x108
	private UIDetailTipsInGameController m_DetailTips; // 0x110
	private uint m_CurShopId; // 0x118
	private bool m_IsHideTemporary; // 0x11C

	// Properties
	public uint CurShopId { get; }
	protected override Dictionary<int, List<HPNFKCFLLDJ>> ShopItems { get; }
	protected override JNGDAKAEFCJ ShopType { get; }
	protected bool UseCoin { get; }

	// Methods

	// RVA: 0x377F950 Offset: 0x377F950 VA: 0x377F950
	public static ResourceID GetResourceID() { }

	// RVA: 0x377F9FC Offset: 0x377F9FC VA: 0x377F9FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x377FBE4 Offset: 0x377FBE4 VA: 0x377FBE4
	private void OnWarningPress(GameObject go, bool value) { }

	// RVA: 0x377FEF8 Offset: 0x377FEF8 VA: 0x377FEF8
	private void OnTitleHelpPress(GameObject go, bool value) { }

	// RVA: 0x378020C Offset: 0x378020C VA: 0x378020C
	public uint get_CurShopId() { }

	// RVA: 0x378026C Offset: 0x378026C VA: 0x378026C Slot: 67
	protected override void InitSpecialEvent() { }

	// RVA: 0x3780468 Offset: 0x3780468 VA: 0x3780468
	private void RefreshBoughtState(bool show) { }

	// RVA: 0x3780598 Offset: 0x3780598 VA: 0x3780598
	private void HideTemporary() { }

	// RVA: 0x3780610 Offset: 0x3780610 VA: 0x3780610
	public void OnShowPersonalShopHud(UiHudIngamePersonalShopShowHudContext ctx) { }

	// RVA: 0x37806CC Offset: 0x37806CC VA: 0x37806CC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x37808F8 Offset: 0x37808F8 VA: 0x37808F8 Slot: 69
	protected override Dictionary<int, List<HPNFKCFLLDJ>> get_ShopItems() { }

	// RVA: 0x37809B4 Offset: 0x37809B4 VA: 0x37809B4 Slot: 71
	protected override void OnBuyReqBuild(NOKHDOJBDMI req) { }

	// RVA: 0x3780A24 Offset: 0x3780A24 VA: 0x3780A24 Slot: 72
	protected override JNGDAKAEFCJ get_ShopType() { }

	// RVA: 0x3780A84 Offset: 0x3780A84 VA: 0x3780A84
	protected bool get_UseCoin() { }

	// RVA: 0x3780B2C Offset: 0x3780B2C VA: 0x3780B2C Slot: 70
	protected override void GetOwnerInfo(ref int tokenCount, ref int curBagCapacity, ref int maxBagCapacity) { }

	// RVA: 0x3780CAC Offset: 0x3780CAC VA: 0x3780CAC Slot: 68
	protected override int GetShowCoinValue() { }

	// RVA: 0x3780D60 Offset: 0x3780D60 VA: 0x3780D60 Slot: 73
	protected override void OnBgClick() { }

	// RVA: 0x3780DE8 Offset: 0x3780DE8 VA: 0x3780DE8
	public void .ctor() { }

	// RVA: 0x3780DF0 Offset: 0x3780DF0 VA: 0x3780DF0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3780DF8 Offset: 0x3780DF8 VA: 0x3780DF8
	public void <>iFixBaseProxy_InitSpecialEvent() { }

	// RVA: 0x3780E00 Offset: 0x3780E00 VA: 0x3780E00
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x3780E08 Offset: 0x3780E08 VA: 0x3780E08
	public Dictionary<int, List<HPNFKCFLLDJ>> <>iFixBaseProxy_get_ShopItems() { }

	// RVA: 0x3780E10 Offset: 0x3780E10 VA: 0x3780E10
	public void <>iFixBaseProxy_OnBuyReqBuild(NOKHDOJBDMI P0) { }

	// RVA: 0x3780E18 Offset: 0x3780E18 VA: 0x3780E18
	public JNGDAKAEFCJ <>iFixBaseProxy_get_ShopType() { }

	// RVA: 0x3780E20 Offset: 0x3780E20 VA: 0x3780E20
	public void <>iFixBaseProxy_GetOwnerInfo(ref int P0, ref int P1, ref int P2) { }

	// RVA: 0x3780E28 Offset: 0x3780E28 VA: 0x3780E28
	public int <>iFixBaseProxy_GetShowCoinValue() { }

	// RVA: 0x3780E30 Offset: 0x3780E30 VA: 0x3780E30
	public void <>iFixBaseProxy_OnBgClick() { }
}
