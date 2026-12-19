// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClanInfoBasic : IMessage // TypeDefIndex: 6712
{

	// Fields
	[ProtoMember(1)]
	public ulong clan_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string clan_name; // 0x18
	[ProtoMember(3)]
	public ulong captain_id; // 0x20
	[ProtoMember(4)]
	public uint clan_level; // 0x28
	[ProtoMember(5)]
	public uint capacity; // 0x2C
	[ProtoMember(6)]
	public uint member_num; // 0x30
	[ProtoMember(7)]
	public uint honor_point; // 0x34

	// Methods

	// RVA: 0x3A85A68 Offset: 0x3A85A68 VA: 0x3A85A68
	public void .ctor() { }

	// RVA: 0x3A85ACC Offset: 0x3A85ACC VA: 0x3A85ACC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
