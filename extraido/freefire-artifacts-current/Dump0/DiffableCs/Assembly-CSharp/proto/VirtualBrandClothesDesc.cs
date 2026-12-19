// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class VirtualBrandClothesDesc : IMessage // TypeDefIndex: 10252
{

	// Fields
	[ProtoMember(1)]
	public uint brand_id; // 0x10
	[ProtoMember(2)]
	public uint vb_set_id; // 0x14
	[ProtoMember(3)]
	public uint sort_id; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string clothes_pic; // 0x20
	[ProtoMember(5)]
	public uint collection_value; // 0x28
	[ProtoMember(6)]
	public bool is_new; // 0x2C
	[ProtoMember(7)]
	public long pre_start_time_stamp; // 0x30
	[ProtoMember(8)]
	public long pre_end_time_stamp; // 0x38
	[ProtoMember(9)]
	public uint bundle_id; // 0x40
	[ProtoMember(10)]
	public uint tab_type; // 0x44
	[DefaultValue("")]
	[ProtoMember(13)]
	public string clothes_warm_pic; // 0x48

	// Methods

	// RVA: 0x3DBD960 Offset: 0x3DBD960 VA: 0x3DBD960
	public void .ctor() { }

	// RVA: 0x3DBD9D4 Offset: 0x3DBD9D4 VA: 0x3DBD9D4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
