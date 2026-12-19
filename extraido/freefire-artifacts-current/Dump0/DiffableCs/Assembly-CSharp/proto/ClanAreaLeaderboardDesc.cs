// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClanAreaLeaderboardDesc : IMessage // TypeDefIndex: 10334
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public int main_type; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public uint[] area_ids; // 0x18
	[ProtoMember(6)]
	public uint award_id; // 0x20
	[ProtoMember(7)]
	public uint award_cycle_type; // 0x24
	[ProtoMember(8)]
	public long award_offset_sec; // 0x28
	[ProtoMember(9)]
	public uint size; // 0x30
	[ProtoMember(10)]
	public uint leader_board_type; // 0x34
	[ProtoMember(11)]
	public uint starting_score; // 0x38
	[DefaultValue("")]
	[ProtoMember(12)]
	public string desc; // 0x40
	[ProtoMember(13)]
	public uint estimate_score; // 0x48

	// Methods

	// RVA: 0x3DC2FC0 Offset: 0x3DC2FC0 VA: 0x3DC2FC0
	public void .ctor() { }

	// RVA: 0x3DC3024 Offset: 0x3DC3024 VA: 0x3DC3024 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AwardCycleType // TypeDefIndex: 10333
{

	// Fields
	public int value__; // 0x0
	public const ClanAreaLeaderboardDesc.AwardCycleType AwardCycleNone = 0;
	public const ClanAreaLeaderboardDesc.AwardCycleType AwardCycleMonth = 1;
	public const ClanAreaLeaderboardDesc.AwardCycleType AwardCycleWeek = 2;
	public const ClanAreaLeaderboardDesc.AwardCycleType AwardCycleDebug = 3;
}
