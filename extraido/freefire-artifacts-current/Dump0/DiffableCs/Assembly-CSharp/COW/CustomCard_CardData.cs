// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CustomCard_CardData // TypeDefIndex: 24696
{

	// Fields
	[CompilerGenerated]
	private uint <id>k__BackingField; // 0x10
	[CompilerGenerated]
	private uint <quality>k__BackingField; // 0x14
	[CompilerGenerated]
	private uint <title_loc_key>k__BackingField; // 0x18
	[CompilerGenerated]
	private uint <desc_loc_key>k__BackingField; // 0x1C
	private uint unlock_cdn_id; // 0x20
	private uint unlock_small_cdn_id; // 0x24
	private uint unlock_big_cdn_id; // 0x28
	private uint lock_cdn_id; // 0x2C
	private uint lock_small_cdn_id; // 0x30
	private uint lock_big_cdn_id; // 0x34
	[CompilerGenerated]
	private uint <wishValue>k__BackingField; // 0x38
	[CompilerGenerated]
	private uint <purchaseValue>k__BackingField; // 0x3C
	[CompilerGenerated]
	private uint <purchaseLimit>k__BackingField; // 0x40
	[CompilerGenerated]
	private CustomCardInfo.WishState <state>k__BackingField; // 0x44
	[CompilerGenerated]
	private uint <amount>k__BackingField; // 0x48
	[CompilerGenerated]
	private uint <inventoryAmount>k__BackingField; // 0x4C

	// Properties
	public uint id { get; set; }
	public uint quality { get; set; }
	public uint title_loc_key { get; set; }
	public uint desc_loc_key { get; set; }
	public uint wishValue { get; set; }
	public uint purchaseValue { get; set; }
	public uint purchaseLimit { get; set; }
	public CustomCardInfo.WishState state { get; set; }
	public uint amount { get; set; }
	public uint inventoryAmount { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x44AC50C Offset: 0x44AC50C VA: 0x44AC50C
	public uint get_id() { }

	[CompilerGenerated]
	// RVA: 0x44AC514 Offset: 0x44AC514 VA: 0x44AC514
	private void set_id(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44AC51C Offset: 0x44AC51C VA: 0x44AC51C
	public uint get_quality() { }

	[CompilerGenerated]
	// RVA: 0x44AC524 Offset: 0x44AC524 VA: 0x44AC524
	private void set_quality(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44AC52C Offset: 0x44AC52C VA: 0x44AC52C
	public uint get_title_loc_key() { }

	[CompilerGenerated]
	// RVA: 0x44AC534 Offset: 0x44AC534 VA: 0x44AC534
	private void set_title_loc_key(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44AC53C Offset: 0x44AC53C VA: 0x44AC53C
	public uint get_desc_loc_key() { }

	[CompilerGenerated]
	// RVA: 0x44AC544 Offset: 0x44AC544 VA: 0x44AC544
	private void set_desc_loc_key(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44AC54C Offset: 0x44AC54C VA: 0x44AC54C
	public uint get_wishValue() { }

	[CompilerGenerated]
	// RVA: 0x44AC554 Offset: 0x44AC554 VA: 0x44AC554
	private void set_wishValue(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44AC55C Offset: 0x44AC55C VA: 0x44AC55C
	public uint get_purchaseValue() { }

	[CompilerGenerated]
	// RVA: 0x44AC564 Offset: 0x44AC564 VA: 0x44AC564
	private void set_purchaseValue(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44AC56C Offset: 0x44AC56C VA: 0x44AC56C
	public uint get_purchaseLimit() { }

	[CompilerGenerated]
	// RVA: 0x44AC574 Offset: 0x44AC574 VA: 0x44AC574
	private void set_purchaseLimit(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44AC57C Offset: 0x44AC57C VA: 0x44AC57C
	public CustomCardInfo.WishState get_state() { }

	[CompilerGenerated]
	// RVA: 0x44AC584 Offset: 0x44AC584 VA: 0x44AC584
	private void set_state(CustomCardInfo.WishState value) { }

	[CompilerGenerated]
	// RVA: 0x44AC58C Offset: 0x44AC58C VA: 0x44AC58C
	public uint get_amount() { }

	[CompilerGenerated]
	// RVA: 0x44AC594 Offset: 0x44AC594 VA: 0x44AC594
	private void set_amount(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44AC59C Offset: 0x44AC59C VA: 0x44AC59C
	public uint get_inventoryAmount() { }

	[CompilerGenerated]
	// RVA: 0x44AC5A4 Offset: 0x44AC5A4 VA: 0x44AC5A4
	private void set_inventoryAmount(uint value) { }

	// RVA: 0x44AC5AC Offset: 0x44AC5AC VA: 0x44AC5AC
	public CustomCDNItemInfo ToBaseItemInfo(uint number = 0) { }

	// RVA: 0x44AC77C Offset: 0x44AC77C VA: 0x44AC77C
	public static CustomCDNItemInfo CopyToItem(AwardDesc awardItem) { }

	// RVA: 0x44ACA38 Offset: 0x44ACA38 VA: 0x44ACA38
	public static CustomCard_CardData op_Implicit(CustomCardInfoDesc item) { }

	// RVA: 0x44ACB0C Offset: 0x44ACB0C VA: 0x44ACB0C
	public void Remove(uint number = 1) { }

	// RVA: 0x44ACB74 Offset: 0x44ACB74 VA: 0x44ACB74
	public void Add(uint number = 1) { }

	// RVA: 0x44ACBDC Offset: 0x44ACBDC VA: 0x44ACBDC
	public void SetCurrentAmount(uint number) { }

	// RVA: 0x44ACC3C Offset: 0x44ACC3C VA: 0x44ACC3C
	public void SetInventoryAmount(uint number) { }

	// RVA: 0x44ACC9C Offset: 0x44ACC9C VA: 0x44ACC9C
	public int ForceSetWishState(CustomCardInfo.WishState result) { }

	// RVA: 0x44ACD04 Offset: 0x44ACD04 VA: 0x44ACD04
	public int SetWishScuess() { }

	// RVA: 0x44ACD78 Offset: 0x44ACD78 VA: 0x44ACD78
	public int CancelWishScuess() { }

	// RVA: 0x44ACDF0 Offset: 0x44ACDF0 VA: 0x44ACDF0
	public int ReceiveCardScuess() { }

	// RVA: 0x44ACE68 Offset: 0x44ACE68 VA: 0x44ACE68
	public int ReceiveCardNotify() { }

	// RVA: 0x44ACED4 Offset: 0x44ACED4 VA: 0x44ACED4
	public uint GetCdnUrl(CustomCard_CardData.CardCNDType cnd_type, bool unlock = true) { }

	// RVA: 0x44ACB04 Offset: 0x44ACB04 VA: 0x44ACB04
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CardCNDType // TypeDefIndex: 24695
{

	// Fields
	public int value__; // 0x0
	public const CustomCard_CardData.CardCNDType Normal = 0;
	public const CustomCard_CardData.CardCNDType Big = 1;
	public const CustomCard_CardData.CardCNDType Small = 2;
}
