// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClanSignInRewardsDesc // TypeDefIndex: 10324
{

	// Fields
	[ProtoMember(1)]
	public uint sign_in_group; // 0x10
	[ProtoMember(2)]
	public uint clan_level; // 0x14
	[ProtoMember(3)]
	public uint weekday; // 0x18
	[ProtoMember(4)]
	public AwardDesc award; // 0x20

	// Methods

	// RVA: 0x3DC23C4 Offset: 0x3DC23C4 VA: 0x3DC23C4
	public void .ctor() { }
}
