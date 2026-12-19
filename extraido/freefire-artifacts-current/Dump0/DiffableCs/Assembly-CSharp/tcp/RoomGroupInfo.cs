// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomGroupInfo // TypeDefIndex: 2135
{

	// Fields
	[ProtoMember(1)]
	public ulong id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string name; // 0x18
	[ProtoMember(3)]
	public List<RoomPlayerInfo> members; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string abbr_name; // 0x28
	[ProtoMember(5)]
	public uint rank; // 0x30
	[ProtoMember(6)]
	public uint score; // 0x34

	// Methods

	// RVA: 0x220CFCC Offset: 0x220CFCC VA: 0x220CFCC
	public void .ctor() { }
}
