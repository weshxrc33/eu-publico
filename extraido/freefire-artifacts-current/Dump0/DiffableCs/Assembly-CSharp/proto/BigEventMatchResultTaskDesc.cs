// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BigEventMatchResultTaskDesc : IMessage // TypeDefIndex: 10538
{

	// Fields
	[ProtoMember(1)]
	public ELimitedEvent.EventID event_id; // 0x10
	[ProtoMember(2)]
	public EActivity.SubType sub_type; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string event_mission_url; // 0x18

	// Methods

	// RVA: 0x3FB86EC Offset: 0x3FB86EC VA: 0x3FB86EC
	public void .ctor() { }

	// RVA: 0x3FB8750 Offset: 0x3FB8750 VA: 0x3FB8750 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
