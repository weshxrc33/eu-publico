// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BigEventActivityTipsDesc : IMessage // TypeDefIndex: 11148
{

	// Fields
	[ProtoMember(1)]
	public ELimitedEvent.EventID event_id; // 0x10
	[ProtoMember(2)]
	public uint bubble_type; // 0x14
	[ProtoMember(3)]
	public uint activity_type; // 0x18
	[ProtoMember(4)]
	public uint activity_id; // 0x1C
	[ProtoMember(5)]
	public uint percent; // 0x20
	[ProtoMember(6)]
	public uint priority; // 0x24
	[DefaultValue("")]
	[ProtoMember(7)]
	public string tips; // 0x28

	// Methods

	// RVA: 0x41B35C8 Offset: 0x41B35C8 VA: 0x41B35C8
	public void .ctor() { }

	// RVA: 0x41B362C Offset: 0x41B362C VA: 0x41B362C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
