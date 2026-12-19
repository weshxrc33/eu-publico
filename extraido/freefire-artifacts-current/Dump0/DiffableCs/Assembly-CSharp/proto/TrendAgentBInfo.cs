// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class TrendAgentBInfo // TypeDefIndex: 7227
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string nickname; // 0x18
	[ProtoMember(3)]
	public uint theme_id; // 0x20
	[ProtoMember(4)]
	public uint avatar_id; // 0x24
	[ProtoMember(5)]
	public uint pose_id; // 0x28
	[ProtoMember(6)]
	public uint likes; // 0x2C
	[ProtoMember(7, IsPacked = true)]
	public uint[] item_ids; // 0x30
	[ProtoMember(8)]
	public long create_time; // 0x38
	[ProtoMember(9)]
	public uint head_pic; // 0x40

	// Methods

	// RVA: 0x3A8EA34 Offset: 0x3A8EA34 VA: 0x3A8EA34
	public void .ctor() { }
}
