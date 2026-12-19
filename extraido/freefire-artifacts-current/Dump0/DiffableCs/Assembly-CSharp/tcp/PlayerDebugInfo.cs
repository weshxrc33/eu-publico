// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class PlayerDebugInfo // TypeDefIndex: 2347
{

	// Fields
	[ProtoMember(1)]
	public AccountMatchInfo basic_info; // 0x10
	[ProtoMember(2)]
	public ulong group_id; // 0x18
	[ProtoMember(3)]
	public ulong pre_group_id; // 0x20
	[ProtoMember(4)]
	public uint hacker_cdt_id; // 0x28
	[ProtoMember(5)]
	public uint using_version; // 0x2C
	[ProtoMember(6)]
	public ulong room_id; // 0x30

	// Methods

	// RVA: 0x221103C Offset: 0x221103C VA: 0x221103C
	public void .ctor() { }
}
