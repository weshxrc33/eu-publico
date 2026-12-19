// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClanAreaLeaderboardDescRes // TypeDefIndex: 8029
{

	// Fields
	[ProtoMember(4)]
	public List<GuildWarLeaderboardAwardDesc> awards; // 0x10
	[ProtoMember(5)]
	public List<GuildWarLeaderboardTitleDesc> titles; // 0x18
	[ProtoMember(6)]
	public List<CSClanAreaLeaderboardDescRes.RegionDesc> region_desc; // 0x20

	// Methods

	// RVA: 0x3BA4130 Offset: 0x3BA4130 VA: 0x3BA4130
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class RegionDesc : IMessage // TypeDefIndex: 8028
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string region; // 0x10
	[ProtoMember(2)]
	public ClanLeaderboardSettingsDesc settings; // 0x18
	[ProtoMember(3)]
	public List<ClanLeaderboardAreaListDesc> areas; // 0x20
	[ProtoMember(4)]
	public List<ClanAreaLeaderboardDesc> leaderboards; // 0x28

	// Methods

	// RVA: 0x3BA4264 Offset: 0x3BA4264 VA: 0x3BA4264
	public void .ctor() { }

	// RVA: 0x3BA4370 Offset: 0x3BA4370 VA: 0x3BA4370 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
