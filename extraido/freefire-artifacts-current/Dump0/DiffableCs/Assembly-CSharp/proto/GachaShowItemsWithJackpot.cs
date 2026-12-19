// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GachaShowItemsWithJackpot : IMessage // TypeDefIndex: 8223
{

	// Fields
	[ProtoMember(1)]
	public List<GachaShowItem> items; // 0x10
	[ProtoMember(2)]
	public uint jackpot; // 0x18

	// Methods

	// RVA: 0x3BAD030 Offset: 0x3BAD030 VA: 0x3BAD030
	public void .ctor() { }

	// RVA: 0x3BAD0BC Offset: 0x3BAD0BC VA: 0x3BAD0BC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
