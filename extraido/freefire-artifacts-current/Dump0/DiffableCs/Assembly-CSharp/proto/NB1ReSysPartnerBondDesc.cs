// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NB1ReSysPartnerBondDesc // TypeDefIndex: 10925
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint partner_type1; // 0x14
	[ProtoMember(3)]
	public uint partner_type2; // 0x18
	[ProtoMember(4)]
	public uint partner_type3; // 0x1C
	[ProtoMember(5)]
	[DefaultValue("")]
	public string bond_name; // 0x20
	[DefaultValue("")]
	[ProtoMember(6)]
	public string bond_dialogue; // 0x28
	[DefaultValue("")]
	[ProtoMember(7)]
	public string uifx_res_id; // 0x30
	[DefaultValue("")]
	[ProtoMember(8)]
	public string voice_res_id; // 0x38

	// Methods

	// RVA: 0x40ABD5C Offset: 0x40ABD5C VA: 0x40ABD5C
	public void .ctor() { }
}
