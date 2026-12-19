// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class TeamMatchEndInfo // TypeDefIndex: 1708
{

	// Fields
	[ProtoMember(1)]
	public uint cup_type; // 0x10
	[ProtoMember(2)]
	public uint cup_id; // 0x14
	[ProtoMember(3)]
	public bool is_invalid_match; // 0x18
	[ProtoMember(4)]
	public ulong opponent_team_id; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string opponent_team_name; // 0x28
	[ProtoMember(6)]
	public uint opponent_head_pic; // 0x30

	// Methods

	// RVA: 0x2201DDC Offset: 0x2201DDC VA: 0x2201DDC
	public void .ctor() { }
}
