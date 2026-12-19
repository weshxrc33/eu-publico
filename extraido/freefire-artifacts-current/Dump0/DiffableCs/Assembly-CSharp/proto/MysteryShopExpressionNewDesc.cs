// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MysteryShopExpressionNewDesc : IMessage // TypeDefIndex: 10446
{

	// Fields
	[ProtoMember(1)]
	public uint mystery_shop_id; // 0x10
	[ProtoMember(2)]
	public long start_timestamp; // 0x18
	[ProtoMember(3)]
	public long end_timestamp; // 0x20

	// Methods

	// RVA: 0x3EC5944 Offset: 0x3EC5944 VA: 0x3EC5944
	public void .ctor() { }

	// RVA: 0x3EC594C Offset: 0x3EC594C VA: 0x3EC594C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
