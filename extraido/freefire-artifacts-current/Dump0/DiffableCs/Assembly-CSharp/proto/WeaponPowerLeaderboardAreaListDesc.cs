// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WeaponPowerLeaderboardAreaListDesc : IMessage // TypeDefIndex: 10845
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint from; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string name; // 0x18
	[ProtoMember(4)]
	public List<string> geos; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string desc; // 0x28
	[ProtoMember(6)]
	public uint level; // 0x30

	// Methods

	// RVA: 0x40A713C Offset: 0x40A713C VA: 0x40A713C
	public void .ctor() { }

	// RVA: 0x40A7204 Offset: 0x40A7204 VA: 0x40A7204 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AreaLevel // TypeDefIndex: 10844
{

	// Fields
	public int value__; // 0x0
	public const WeaponPowerLeaderboardAreaListDesc.AreaLevel None = 0;
	public const WeaponPowerLeaderboardAreaListDesc.AreaLevel AreaLevelCountry = 1;
	public const WeaponPowerLeaderboardAreaListDesc.AreaLevel AreaLevelArea = 2;
	public const WeaponPowerLeaderboardAreaListDesc.AreaLevel AreaLevelCity = 3;
	public const WeaponPowerLeaderboardAreaListDesc.AreaLevel AreaLevelMax = 4;
}
