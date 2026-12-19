// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetLevelRewardsRes // TypeDefIndex: 9426
{

	// Fields
	[ProtoMember(1)]
	public List<LevelRewardsDesc> level_rewards; // 0x10
	[ProtoMember(2)]
	public List<LevelRewardsDesc> fresh_level_rewards; // 0x18
	[ProtoMember(3)]
	public ulong fresh_gacha_start_timestamp; // 0x20

	// Methods

	// RVA: 0x3DAB8D8 Offset: 0x3DAB8D8 VA: 0x3DAB8D8
	public void .ctor() { }
}
