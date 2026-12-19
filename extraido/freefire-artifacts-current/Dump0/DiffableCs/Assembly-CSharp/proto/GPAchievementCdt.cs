// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GPAchievementCdt // TypeDefIndex: 11041
{

	// Fields
	[ProtoMember(1)]
	public EAchievement.CdtType cdt_type; // 0x10
	[ProtoMember(2)]
	public uint cdt_value; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public uint[] match_modes; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public uint[] game_modes; // 0x20
	[ProtoMember(5, IsPacked = true)]
	public uint[] map_ids; // 0x28
	[ProtoMember(6, IsPacked = true)]
	public uint[] group_modes; // 0x30
	[ProtoMember(7)]
	public List<AchievementPreCdt> pre_conditions; // 0x38

	// Methods

	// RVA: 0x40B0BCC Offset: 0x40B0BCC VA: 0x40B0BCC
	public void .ctor() { }
}
