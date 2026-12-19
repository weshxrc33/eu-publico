// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GMSelfReward : IMessage // TypeDefIndex: 6636
{

	// Fields
	[ProtoMember(1)]
	public long reward_time; // 0x10
	[ProtoMember(2)]
	public uint item_id; // 0x18
	[ProtoMember(3)]
	public uint item_cnt; // 0x1C
	[ProtoMember(4)]
	public uint gem_cnt; // 0x20

	// Methods

	// RVA: 0x3A82D50 Offset: 0x3A82D50 VA: 0x3A82D50
	public void .ctor() { }

	// RVA: 0x3A82D58 Offset: 0x3A82D58 VA: 0x3A82D58 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
