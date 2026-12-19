// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class VirtualBrandCollectionReward : IMessage // TypeDefIndex: 9161
{

	// Fields
	[ProtoMember(1)]
	public uint brand_id; // 0x10
	[ProtoMember(2)]
	public List<VirtualBrandCollectionValueRewardDesc> collection_rewards; // 0x18

	// Methods

	// RVA: 0x3CADBF4 Offset: 0x3CADBF4 VA: 0x3CADBF4
	public void .ctor() { }

	// RVA: 0x3CADC80 Offset: 0x3CADC80 VA: 0x3CADC80 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
