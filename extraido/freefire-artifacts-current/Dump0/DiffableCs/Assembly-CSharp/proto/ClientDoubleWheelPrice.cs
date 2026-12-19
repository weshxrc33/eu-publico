// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClientDoubleWheelPrice : IMessage // TypeDefIndex: 8222
{

	// Fields
	[ProtoMember(1)]
	public uint round; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] prices; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] discount_prices; // 0x20

	// Methods

	// RVA: 0x3BACEFC Offset: 0x3BACEFC VA: 0x3BACEFC
	public void .ctor() { }

	// RVA: 0x3BACF04 Offset: 0x3BACF04 VA: 0x3BACF04 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
