// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ReportMailInfo // TypeDefIndex: 6640
{

	// Fields
	[ProtoMember(1)]
	public ulong report_mail_id; // 0x10
	[ProtoMember(2)]
	public EMail.ReportMailType report_mail_type; // 0x18
	[ProtoMember(5)]
	public ReportInfo report_info; // 0x20
	[ProtoMember(7)]
	public long receive_time; // 0x28
	[ProtoMember(8)]
	public EMail.Status status; // 0x30
	[ProtoMember(9)]
	[DefaultValue("")]
	public string release_version; // 0x38
	[ProtoMember(10)]
	public MailAttachment attachment; // 0x40

	// Methods

	// RVA: 0x3A82F98 Offset: 0x3A82F98 VA: 0x3A82F98
	public void .ctor() { }
}
