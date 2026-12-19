// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopTagMatchDesc // TypeDefIndex: 10692
{

	// Fields
	[ProtoMember(1)]
	public uint type_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string language; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] tags; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public uint[] recommend_maps; // 0x28
	[ProtoMember(5)]
	public uint sort_id; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string title; // 0x38
	[DefaultValue("")]
	[ProtoMember(7)]
	public string desc; // 0x40
	[ProtoMember(8)]
	[DefaultValue("")]
	public string cdn_url; // 0x48
	[ProtoMember(9)]
	public bool is_new; // 0x50
	[ProtoMember(10)]
	public bool force_resource_download; // 0x51
	[ProtoMember(11)]
	public List<string> workshop_codes; // 0x58

	// Methods

	// RVA: 0x3FBDD78 Offset: 0x3FBDD78 VA: 0x3FBDD78
	public void .ctor() { }
}
