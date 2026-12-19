// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomGetRecruitListReq // TypeDefIndex: 2173
{

	// Fields
	[ProtoMember(1)]
	public ERoom.Type room_type; // 0x10
	[ProtoMember(2)]
	public uint level; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public ulong[] room_id_list; // 0x18
	[ProtoMember(4)]
	public ERoom.RecruitListType list_type; // 0x20
	[ProtoMember(5)]
	public bool is_all_mode; // 0x24

	// Methods

	// RVA: 0x220D8EC Offset: 0x220D8EC VA: 0x220D8EC
	public void .ctor() { }
}
