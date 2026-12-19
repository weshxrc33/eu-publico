// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class VipCardDesc : IMessage // TypeDefIndex: 10727
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public EVipCard.VipCardType type; // 0x14
	[ProtoMember(3)]
	public uint percent; // 0x18
	[ProtoMember(4)]
	public uint card_worth; // 0x1C

	// Methods

	// RVA: 0x3FBEA28 Offset: 0x3FBEA28 VA: 0x3FBEA28
	public void .ctor() { }

	// RVA: 0x3FBEA30 Offset: 0x3FBEA30 VA: 0x3FBEA30 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
