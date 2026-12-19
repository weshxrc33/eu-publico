// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ReportChatReq // TypeDefIndex: 1646
{

	// Fields
	[ProtoMember(1)]
	public ulong target_account_id; // 0x10
	[ProtoMember(2)]
	public uint reason; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string message; // 0x20
	[ProtoMember(4)]
	public List<string> message_list; // 0x28
	[ProtoMember(5)]
	public uint channel_type; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string reporter_age_type; // 0x38
	[DefaultValue("")]
	[ProtoMember(7)]
	public string target_age_type; // 0x40

	// Methods

	// RVA: 0x22011F4 Offset: 0x22011F4 VA: 0x22011F4
	public void .ctor() { }
}
