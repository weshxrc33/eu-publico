// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class VirtualBrandClothes : IMessage // TypeDefIndex: 9162
{

	// Fields
	[ProtoMember(1)]
	public uint brand_id; // 0x10
	[ProtoMember(2)]
	public List<VirtualBrandClothesDesc> clothes; // 0x18

	// Methods

	// RVA: 0x3CADE84 Offset: 0x3CADE84 VA: 0x3CADE84
	public void .ctor() { }

	// RVA: 0x3CADF10 Offset: 0x3CADF10 VA: 0x3CADF10 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
