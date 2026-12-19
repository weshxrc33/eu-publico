// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class InventoryRebateCardNtf // TypeDefIndex: 1909
{

	// Fields
	[ProtoMember(1)]
	public uint txn_type; // 0x10
	[ProtoMember(2)]
	public uint rebate_card_id; // 0x14
	[ProtoMember(3)]
	public int point_amount; // 0x18
	[ProtoMember(4)]
	public uint channel_id; // 0x1C
	[ProtoMember(5)]
	[DefaultValue("")]
	public string channel_name; // 0x20
	[DefaultValue("")]
	[ProtoMember(6)]
	public string currency; // 0x28
	[ProtoMember(7)]
	public float currency_amount; // 0x30

	// Methods

	// RVA: 0x2209AA8 Offset: 0x2209AA8 VA: 0x2209AA8
	public void .ctor() { }
}
