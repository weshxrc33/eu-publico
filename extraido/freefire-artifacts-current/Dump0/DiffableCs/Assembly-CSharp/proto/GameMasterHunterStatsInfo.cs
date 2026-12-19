// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GameMasterHunterStatsInfo // TypeDefIndex: 7573
{

	// Fields
	[ProtoMember(1)]
	public ulong target_id; // 0x10
	[ProtoMember(2)]
	public ulong hunter_id; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] reward_ids; // 0x20

	// Methods

	// RVA: 0x3A95788 Offset: 0x3A95788 VA: 0x3A95788
	public void .ctor() { }
}
