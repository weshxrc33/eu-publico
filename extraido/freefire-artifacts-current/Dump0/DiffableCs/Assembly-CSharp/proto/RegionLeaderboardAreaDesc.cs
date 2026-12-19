// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RegionLeaderboardAreaDesc // TypeDefIndex: 9507
{

	// Fields
	[ProtoMember(1)]
	public List<RegionLeaderboardAreaDesc.RegionDesc> region_area_desc; // 0x10

	// Methods

	// RVA: 0x3DAD144 Offset: 0x3DAD144 VA: 0x3DAD144
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class RegionDesc : IMessage // TypeDefIndex: 9506
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string region; // 0x10
	[ProtoMember(2)]
	public AreaLeaderboardSettingDesc settings; // 0x18
	[ProtoMember(3)]
	public List<LeaderboardAreaListDesc> areas; // 0x20

	// Methods

	// RVA: 0x3DAD1D0 Offset: 0x3DAD1D0 VA: 0x3DAD1D0
	public void .ctor() { }

	// RVA: 0x3DAD288 Offset: 0x3DAD288 VA: 0x3DAD288 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
