// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PayLevelRewardDesc : IMessage // TypeDefIndex: 10449
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint level; // 0x14
	[ProtoMember(3)]
	public EStore.PayLevelRewardHintType hint; // 0x18
	[ProtoMember(4)]
	public List<AwardDesc> awards; // 0x20

	// Methods

	// RVA: 0x3EC5D78 Offset: 0x3EC5D78 VA: 0x3EC5D78
	public void .ctor() { }

	// RVA: 0x3EC5E04 Offset: 0x3EC5E04 VA: 0x3EC5E04 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
