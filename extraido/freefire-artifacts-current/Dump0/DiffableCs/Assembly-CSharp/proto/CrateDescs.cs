// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CrateDescs : IMessage // TypeDefIndex: 10261
{

	// Fields
	[ProtoMember(1)]
	public uint crate_id; // 0x10
	[ProtoMember(2)]
	public List<CrateTreasureGroupDesc> treasure_group; // 0x18

	// Methods

	// RVA: 0x3DBE3B0 Offset: 0x3DBE3B0 VA: 0x3DBE3B0
	public void .ctor() { }

	// RVA: 0x3DBE43C Offset: 0x3DBE43C VA: 0x3DBE43C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
