// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClanLeaderboardAreaListDesc : IMessage // TypeDefIndex: 10332
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint from; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string name; // 0x18
	[ProtoMember(4)]
	public List<string> geos; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string desc; // 0x28
	[ProtoMember(6)]
	public uint level; // 0x30
	[ProtoMember(7)]
	public bool is_delete; // 0x34

	// Methods

	// RVA: 0x3DC2CF0 Offset: 0x3DC2CF0 VA: 0x3DC2CF0
	public void .ctor() { }

	// RVA: 0x3DC2DB8 Offset: 0x3DC2DB8 VA: 0x3DC2DB8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AreaLevel // TypeDefIndex: 10331
{

	// Fields
	public int value__; // 0x0
	public const ClanLeaderboardAreaListDesc.AreaLevel None = 0;
	public const ClanLeaderboardAreaListDesc.AreaLevel AreaLevelCountry = 1;
	public const ClanLeaderboardAreaListDesc.AreaLevel AreaLevelArea = 2;
	public const ClanLeaderboardAreaListDesc.AreaLevel AreaLevelCity = 3;
	public const ClanLeaderboardAreaListDesc.AreaLevel AreaLevelMax = 4;
}
