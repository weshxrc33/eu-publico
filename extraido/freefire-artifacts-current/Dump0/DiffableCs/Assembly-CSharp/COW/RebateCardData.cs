// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RebateCardData // TypeDefIndex: 11822
{

	// Fields
	public int ID; // 0x10
	public int RebateID; // 0x14
	public string Price; // 0x18
	public int RebateDays; // 0x20
	public RebateCardType RebateCardType; // 0x24
	public int RebateAmount; // 0x28
	public int FirstRebateAmount; // 0x2C
	public string ProductIdentifier; // 0x30
	public int EarningRatePercentage; // 0x38
	public string NameKey; // 0x40
	public int DaysAheadForRenewalReminding; // 0x48
	public string SubscriptionProductIdentifier_iOS; // 0x50
	public string SubscriptionProductIdentifier_Android; // 0x58
	public string SubscribePrice; // 0x60
	public int SubscribeBonus; // 0x68
	private static Dictionary<int, RebateCardData> _Data; // 0x0

	// Properties
	public string SubscriptionProductIdentifier { get; }
	public static Dictionary<int, RebateCardData> Data { get; }

	// Methods

	// RVA: 0x4F326F4 Offset: 0x4F326F4 VA: 0x4F326F4
	public string get_SubscriptionProductIdentifier() { }

	// RVA: 0x4F3274C Offset: 0x4F3274C VA: 0x4F3274C
	public static Dictionary<int, RebateCardData> get_Data() { }

	// RVA: 0x4F327F0 Offset: 0x4F327F0 VA: 0x4F327F0
	public bool SupportSubscription() { }

	// RVA: 0x4F328B8 Offset: 0x4F328B8 VA: 0x4F328B8
	public void ParseDataFromRebateCardDesc(RebateCardDesc desc) { }

	// RVA: 0x4F32F0C Offset: 0x4F32F0C VA: 0x4F32F0C
	public void .ctor() { }

	// RVA: 0x4F32F14 Offset: 0x4F32F14 VA: 0x4F32F14
	private static void .cctor() { }
}
