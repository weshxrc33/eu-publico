// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BigEventEntranceSettingDesc : IMessage // TypeDefIndex: 10536
{

	// Fields
	[ProtoMember(1)]
	public ELimitedEvent.EventID event_id; // 0x10
	[ProtoMember(2)]
	public uint entrance_id; // 0x14
	[ProtoMember(3)]
	public uint start_timestamp; // 0x18
	[ProtoMember(4)]
	public uint end_timestamp; // 0x1C
	[ProtoMember(5)]
	public bool display; // 0x20
	[ProtoMember(6)]
	public bool is_open; // 0x21
	[DefaultValue("")]
	[ProtoMember(7)]
	public string cdn; // 0x28
	[ProtoMember(8)]
	public uint go_pos; // 0x30
	[DefaultValue("")]
	[ProtoMember(9)]
	public string sub_go_pos; // 0x38
	[ProtoMember(10)]
	[DefaultValue("")]
	public string entrance_name; // 0x40
	[ProtoMember(19, IsPacked = true)]
	public uint[] abtest_playerid_remainder; // 0x48
	[ProtoMember(20)]
	[DefaultValue("")]
	public string entrance_bubble_cdn; // 0x50
	[ProtoMember(21)]
	[DefaultValue("")]
	public string entrance_bubble_key; // 0x58
	[ProtoMember(22)]
	public uint bubble_start_timestamp; // 0x60
	[ProtoMember(23)]
	public uint bubble_end_timestamp; // 0x64
	[ProtoMember(24)]
	public uint bubble_stay_time; // 0x68

	// Methods

	// RVA: 0x3FB82B4 Offset: 0x3FB82B4 VA: 0x3FB82B4
	public void .ctor() { }

	// RVA: 0x3FB8358 Offset: 0x3FB8358 VA: 0x3FB8358 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
