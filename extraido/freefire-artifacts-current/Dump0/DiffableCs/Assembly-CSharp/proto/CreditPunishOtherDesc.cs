// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CreditPunishOtherDesc // TypeDefIndex: 10760
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public ECreditScore.PunishOtherType punish_type; // 0x14
	[ProtoMember(3)]
	public ulong sub_type; // 0x18
	[ProtoMember(4)]
	[ProtoMap]
	public Dictionary<uint, bool> trigger_behaviors; // 0x20
	[ProtoMember(5)]
	public uint punish_check_time; // 0x28
	[ProtoMember(6)]
	public long punish_duration; // 0x30
	[ProtoMember(7)]
	public long check_cycle_duration; // 0x38
	[ProtoMember(9)]
	public uint match_mode; // 0x40

	// Methods

	// RVA: 0x3FC1040 Offset: 0x3FC1040 VA: 0x3FC1040
	public void .ctor() { }
}
