// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WeaponPowerLeaderboardTitleDesc : IMessage // TypeDefIndex: 10849
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint leaderboard_type; // 0x14
	[ProtoMember(3)]
	public uint title_type; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string name; // 0x20

	// Methods

	// RVA: 0x40A7720 Offset: 0x40A7720 VA: 0x40A7720
	public void .ctor() { }

	// RVA: 0x40A7784 Offset: 0x40A7784 VA: 0x40A7784 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
