// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ClientMemberShipCardData // TypeDefIndex: 26630
{

	// Fields
	public bool HasProcessed; // 0x10
	public uint ID; // 0x14
	public EVipCard.VipCardType Type; // 0x18
	public RebateCardData RebateCardData; // 0x20
	[CompilerGenerated]
	private PayItemData <SubscriptionProductFromCSV>k__BackingField; // 0x28
	public uint Percent; // 0x30
	public uint CardWorth; // 0x34
	public uint SignDiamondGet; // 0x38
	public uint InstantDiamondGet; // 0x3C
	public uint TotalDiamondReward; // 0x40
	public uint RemainingDays; // 0x44
	public ulong CardEndTime; // 0x48
	public uint CurrentDay; // 0x50
	public uint DiscountStartTime; // 0x54
	public uint DiscountEndTime; // 0x58
	public float DiscountPrice; // 0x5C
	public uint DiscountPurchaseLimitTime; // 0x60
	public int DiscountRebateID; // 0x64
	public string DiscountProductIdentifier; // 0x68
	public uint TodayGemReward; // 0x70
	public VipCardRebateDesc AirDropRebateDesc; // 0x78
	public uint WarnTime; // 0x80
	public string DescBGCDN; // 0x88
	public uint ReissueCoins; // 0x90

	// Properties
	public PayItemData SubscriptionProductFromCSV { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4ADF8E0 Offset: 0x4ADF8E0 VA: 0x4ADF8E0
	public PayItemData get_SubscriptionProductFromCSV() { }

	[CompilerGenerated]
	// RVA: 0x4ADF8E8 Offset: 0x4ADF8E8 VA: 0x4ADF8E8
	private void set_SubscriptionProductFromCSV(PayItemData value) { }

	// RVA: 0x4ADF8F0 Offset: 0x4ADF8F0 VA: 0x4ADF8F0
	public void .ctor(EVipCard.VipCardType type) { }

	// RVA: 0x4ADF91C Offset: 0x4ADF91C VA: 0x4ADF91C
	public void LoadRebateCardData() { }

	// RVA: 0x4ADFDD4 Offset: 0x4ADFDD4 VA: 0x4ADFDD4
	public void Reset() { }
}
