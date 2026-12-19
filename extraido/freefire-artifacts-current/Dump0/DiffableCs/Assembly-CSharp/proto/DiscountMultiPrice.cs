// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DiscountMultiPrice : IMessage // TypeDefIndex: 11111
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] prices; // 0x10

	// Methods

	// RVA: 0x41B1968 Offset: 0x41B1968 VA: 0x41B1968
	public void .ctor() { }

	// RVA: 0x41B1970 Offset: 0x41B1970 VA: 0x41B1970 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
