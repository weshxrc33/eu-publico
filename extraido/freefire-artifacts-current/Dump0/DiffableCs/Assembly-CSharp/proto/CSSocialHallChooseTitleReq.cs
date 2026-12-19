// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSSocialHallChooseTitleReq // TypeDefIndex: 10086
{

	// Fields
	[ProtoMember(1)]
	public ESocialHall.TitleType choose_title_type; // 0x10
	[ProtoMember(2)]
	public ulong shard_key; // 0x18
	[ProtoMember(3)]
	public uint game_mode; // 0x20
	[ProtoMember(4)]
	public ulong room_id; // 0x28

	// Methods

	// RVA: 0x3DBA4A8 Offset: 0x3DBA4A8 VA: 0x3DBA4A8
	public void .ctor() { }
}
