// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class InGameQuickChatItemDesc : IMessage // TypeDefIndex: 10877
{

	// Fields
	[ProtoMember(1)]
	public uint group_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string group_name; // 0x18
	[ProtoMember(3)]
	public uint group_sort_id; // 0x20
	[ProtoMember(4)]
	public uint item_id; // 0x24
	[ProtoMember(5)]
	public uint sort_id; // 0x28
	[ProtoMember(6)]
	public long show_time; // 0x30
	[ProtoMember(7)]
	public long stop_show_time; // 0x38
	[ProtoMember(8)]
	public long start_time; // 0x40
	[ProtoMember(9)]
	public long end_time; // 0x48
	[DefaultValue("")]
	[ProtoMember(10)]
	public string go_pos_icon; // 0x50
	[ProtoMember(11)]
	public uint go_pos; // 0x58
	[ProtoMember(12)]
	[DefaultValue("")]
	public string sub_go_pos; // 0x60
	[DefaultValue("")]
	[ProtoMember(13)]
	public string group_res_id; // 0x68

	// Methods

	// RVA: 0x40A9090 Offset: 0x40A9090 VA: 0x40A9090
	public void .ctor() { }

	// RVA: 0x40A9124 Offset: 0x40A9124 VA: 0x40A9124 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
