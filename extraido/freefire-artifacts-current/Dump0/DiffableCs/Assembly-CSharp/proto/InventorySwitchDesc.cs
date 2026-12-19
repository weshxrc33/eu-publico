// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class InventorySwitchDesc : IMessage // TypeDefIndex: 10243
{

	// Fields
	[ProtoMember(1)]
	public bool new_load_out_open; // 0x10
	[ProtoMember(2)]
	public bool load_out_show; // 0x11
	[ProtoMember(3)]
	public long new_load_out_open_time; // 0x18
	[ProtoMember(4)]
	public long new_load_out_end_time; // 0x20
	[ProtoMember(5)]
	public bool match_room_open; // 0x28
	[ProtoMember(6)]
	public long load_out_show_end_time; // 0x30

	// Methods

	// RVA: 0x3DBD02C Offset: 0x3DBD02C VA: 0x3DBD02C
	public void .ctor() { }

	// RVA: 0x3DBD034 Offset: 0x3DBD034 VA: 0x3DBD034 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
