// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ShowBooyahDay24BDimensionNtf // TypeDefIndex: 1876
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public List<DimensionInfo> self_infos; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] choose_dimension_ids; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string title; // 0x28

	// Methods

	// RVA: 0x220946C Offset: 0x220946C VA: 0x220946C
	public void .ctor() { }
}
