// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WinterLand25BDreamWordDesc // TypeDefIndex: 11018
{

	// Fields
	[ProtoMember(1)]
	public uint dream_stage; // 0x10
	[ProtoMember(2)]
	public List<WinterLand25BDreamWordDesc.TagInfo> tag_list; // 0x18

	// Methods

	// RVA: 0x40AFF50 Offset: 0x40AFF50 VA: 0x40AFF50
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class TagInfo // TypeDefIndex: 11017
{

	// Fields
	[ProtoMember(1)]
	public uint tag; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string tag_name; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string tag_icon; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string tag_res_id; // 0x28
	[ProtoMember(5)]
	public uint tag_type; // 0x30
	[ProtoMember(6)]
	public uint tag_weight; // 0x34
	[ProtoMember(7)]
	[DefaultValue("")]
	public string tag_effect; // 0x38
	[DefaultValue("")]
	[ProtoMember(8)]
	public string label_color; // 0x40

	// Methods

	// RVA: 0x40AFFDC Offset: 0x40AFFDC VA: 0x40AFFDC
	public void .ctor() { }
}
