// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DataStoragePlatformInfo // TypeDefIndex: 7121
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string nickname; // 0x18
	[ProtoMember(3)]
	public uint banner_id; // 0x20
	[ProtoMember(4)]
	public uint head_pic; // 0x24
	[ProtoMember(5)]
	public uint rank; // 0x28
	[ProtoMember(6)]
	public uint cs_rank; // 0x2C
	[ProtoMember(7)]
	public uint pin_id; // 0x30
	[ProtoMember(8)]
	public uint peak_rank_pos; // 0x34
	[ProtoMember(9)]
	public uint cs_peak_rank_pos; // 0x38

	// Methods

	// RVA: 0x3A8D14C Offset: 0x3A8D14C VA: 0x3A8D14C
	public void .ctor() { }
}
