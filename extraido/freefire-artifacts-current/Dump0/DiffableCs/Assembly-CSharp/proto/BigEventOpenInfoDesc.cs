// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BigEventOpenInfoDesc : IMessage // TypeDefIndex: 10533
{

	// Fields
	[ProtoMember(1)]
	public ELimitedEvent.EventID event_id; // 0x10
	[ProtoMember(2)]
	public ELimitedEvent.EventState event_state; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string start_time; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string end_time; // 0x20
	[ProtoMember(5)]
	public uint start_timestamp; // 0x28
	[ProtoMember(6)]
	public uint end_timestamp; // 0x2C
	[ProtoMember(7)]
	public bool is_resend; // 0x30
	[DefaultValue("")]
	[ProtoMember(8)]
	public string resend_end_time; // 0x38
	[ProtoMember(9)]
	public uint resend_end_timestamp; // 0x40

	// Methods

	// RVA: 0x3FB7D48 Offset: 0x3FB7D48 VA: 0x3FB7D48
	public void .ctor() { }

	// RVA: 0x3FB7DCC Offset: 0x3FB7DCC VA: 0x3FB7DCC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
