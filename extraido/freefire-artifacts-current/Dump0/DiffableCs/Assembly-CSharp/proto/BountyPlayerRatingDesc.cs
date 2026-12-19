// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BountyPlayerRatingDesc // TypeDefIndex: 10543
{

	// Fields
	[ProtoMember(1)]
	public uint type_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string failed_title_key; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string failed_comment_key; // 0x20
	[ProtoMember(4)]
	public uint threshold_of_a; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string a_title_key; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string a_comment_key; // 0x38
	[ProtoMember(7)]
	public uint threshold_of_s; // 0x40
	[DefaultValue("")]
	[ProtoMember(8)]
	public string s_title_key; // 0x48
	[ProtoMember(9)]
	[DefaultValue("")]
	public string s_comment_key; // 0x50
	[ProtoMember(10)]
	public uint threshold_of_ss; // 0x58
	[DefaultValue("")]
	[ProtoMember(11)]
	public string ss_title_key; // 0x60
	[ProtoMember(12)]
	[DefaultValue("")]
	public string ss_comment_key; // 0x68
	[ProtoMember(13)]
	public uint threshold_of_sss; // 0x70
	[DefaultValue("")]
	[ProtoMember(14)]
	public string sss_title_key; // 0x78
	[DefaultValue("")]
	[ProtoMember(15)]
	public string sss_comment_key; // 0x80

	// Methods

	// RVA: 0x3FB89DC Offset: 0x3FB89DC VA: 0x3FB89DC
	public void .ctor() { }
}
