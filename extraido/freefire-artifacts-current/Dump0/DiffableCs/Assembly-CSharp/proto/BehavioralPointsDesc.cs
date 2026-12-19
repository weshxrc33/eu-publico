// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BehavioralPointsDesc : IMessage // TypeDefIndex: 10379
{

	// Fields
	[ProtoMember(1)]
	public uint verbal_abuse_b_count; // 0x10
	[ProtoMember(2)]
	public uint verbal_abuse_c_count; // 0x14
	[ProtoMember(3)]
	public uint like_a_count; // 0x18
	[ProtoMember(4)]
	public uint credit_reduce_a_count; // 0x1C
	[ProtoMember(5)]
	public uint credit_reduce_b_count; // 0x20
	[ProtoMember(6)]
	public uint credit_reduce_c_count; // 0x24
	[ProtoMember(7)]
	public int compensation_points_reduce_rate_c; // 0x28
	[ProtoMember(8)]
	public int br_rank_points_reduce_rate_c; // 0x2C
	[ProtoMember(9)]
	public int compensation_points_reduce_rate_d; // 0x30
	[ProtoMember(10)]
	public int br_rank_points_reduce_rate_d; // 0x34
	[ProtoMember(11)]
	public uint behavior_result_punishment_c; // 0x38
	[ProtoMember(12)]
	public uint behavior_result_punishment_d; // 0x3C
	[ProtoMember(13, IsPacked = true)]
	public uint[] verbal_abuse_count_arr; // 0x40
	[ProtoMember(14, IsPacked = true)]
	public uint[] like_count_arr; // 0x48
	[ProtoMember(15, IsPacked = true)]
	public uint[] credit_reduce_count_arr; // 0x50
	[ProtoMember(16)]
	public int compensation_points_reduce_rate_a; // 0x58
	[ProtoMember(17)]
	public int br_rank_points_reduce_rate_a; // 0x5C
	[ProtoMember(18)]
	public bool mic_off_b; // 0x60
	[ProtoMember(19)]
	public bool mic_off_c; // 0x61
	[ProtoMember(20)]
	public int br_rank_points_limit; // 0x64
	[ProtoMember(21)]
	public int compensation_points_limit; // 0x68
	[ProtoMember(22)]
	public bool ban_voice_d; // 0x6C
	[ProtoMember(23)]
	public uint friendly_a_count; // 0x70
	[ProtoMember(24, IsPacked = true)]
	public uint[] friendly_a_count_arr; // 0x78
	[ProtoMember(25)]
	public bool mic_off_pre_match_teammate; // 0x80

	// Methods

	// RVA: 0x3EBE764 Offset: 0x3EBE764 VA: 0x3EBE764
	public void .ctor() { }

	// RVA: 0x3EBE76C Offset: 0x3EBE76C VA: 0x3EBE76C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
