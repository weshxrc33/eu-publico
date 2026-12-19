// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SASysModeMatchData // TypeDefIndex: 10165
{

	// Fields
	[ProtoMember(1)]
	public uint gold_medal_count; // 0x10
	[ProtoMember(2)]
	public uint silver_medal_count; // 0x14
	[ProtoMember(3)]
	public uint win_count; // 0x18
	[ProtoMember(4)]
	public uint kills; // 0x1C
	[ProtoMember(5)]
	public uint assists; // 0x20
	[ProtoMember(6)]
	public uint headshot_count; // 0x24
	[ProtoMember(7)]
	public List<SASysModeMatchData.BadgeData> badge_event_achievements; // 0x28
	[ProtoMember(8)]
	public List<SASysModeMatchData.BadgeData> badge_ingame_achievements; // 0x30
	[ProtoMember(9)]
	public uint revival_count; // 0x38

	// Methods

	// RVA: 0x3DBB4C0 Offset: 0x3DBB4C0 VA: 0x3DBB4C0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class BadgeData // TypeDefIndex: 10164
{

	// Fields
	[ProtoMember(1)]
	public uint achievement_id; // 0x10
	[ProtoMember(2)]
	public uint count; // 0x14

	// Methods

	// RVA: 0x3DBB570 Offset: 0x3DBB570 VA: 0x3DBB570
	public void .ctor() { }
}
