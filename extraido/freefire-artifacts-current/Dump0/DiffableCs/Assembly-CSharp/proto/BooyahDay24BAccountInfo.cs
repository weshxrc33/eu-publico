// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BooyahDay24BAccountInfo // TypeDefIndex: 9486
{

	// Fields
	[ProtoMember(1)]
	public List<BooyahDay24BDimensionInfo> self_infos; // 0x10
	[ProtoMember(2)]
	public List<BooyahDay24BDimensionInfo> useable_infos; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] dimension_choose_ids; // 0x20
	[ProtoMember(4)]
	public uint br_max_star; // 0x28
	[ProtoMember(5)]
	public uint br_cur_star; // 0x2C
	[ProtoMember(6)]
	public uint cs_max_star; // 0x30
	[ProtoMember(7)]
	public uint cs_cur_star; // 0x34
	[ProtoMember(8)]
	public bool br_star_claimed; // 0x38
	[ProtoMember(9)]
	public bool cs_star_claimed; // 0x39
	[ProtoMember(10)]
	[DefaultValue("")]
	public string title; // 0x40
	[ProtoMember(11)]
	public bool is_title_actived; // 0x48

	// Methods

	// RVA: 0x3DACB20 Offset: 0x3DACB20 VA: 0x3DACB20
	public void .ctor() { }
}
