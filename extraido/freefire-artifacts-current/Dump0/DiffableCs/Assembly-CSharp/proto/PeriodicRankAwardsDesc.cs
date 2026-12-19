// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PeriodicRankAwardsDesc // TypeDefIndex: 10743
{

	// Fields
	[ProtoMember(1)]
	public uint game_mode; // 0x10
	[ProtoMember(2)]
	public uint rank; // 0x14
	[ProtoMember(3)]
	public List<AwardDesc> level_awards; // 0x18

	// Methods

	// RVA: 0x3FC05B4 Offset: 0x3FC05B4 VA: 0x3FC05B4
	public void .ctor() { }
}
