// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ReportFeedbackNtf // TypeDefIndex: 1693
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string nickname; // 0x10
	[ProtoMember(2)]
	public List<PunishRecord> punish_records; // 0x18
	[ProtoMember(3)]
	public uint current_credit_score; // 0x20
	[ProtoMember(4)]
	public bool is_success; // 0x24
	[ProtoMember(5)]
	public uint head_pic; // 0x28
	[ProtoMember(6)]
	public ExternalIconInfo external_icon_info; // 0x30

	// Methods

	// RVA: 0x2201C04 Offset: 0x2201C04 VA: 0x2201C04
	public void .ctor() { }
}
