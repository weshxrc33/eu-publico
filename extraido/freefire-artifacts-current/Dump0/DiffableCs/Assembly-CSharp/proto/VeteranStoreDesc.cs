// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class VeteranStoreDesc : IMessage // TypeDefIndex: 10876
{

	// Fields
	[ProtoMember(1)]
	public uint pool; // 0x10
	[ProtoMember(2)]
	public uint sort; // 0x14
	[ProtoMember(3)]
	public uint award_id; // 0x18
	[ProtoMember(4)]
	public uint award_num; // 0x1C
	[ProtoMember(5)]
	public uint coins_price; // 0x20
	[ProtoMember(6)]
	public uint gems_price; // 0x24
	[ProtoMember(7)]
	public uint limited_purchase_times; // 0x28
	[ProtoMember(8)]
	public uint purchase_times; // 0x2C
	[ProtoMember(9)]
	public uint award_time; // 0x30

	// Methods

	// RVA: 0x40A8F30 Offset: 0x40A8F30 VA: 0x40A8F30
	public void .ctor() { }

	// RVA: 0x40A8F38 Offset: 0x40A8F38 VA: 0x40A8F38 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
