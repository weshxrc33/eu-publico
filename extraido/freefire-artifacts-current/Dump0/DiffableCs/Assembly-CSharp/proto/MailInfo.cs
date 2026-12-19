// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MailInfo : IMessage, IGameAssistItemData // TypeDefIndex: 6635
{

	// Fields
	[ProtoMember(1)]
	public ulong mail_id; // 0x10
	[ProtoMember(2)]
	public uint type; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string title; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string content; // 0x28
	[ProtoMember(5)]
	public MailSenderInfo sender_info; // 0x30
	[ProtoMember(6)]
	public MailAttachment attachment; // 0x38
	[ProtoMember(7)]
	public long receive_time; // 0x40
	[ProtoMember(8)]
	public EMail.Status status; // 0x48
	[ProtoMember(9)]
	public EMail.Source source; // 0x4C
	[ProtoMember(10)]
	public EMail.ActionType action_type; // 0x50
	[DefaultValue("")]
	[ProtoMember(11)]
	public string release_version; // 0x58
	[DefaultValue("")]
	[ProtoMember(12)]
	public string cdn_url; // 0x60
	[ProtoMember(13)]
	public uint go_pos; // 0x68
	[ProtoMember(14)]
	[DefaultValue("")]
	public string sub_go_pos; // 0x70
	[ProtoMember(15)]
	public long expire_time; // 0x78
	public string local_mail_id; // 0x80
	private ELobbyAssistDataType m_SubType; // 0x88
	private ulong m_AssistId; // 0x90
	private bool m_HasRead; // 0x98
	public bool HasAddDataToRead; // 0x99
	private bool m_NeedHideLine; // 0x9A

	// Properties
	public bool HasRead { get; set; }
	public bool NeedHideLine { get; set; }
	public ELobbyAssistDataType SubType { get; set; }
	public ulong Assist_Id { get; set; }

	// Methods

	// RVA: 0x3A8253C Offset: 0x3A8253C VA: 0x3A8253C
	public void .ctor() { }

	// RVA: 0x3A825E0 Offset: 0x3A825E0 VA: 0x3A825E0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }

	// RVA: 0x3A829AC Offset: 0x3A829AC VA: 0x3A829AC Slot: 11
	public bool get_HasRead() { }

	// RVA: 0x3A829B4 Offset: 0x3A829B4 VA: 0x3A829B4 Slot: 12
	public void set_HasRead(bool value) { }

	// RVA: 0x3A829BC Offset: 0x3A829BC VA: 0x3A829BC Slot: 9
	public bool get_NeedHideLine() { }

	// RVA: 0x3A829C4 Offset: 0x3A829C4 VA: 0x3A829C4 Slot: 10
	public void set_NeedHideLine(bool value) { }

	// RVA: 0x3A829CC Offset: 0x3A829CC VA: 0x3A829CC Slot: 7
	public ELobbyAssistDataType get_SubType() { }

	// RVA: 0x3A829D4 Offset: 0x3A829D4 VA: 0x3A829D4 Slot: 8
	public void set_SubType(ELobbyAssistDataType value) { }

	// RVA: 0x3A829DC Offset: 0x3A829DC VA: 0x3A829DC Slot: 5
	public ulong get_Assist_Id() { }

	// RVA: 0x3A829E4 Offset: 0x3A829E4 VA: 0x3A829E4 Slot: 6
	public void set_Assist_Id(ulong value) { }

	// RVA: 0x3A829EC Offset: 0x3A829EC VA: 0x3A829EC Slot: 14
	public bool CheckAssistStateIsFit(bool checkNewMessage) { }

	// RVA: 0x3A82A40 Offset: 0x3A82A40 VA: 0x3A82A40 Slot: 13
	public bool CheckCanAddToList() { }

	// RVA: 0x3A82BA0 Offset: 0x3A82BA0 VA: 0x3A82BA0 Slot: 15
	public void AddDataToViewList(uint index, List<IGameAssistItemData> list) { }
}
