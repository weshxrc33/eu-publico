// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RebateCardInfo // TypeDefIndex: 26895
{

	// Fields
	public RebateCardInfo.ELocalizedPriceStatus PriceStatus; // 0x10
	public RebateCardInfo.ELocalizedPriceStatus SubscriptionPriceStatus; // 0x14
	public RebateCardData CardInfo; // 0x18
	public bool Owned; // 0x20
	public bool Valid_To_Redeem; // 0x21
	public bool Valid_To_Purchase; // 0x22
	public int Remaining_Days; // 0x24
	public ulong TimeSpan_To_NextRedeem; // 0x28
	public RebateCardType Type; // 0x30
	public string CDN_URL; // 0x38
	public uint CDN_EndTime; // 0x40
	private PayItemData _SubscriptionProductFromCSV; // 0x48

	// Properties
	public PayItemData SubscriptionProductFromCSV { get; }

	// Methods

	// RVA: 0x4C2C2E0 Offset: 0x4C2C2E0 VA: 0x4C2C2E0
	public PayItemData get_SubscriptionProductFromCSV() { }

	// RVA: 0x4C2C340 Offset: 0x4C2C340 VA: 0x4C2C340
	public void .ctor(RebateCardType type, List<RebateCardData> rebateCardDatas) { }

	// RVA: 0x4C2C83C Offset: 0x4C2C83C VA: 0x4C2C83C
	public void UpdateDynamicData(RebateItemData rebateItemData) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ELocalizedPriceStatus // TypeDefIndex: 26894
{

	// Fields
	public int value__; // 0x0
	public const RebateCardInfo.ELocalizedPriceStatus Unloaded = 0;
	public const RebateCardInfo.ELocalizedPriceStatus Loading = 1;
	public const RebateCardInfo.ELocalizedPriceStatus Loaded = 2;
}
