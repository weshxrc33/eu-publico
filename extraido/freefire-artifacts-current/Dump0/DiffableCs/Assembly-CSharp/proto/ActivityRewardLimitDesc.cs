// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ActivityRewardLimitDesc : IMessage // TypeDefIndex: 11160
{

	// Fields
	[ProtoMember(1)]
	public uint activity_reward_limit_id; // 0x10
	[ProtoMember(2)]
	public uint total_limit; // 0x14
	[ProtoMember(3)]
	public uint week_limit; // 0x18
	[ProtoMember(4)]
	public uint month_limit; // 0x1C

	// Methods

	// RVA: 0x41B40CC Offset: 0x41B40CC VA: 0x41B40CC
	public void .ctor() { }

	// RVA: 0x41B40D4 Offset: 0x41B40D4 VA: 0x41B40D4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
