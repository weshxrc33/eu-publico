// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EventIntegretPageDesc : IMessage // TypeDefIndex: 10269
{

	// Fields
	[ProtoMember(1)]
	public uint event_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string event_name; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string event_start_time; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string event_end_time; // 0x28
	[ProtoMember(5)]
	public uint event_start_timestamp; // 0x30
	[ProtoMember(6)]
	public uint event_end_timestamp; // 0x34
	[DefaultValue("")]
	[ProtoMember(7)]
	public string language; // 0x38
	[DefaultValue("")]
	[ProtoMember(8)]
	public string lobby_icon; // 0x40
	[ProtoMember(9)]
	[DefaultValue("")]
	public string web_mission_url; // 0x48
	[ProtoMember(10)]
	public List<EventMissionDesc> event_missions; // 0x50
	[DefaultValue("")]
	[ProtoMember(11)]
	public string go_pos; // 0x58

	// Methods

	// RVA: 0x3DBF504 Offset: 0x3DBF504 VA: 0x3DBF504
	public void .ctor() { }

	// RVA: 0x3DBF61C Offset: 0x3DBF61C VA: 0x3DBF61C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
