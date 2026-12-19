// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class TextMsgReq // TypeDefIndex: 1630
{

	// Fields
	[ProtoMember(1)]
	public ulong sender_id; // 0x10
	[ProtoMember(2)]
	public ulong channel_id; // 0x18
	[ProtoMember(3)]
	public uint channel_type; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string content; // 0x28
	[ProtoMember(5)]
	public ulong send_at; // 0x30
	[ProtoMember(6)]
	public ulong group_id; // 0x38
	[ProtoMember(7)]
	public EChannel.MsgType msg_type; // 0x40
	[DefaultValue("")]
	[ProtoMember(8)]
	public string extra_info; // 0x48
	[ProtoMember(9)]
	public BriefProfile profile; // 0x50
	[ProtoMember(10)]
	[DefaultValue("")]
	public string channel_lang; // 0x58
	[ProtoMember(12)]
	public bool is_sixthb_distributor; // 0x60
	[ProtoMember(13)]
	public ExternalIconInfo external_icon_info; // 0x68
	[ProtoMember(14)]
	public LeaderboardTitleInfo leaderboard_titles; // 0x70
	[ProtoMember(16)]
	public ulong message_id; // 0x78
	[DefaultValue("")]
	[ProtoMember(17)]
	public string original_content; // 0x80
	[ProtoMember(18)]
	public bool is_seventhb_distributor; // 0x88
	[ProtoMember(19)]
	public bool is_eighthb_distributor; // 0x89
	[ProtoMember(20)]
	public AntiAddictionAgeAuthInfo br_auth_info; // 0x90
	[ProtoMember(21)]
	public GuardianTextChatSetting br_text_chat_setting; // 0x98
	[ProtoMember(22)]
	[DefaultValue("")]
	public string target_age_type; // 0xA0
	[ProtoMember(23)]
	public AntiAddictionAgeAuthInfo tr_auth_info; // 0xA8
	[ProtoMember(24)]
	public GuardianTextChatSetting tr_text_chat_setting; // 0xB0
	[ProtoMember(25)]
	public uint sub_msg_type; // 0xB8
	[ProtoMember(26)]
	public uint external_type; // 0xBC
	[ProtoMember(27)]
	public byte[] gin_data; // 0xC0

	// Methods

	// RVA: 0x2200F28 Offset: 0x2200F28 VA: 0x2200F28
	public void .ctor() { }
}
