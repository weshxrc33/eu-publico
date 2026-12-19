// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BigEventProcessSettingDesc // TypeDefIndex: 10534
{

	// Fields
	[ProtoMember(1)]
	public ELimitedEvent.EventID event_id; // 0x10
	[ProtoMember(2)]
	public ELimitedEvent.ProcessType process_type; // 0x14
	[ProtoMember(3)]
	public uint process_id; // 0x18
	[ProtoMember(4)]
	public ulong start_value; // 0x20
	[ProtoMember(5)]
	public ulong end_value; // 0x28
	[ProtoMember(6)]
	public uint time_span; // 0x30
	[ProtoMember(7)]
	public uint lower_bound; // 0x34
	[ProtoMember(8)]
	public uint upper_bound; // 0x38

	// Methods

	// RVA: 0x3FB7F48 Offset: 0x3FB7F48 VA: 0x3FB7F48
	public void .ctor() { }
}
