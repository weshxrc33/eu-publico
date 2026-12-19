// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BigEventTokenCompensationDesc : IMessage // TypeDefIndex: 11162
{

	// Fields
	[ProtoMember(1)]
	public ELimitedEvent.EventID event_id; // 0x10
	[ProtoMember(2)]
	public uint token_id; // 0x14
	[ProtoMember(3)]
	public uint limited_count; // 0x18
	[ProtoMember(4)]
	public uint limited_days; // 0x1C

	// Methods

	// RVA: 0x41B41F4 Offset: 0x41B41F4 VA: 0x41B41F4
	public void .ctor() { }

	// RVA: 0x41B41FC Offset: 0x41B41FC VA: 0x41B41FC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
