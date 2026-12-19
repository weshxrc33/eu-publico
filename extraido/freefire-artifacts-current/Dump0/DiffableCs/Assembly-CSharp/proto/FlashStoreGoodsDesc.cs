// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FlashStoreGoodsDesc // TypeDefIndex: 10422
{

	// Fields
	[ProtoMember(1)]
	public uint flash_store_id; // 0x10
	[ProtoMember(2)]
	public uint store_id; // 0x14
	[ProtoMember(3)]
	public uint sort_id; // 0x18
	[ProtoMember(4)]
	public uint item_type; // 0x1C
	[ProtoMember(5)]
	public uint item_id; // 0x20
	[ProtoMember(6)]
	public uint item_num; // 0x24
	[ProtoMember(7)]
	public uint item_duration; // 0x28
	[ProtoMember(8)]
	public uint type_override; // 0x2C
	[ProtoMember(9)]
	public uint gem_price; // 0x30
	[ProtoMember(10)]
	public uint flash_gem_price; // 0x34
	[ProtoMember(11)]
	public long added_time; // 0x38
	[ProtoMember(12)]
	public long expire_time; // 0x40
	[ProtoMember(13)]
	public uint tag_type; // 0x48
	[ProtoMember(14)]
	public uint limited_purchase_times; // 0x4C
	[ProtoMember(15)]
	public bool is_recommended; // 0x50

	// Methods

	// RVA: 0x3EC3D9C Offset: 0x3EC3D9C VA: 0x3EC3D9C
	public void .ctor() { }
}
