// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FittingSlot // TypeDefIndex: 7841
{

	// Fields
	[ProtoMember(1)]
	public uint slot_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] item_ids; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] invalid_item_ids; // 0x20

	// Methods

	// RVA: 0x3B9B500 Offset: 0x3B9B500 VA: 0x3B9B500
	public void .ctor() { }
}
