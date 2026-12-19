// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LocalEventEntranceDesc : IMessage // TypeDefIndex: 10905
{

	// Fields
	[ProtoMember(1)]
	public uint event_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string event_info; // 0x18
	[ProtoMember(3)]
	public long start_time; // 0x20
	[ProtoMember(4)]
	public long end_time; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string event_url; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string entry_cdn; // 0x38
	[ProtoMember(7)]
	public uint red_dot_refresh_interval; // 0x40

	// Methods

	// RVA: 0x40AABE0 Offset: 0x40AABE0 VA: 0x40AABE0
	public void .ctor() { }

	// RVA: 0x40AAC64 Offset: 0x40AAC64 VA: 0x40AAC64 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
