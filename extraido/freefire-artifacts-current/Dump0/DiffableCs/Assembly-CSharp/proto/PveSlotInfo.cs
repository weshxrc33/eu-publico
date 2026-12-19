// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PveSlotInfo : IMessage // TypeDefIndex: 7212
{

	// Fields
	[ProtoMember(1)]
	public uint index; // 0x10
	[ProtoMember(2)]
	public uint skin_id; // 0x14

	// Methods

	// RVA: 0x3A8E074 Offset: 0x3A8E074 VA: 0x3A8E074
	public void .ctor() { }

	// RVA: 0x3A8E07C Offset: 0x3A8E07C VA: 0x3A8E07C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
