// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomQuickJoinReq // TypeDefIndex: 2112
{

	// Fields
	[ProtoMember(1)]
	public RoomJoinReq join_req; // 0x10
	[ProtoMember(2)]
	public uint preset_id; // 0x18
	[ProtoMember(3)]
	public uint level; // 0x1C

	// Methods

	// RVA: 0x220C5B8 Offset: 0x220C5B8 VA: 0x220C5B8
	public void .ctor() { }
}
