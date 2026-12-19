// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MusicFestRewardsInfo // TypeDefIndex: 8812
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] claimed_progress_ids; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_range_ids; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] claimed_card_rewards; // 0x20

	// Methods

	// RVA: 0x3CA207C Offset: 0x3CA207C VA: 0x3CA207C
	public void .ctor() { }
}
