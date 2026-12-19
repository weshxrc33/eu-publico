// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSFFVoiceReportReq // TypeDefIndex: 9046
{

	// Fields
	[ProtoMember(1)]
	public ulong report_action_id; // 0x10
	[ProtoMember(2)]
	public uint behavior_rule_id; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public ulong[] reporter_account_ids; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public ulong[] need_noti_account_ids; // 0x28
	[ProtoMember(5)]
	public long mute_mic_expire_time; // 0x30
	[ProtoMember(6)]
	public ulong match_id; // 0x38
	[ProtoMember(7)]
	public long match_create_time; // 0x40
	[ProtoMember(8)]
	public long report_time; // 0x48

	// Methods

	// RVA: 0x3CA9DB8 Offset: 0x3CA9DB8 VA: 0x3CA9DB8
	public void .ctor() { }
}
