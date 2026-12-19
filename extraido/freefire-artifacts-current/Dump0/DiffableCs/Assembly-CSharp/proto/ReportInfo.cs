// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ReportInfo // TypeDefIndex: 6639
{

	// Fields
	[ProtoMember(1)]
	public ulong offender_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string offender_nickname; // 0x18
	[ProtoMember(3)]
	public List<PunishRecord> punish_records; // 0x20
	[ProtoMember(4)]
	public ulong match_id; // 0x28
	[ProtoMember(5)]
	public long match_create_time; // 0x30
	[ProtoMember(6)]
	public long report_time; // 0x38
	[ProtoMember(7)]
	public long mute_mic_expire_time; // 0x40
	[ProtoMember(8)]
	public uint mute_mic_duration; // 0x48
	[ProtoMember(9)]
	public uint cs_compensation_points; // 0x4C

	// Methods

	// RVA: 0x3A82EE0 Offset: 0x3A82EE0 VA: 0x3A82EE0
	public void .ctor() { }
}
