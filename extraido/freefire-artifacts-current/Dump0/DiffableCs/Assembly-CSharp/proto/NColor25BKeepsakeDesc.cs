// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NColor25BKeepsakeDesc // TypeDefIndex: 10955
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string keepsake_icon; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string keepsake_name; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string keepsake_desc; // 0x28
	[ProtoMember(5)]
	public uint keepsake_cdn_id; // 0x30
	[ProtoMember(6)]
	public uint keepsake_item_table_id; // 0x34
	[ProtoMember(7)]
	public uint keepsake_item_id; // 0x38
	[ProtoMember(8)]
	public long unlock_time; // 0x40
	[ProtoMember(9)]
	public uint keepsake_activity_id; // 0x48
	[ProtoMember(10)]
	public uint extra_in_cs; // 0x4C

	// Methods

	// RVA: 0x40AD280 Offset: 0x40AD280 VA: 0x40AD280
	public void .ctor() { }
}
