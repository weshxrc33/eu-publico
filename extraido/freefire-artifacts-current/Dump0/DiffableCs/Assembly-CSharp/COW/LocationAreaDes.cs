// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LocationAreaDes // TypeDefIndex: 24524
{

	// Fields
	public uint id; // 0x10
	public uint from; // 0x14
	public string name; // 0x18
	public List<string> geos; // 0x20
	public string desc; // 0x28
	public uint level; // 0x30

	// Methods

	// RVA: 0x442C13C Offset: 0x442C13C VA: 0x442C13C
	public void .ctor() { }

	[IDTag(1)]
	// RVA: 0x442C204 Offset: 0x442C204 VA: 0x442C204
	public static LocationAreaDes op_Implicit(LeaderboardAreaListDesc target) { }

	[IDTag(0)]
	// RVA: 0x442C2E4 Offset: 0x442C2E4 VA: 0x442C2E4
	public static LocationAreaDes op_Implicit(ClanLeaderboardAreaListDesc target) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum AreaLevel // TypeDefIndex: 24523
{

	// Fields
	public int value__; // 0x0
	public const LocationAreaDes.AreaLevel None = 0;
	public const LocationAreaDes.AreaLevel AreaLevelCountry = 1;
	public const LocationAreaDes.AreaLevel AreaLevelArea = 2;
	public const LocationAreaDes.AreaLevel AreaLevelCity = 3;
	public const LocationAreaDes.AreaLevel AreaLevelMax = 4;
}
