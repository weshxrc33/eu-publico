// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RoleDebrisPurchaseDesc : IMessage // TypeDefIndex: 10549
{

	// Fields
	[ProtoMember(1)]
	public uint debris_id; // 0x10
	[ProtoMember(2)]
	public uint purchase_count; // 0x14
	[ProtoMember(3)]
	public uint gold_price; // 0x18
	[ProtoMember(4)]
	public uint diamond_price; // 0x1C

	// Methods

	// RVA: 0x3FB8D28 Offset: 0x3FB8D28 VA: 0x3FB8D28
	public void .ctor() { }

	// RVA: 0x3FB8D30 Offset: 0x3FB8D30 VA: 0x3FB8D30 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
