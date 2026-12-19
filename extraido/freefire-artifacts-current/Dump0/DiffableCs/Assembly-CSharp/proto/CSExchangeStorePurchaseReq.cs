// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSExchangeStorePurchaseReq // TypeDefIndex: 8327
{

	// Fields
	[ProtoMember(1)]
	public uint store_id; // 0x10
	[ProtoMember(2)]
	public uint commodity_id; // 0x14
	[ProtoMember(3)]
	public ulong trans_id; // 0x18
	[ProtoMember(4)]
	public uint cnt; // 0x20
	[ProtoMember(5)]
	public uint currency_id; // 0x24
	[ProtoMember(6)]
	public uint currency_price; // 0x28
	[ProtoMember(7)]
	public uint gems_cost; // 0x2C
	[ProtoMember(8)]
	public uint entry_from; // 0x30
	[ProtoMember(9)]
	public ulong room_id; // 0x38
	[ProtoMember(10)]
	public ulong group_id; // 0x40

	// Methods

	// RVA: 0x3C94FF4 Offset: 0x3C94FF4 VA: 0x3C94FF4
	public void .ctor() { }
}
