// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RewardStatus : IMessage // TypeDefIndex: 8251
{

	// Fields
	[ProtoMember(1)]
	public uint unlock_id; // 0x10
	[ProtoMember(2)]
	public EPTarget_Status status; // 0x14
	[ProtoMember(3)]
	public uint is_ep; // 0x18

	// Methods

	// RVA: 0x3BAE994 Offset: 0x3BAE994 VA: 0x3BAE994
	public void .ctor() { }

	// RVA: 0x3BAE99C Offset: 0x3BAE99C VA: 0x3BAE99C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
