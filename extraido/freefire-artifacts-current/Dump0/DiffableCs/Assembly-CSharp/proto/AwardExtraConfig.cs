// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AwardExtraConfig : IMessage // TypeDefIndex: 7279
{

	// Fields
	[ProtoMember(1)]
	public uint probability; // 0x10
	[ProtoMember(2)]
	public bool is_super_reward; // 0x14

	// Methods

	// RVA: 0x3A8F488 Offset: 0x3A8F488 VA: 0x3A8F488
	public void .ctor() { }

	// RVA: 0x3A8F490 Offset: 0x3A8F490 VA: 0x3A8F490 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
