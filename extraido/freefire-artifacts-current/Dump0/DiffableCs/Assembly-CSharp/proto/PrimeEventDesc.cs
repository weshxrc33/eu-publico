// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PrimeEventDesc : IMessage // TypeDefIndex: 11009
{

	// Fields
	[ProtoMember(1)]
	public uint event_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string event_start_time; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string event_end_time; // 0x20
	[ProtoMember(4)]
	public uint event_rate; // 0x28
	[ProtoMember(5)]
	public uint max_event_gems; // 0x2C
	[ProtoMember(6)]
	public long event_start_timestamp; // 0x30
	[ProtoMember(7)]
	public long event_end_timestamp; // 0x38

	// Methods

	// RVA: 0x40AFA14 Offset: 0x40AFA14 VA: 0x40AFA14
	public void .ctor() { }

	// RVA: 0x40AFA88 Offset: 0x40AFA88 VA: 0x40AFA88 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
