// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AchievementSeasonYearDesc // TypeDefIndex: 10775
{

	// Fields
	[ProtoMember(1)]
	public uint season_year_id; // 0x10
	[ProtoMember(2)]
	public long season_year_start; // 0x18
	[ProtoMember(3)]
	public long season_year_end; // 0x20
	[ProtoMember(4)]
	public bool is_expired; // 0x28
	[ProtoMember(5)]
	public uint year; // 0x2C

	// Methods

	// RVA: 0x3FC1C2C Offset: 0x3FC1C2C VA: 0x3FC1C2C
	public void .ctor() { }
}
