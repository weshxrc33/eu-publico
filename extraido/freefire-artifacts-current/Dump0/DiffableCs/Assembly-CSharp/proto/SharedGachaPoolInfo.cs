// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SharedGachaPoolInfo // TypeDefIndex: 10049
{

	// Fields
	[ProtoMember(1)]
	public ulong shared_gacha_id; // 0x10
	[ProtoMember(2)]
	public uint chest_id; // 0x18
	[ProtoMember(3)]
	public uint chest_sub_id; // 0x1C
	[ProtoMember(4)]
	public uint pool_version; // 0x20
	[ProtoMember(5)]
	public List<SharedGachaPoolItemInfo> pool_item_list; // 0x28
	[ProtoMember(6)]
	public uint account_count; // 0x30
	[ProtoMember(7)]
	public uint online_count; // 0x34
	[ProtoMember(8)]
	public float pity_item_init_prob; // 0x38
	[ProtoMember(9)]
	public float pity_item_current_prob; // 0x3C

	// Methods

	// RVA: 0x3DB9BA8 Offset: 0x3DB9BA8 VA: 0x3DB9BA8
	public void .ctor() { }
}
