// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GachaLimitInfoData : GachaPackageInfoData // TypeDefIndex: 25129
{

	// Fields
	public static uint GACHA_LIMIT_POOL_MAX; // 0x0
	[CompilerGenerated]
	private List<uint> <RemoveItemList>k__BackingField; // 0x88
	[CompilerGenerated]
	private List<uint> <OwnedItemList>k__BackingField; // 0x90
	[CompilerGenerated]
	private List<uint> <PriceList>k__BackingField; // 0x98
	[CompilerGenerated]
	private List<uint> <PriceDiscountType>k__BackingField; // 0xA0
	[CompilerGenerated]
	private List<uint> <PriceDiscountList>k__BackingField; // 0xA8
	[CompilerGenerated]
	private uint <CurrentPurchaseRewardID>k__BackingField; // 0xB0

	// Properties
	public List<uint> RemoveItemList { get; set; }
	public List<uint> OwnedItemList { get; set; }
	public List<uint> PriceList { get; set; }
	public List<uint> PriceDiscountType { get; set; }
	public List<uint> PriceDiscountList { get; set; }
	public uint CurrentPurchaseRewardID { get; set; }

	// Methods

	// RVA: 0x45BA56C Offset: 0x45BA56C VA: 0x45BA56C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x45BA688 Offset: 0x45BA688 VA: 0x45BA688
	public List<uint> get_RemoveItemList() { }

	[CompilerGenerated]
	// RVA: 0x45BA690 Offset: 0x45BA690 VA: 0x45BA690
	private void set_RemoveItemList(List<uint> value) { }

	[CompilerGenerated]
	// RVA: 0x45BA698 Offset: 0x45BA698 VA: 0x45BA698
	public List<uint> get_OwnedItemList() { }

	[CompilerGenerated]
	// RVA: 0x45BA6A0 Offset: 0x45BA6A0 VA: 0x45BA6A0
	private void set_OwnedItemList(List<uint> value) { }

	[CompilerGenerated]
	// RVA: 0x45BA6A8 Offset: 0x45BA6A8 VA: 0x45BA6A8
	public List<uint> get_PriceList() { }

	[CompilerGenerated]
	// RVA: 0x45BA6B0 Offset: 0x45BA6B0 VA: 0x45BA6B0
	private void set_PriceList(List<uint> value) { }

	[CompilerGenerated]
	// RVA: 0x45BA6B8 Offset: 0x45BA6B8 VA: 0x45BA6B8
	public List<uint> get_PriceDiscountType() { }

	[CompilerGenerated]
	// RVA: 0x45BA6C0 Offset: 0x45BA6C0 VA: 0x45BA6C0
	private void set_PriceDiscountType(List<uint> value) { }

	[CompilerGenerated]
	// RVA: 0x45BA6C8 Offset: 0x45BA6C8 VA: 0x45BA6C8
	public List<uint> get_PriceDiscountList() { }

	[CompilerGenerated]
	// RVA: 0x45BA6D0 Offset: 0x45BA6D0 VA: 0x45BA6D0
	private void set_PriceDiscountList(List<uint> value) { }

	[CompilerGenerated]
	// RVA: 0x45BA6D8 Offset: 0x45BA6D8 VA: 0x45BA6D8
	public uint get_CurrentPurchaseRewardID() { }

	[CompilerGenerated]
	// RVA: 0x45BA6E0 Offset: 0x45BA6E0 VA: 0x45BA6E0
	private void set_CurrentPurchaseRewardID(uint value) { }

	// RVA: 0x45BA6E8 Offset: 0x45BA6E8 VA: 0x45BA6E8 Slot: 5
	public override void UpdateByGachaResult(CSLotteryRes gachaResult, UIModelGacha.GachaDrawType drawType = 0) { }

	// RVA: 0x45BA78C Offset: 0x45BA78C VA: 0x45BA78C
	private void SetCurrentResultID() { }

	// RVA: 0x45BA8B4 Offset: 0x45BA8B4 VA: 0x45BA8B4 Slot: 4
	protected override void OnUpdateInfoData() { }

	// RVA: 0x45BACAC Offset: 0x45BACAC VA: 0x45BACAC
	public int GetCurrentPurchaseCnt() { }

	// RVA: 0x45BAD40 Offset: 0x45BAD40 VA: 0x45BAD40
	public int GetPurchaseLimitCount() { }

	// RVA: 0x45BAEAC Offset: 0x45BAEAC VA: 0x45BAEAC Slot: 7
	protected override void OnProcessDescData(GachaDesc gachaRes) { }

	// RVA: 0x45BAF64 Offset: 0x45BAF64 VA: 0x45BAF64
	private void UpdatePriceInfo(uint[] price, uint[] priceType, uint[] priceDiscount) { }

	// RVA: 0x45BA924 Offset: 0x45BA924 VA: 0x45BA924
	public void UpdateLimitGachaRemoveItems() { }

	// RVA: 0x45BAB1C Offset: 0x45BAB1C VA: 0x45BAB1C
	private void UpdateLimitGachaHasOwnedItems() { }

	// RVA: 0x45BB274 Offset: 0x45BB274 VA: 0x45BB274
	public void UpdateHackerStoreSuperGrandPrize(List<LimitedChestGoods> goods) { }

	// RVA: 0x45BB5C4 Offset: 0x45BB5C4 VA: 0x45BB5C4
	private static void .cctor() { }

	// RVA: 0x45BB614 Offset: 0x45BB614 VA: 0x45BB614
	public void <>iFixBaseProxy_UpdateByGachaResult(CSLotteryRes P0, UIModelGacha.GachaDrawType P1) { }

	// RVA: 0x45BB618 Offset: 0x45BB618 VA: 0x45BB618
	public void <>iFixBaseProxy_OnUpdateInfoData() { }

	// RVA: 0x45BB61C Offset: 0x45BB61C VA: 0x45BB61C
	public void <>iFixBaseProxy_OnProcessDescData(GachaDesc P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass35_0 // TypeDefIndex: 25128
{

	// Fields
	public LimitedChestGoods superGood; // 0x10

	// Methods

	// RVA: 0x45BB57C Offset: 0x45BB57C VA: 0x45BB57C
	public void .ctor() { }

	// RVA: 0x45BB67C Offset: 0x45BB67C VA: 0x45BB67C
	internal bool <UpdateHackerStoreSuperGrandPrize>b__0(GachaShowItem x) { }
}
