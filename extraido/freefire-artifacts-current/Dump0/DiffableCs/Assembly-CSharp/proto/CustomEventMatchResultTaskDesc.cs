// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CustomEventMatchResultTaskDesc : IMessage // TypeDefIndex: 10541
{

	// Fields
	[ProtoMember(1)]
	public uint custom_event_id; // 0x10
	[ProtoMember(2)]
	public EActivity.SubType sub_type; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string event_mission_url; // 0x18

	// Methods

	// RVA: 0x3FB885C Offset: 0x3FB885C VA: 0x3FB885C
	public void .ctor() { }

	// RVA: 0x3FB88C0 Offset: 0x3FB88C0 VA: 0x3FB88C0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
