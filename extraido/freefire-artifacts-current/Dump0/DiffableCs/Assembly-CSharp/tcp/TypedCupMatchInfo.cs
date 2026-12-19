// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class TypedCupMatchInfo // TypeDefIndex: 2332
{

	// Fields
	[ProtoMember(1)]
	public ulong team_id; // 0x10
	[ProtoMember(2)]
	public uint cup_type; // 0x18
	[ProtoMember(3)]
	public uint cup_id; // 0x1C
	[ProtoMember(4)]
	public uint tier; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string team_name; // 0x28
	[DefaultValue("")]
	[ProtoMember(6)]
	public string country_or_area; // 0x30
	[ProtoMember(7)]
	public uint head_pic; // 0x38
	[ProtoMember(8)]
	public uint banner_id; // 0x3C
	[ProtoMember(9)]
	public bool is_locked; // 0x40
	[ProtoMember(10)]
	public ulong captain_id; // 0x48
	[ProtoMember(11)]
	public uint member_num; // 0x50
	[ProtoMember(12)]
	public uint win_count; // 0x54
	[ProtoMember(13, IsPacked = true)]
	public ulong[] member_ids; // 0x58
	[ProtoMember(14)]
	public bool is_qualified; // 0x60
	[ProtoMember(15, IsPacked = true)]
	public bool[] battle_record; // 0x68

	// Methods

	// RVA: 0x2210980 Offset: 0x2210980 VA: 0x2210980
	public void .ctor() { }
}
