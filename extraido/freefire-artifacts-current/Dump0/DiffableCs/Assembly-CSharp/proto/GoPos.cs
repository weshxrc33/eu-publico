// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GoPos : IMessage // TypeDefIndex: 10355
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(3)]
	[DefaultValue("")]
	public string go_pos; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string sub_pos; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string go_pos2; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string sub_pos2; // 0x30
	[ProtoMember(7)]
	public uint start_time_stamp; // 0x38
	[ProtoMember(8)]
	public uint end_time_stamp; // 0x3C
	[ProtoMember(9)]
	public uint type; // 0x40

	// Methods

	// RVA: 0x3EBCA9C Offset: 0x3EBCA9C VA: 0x3EBCA9C
	public void .ctor() { }

	// RVA: 0x3EBCB30 Offset: 0x3EBCB30 VA: 0x3EBCB30 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
