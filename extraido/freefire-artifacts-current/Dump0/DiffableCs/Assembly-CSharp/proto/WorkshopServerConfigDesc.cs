// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopServerConfigDesc // TypeDefIndex: 10700
{

	// Fields
	[ProtoMember(1)]
	public uint storage_space; // 0x10
	[ProtoMember(2)]
	public uint key_size; // 0x14
	[ProtoMember(3)]
	public uint value_size; // 0x18
	[ProtoMember(4)]
	public uint sheet_count_limit; // 0x1C
	[ProtoMember(5)]
	public uint rank_sheet_count_limit; // 0x20
	[ProtoMember(6)]
	public uint rank_count_limit; // 0x24
	[ProtoMember(7)]
	public uint accumulated_data_count_limit; // 0x28
	[ProtoMember(8)]
	public uint gift_code_sheet_count_limit; // 0x2C
	[ProtoMember(9)]
	public uint redeem_code_sheet_count_limit; // 0x30
	[ProtoMember(10)]
	public uint gift_code_count_limit; // 0x34
	[ProtoMember(11)]
	public uint redeem_code_max_use_times; // 0x38

	// Methods

	// RVA: 0x3FBE08C Offset: 0x3FBE08C VA: 0x3FBE08C
	public void .ctor() { }
}
