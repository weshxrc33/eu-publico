// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupAcceptJoinNtf // TypeDefIndex: 1802
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	public GroupMemberInfo acceptor_info; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] map_ids; // 0x20
	[ProtoMember(4)]
	public uint game_mode; // 0x28
	[ProtoMember(5)]
	public uint group_mode; // 0x2C
	[ProtoMember(6)]
	public uint match_mode; // 0x30
	[ProtoMember(7)]
	[DefaultValue("")]
	public string secret_code; // 0x38

	// Methods

	// RVA: 0x2202E44 Offset: 0x2202E44 VA: 0x2202E44
	public void .ctor() { }
}
