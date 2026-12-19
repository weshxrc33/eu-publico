// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GMTargetReward : IMessage // TypeDefIndex: 6637
{

	// Fields
	[ProtoMember(1)]
	public long reward_time; // 0x10
	[ProtoMember(2)]
	public uint item_id; // 0x18
	[ProtoMember(3)]
	public int gem_cnt; // 0x1C
	[ProtoMember(4)]
	public uint item_replace_gem_cnt; // 0x20

	// Methods

	// RVA: 0x3A82E14 Offset: 0x3A82E14 VA: 0x3A82E14
	public void .ctor() { }

	// RVA: 0x3A82E1C Offset: 0x3A82E1C VA: 0x3A82E1C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
