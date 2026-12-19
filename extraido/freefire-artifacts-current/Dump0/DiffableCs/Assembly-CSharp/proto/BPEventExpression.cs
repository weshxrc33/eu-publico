// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BPEventExpression : IMessage // TypeDefIndex: 10392
{

	// Fields
	[ProtoMember(1)]
	public uint ep_event_id; // 0x10
	[ProtoMember(2)]
	public uint token_id1; // 0x14
	[ProtoMember(3)]
	public uint go_pos1; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string sub_go_pos1; // 0x20
	[ProtoMember(5)]
	public uint token_id2; // 0x28
	[ProtoMember(6)]
	public uint go_pos2; // 0x2C
	[ProtoMember(7)]
	[DefaultValue("")]
	public string sub_go_pos2; // 0x30

	// Methods

	// RVA: 0x3EC0148 Offset: 0x3EC0148 VA: 0x3EC0148
	public void .ctor() { }

	// RVA: 0x3EC01BC Offset: 0x3EC01BC VA: 0x3EC01BC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
