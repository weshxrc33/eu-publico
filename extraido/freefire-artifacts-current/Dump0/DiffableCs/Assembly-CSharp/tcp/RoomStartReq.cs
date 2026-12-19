// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomStartReq // TypeDefIndex: 2115
{

	// Fields
	[ProtoMember(1)]
	public ulong room_id; // 0x10
	[ProtoMember(2)]
	public bool send_gs_prepare_info_to_client; // 0x18
	[ProtoMember(3)]
	public bool fill_bot; // 0x19
	[ProtoMember(4)]
	public uint bot_level; // 0x1C

	// Methods

	// RVA: 0x220C75C Offset: 0x220C75C VA: 0x220C75C
	public void .ctor() { }
}
