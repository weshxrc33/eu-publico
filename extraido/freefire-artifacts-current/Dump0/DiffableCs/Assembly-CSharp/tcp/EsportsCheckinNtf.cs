// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EsportsCheckinNtf // TypeDefIndex: 1733
{

	// Fields
	[ProtoMember(1)]
	public ulong esports_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string esports_name; // 0x18
	[ProtoMember(3)]
	public uint game_mode; // 0x20
	[ProtoMember(4)]
	public uint team_mode; // 0x24
	[ProtoMember(5)]
	public uint rounds; // 0x28
	[DefaultValue("")]
	[ProtoMember(6)]
	public string esports_icon; // 0x30
	[ProtoMember(7)]
	public uint stages; // 0x38
	[ProtoMember(8)]
	public uint phases; // 0x3C

	// Methods

	// RVA: 0x2202100 Offset: 0x2202100 VA: 0x2202100
	public void .ctor() { }
}
