// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PVERewardHistory : IMessage // TypeDefIndex: 7223
{

	// Fields
	[ProtoMember(1)]
	public uint difficulty; // 0x10
	[ProtoMember(2)]
	public uint reward_round; // 0x14

	// Methods

	// RVA: 0x3A8E944 Offset: 0x3A8E944 VA: 0x3A8E944
	public void .ctor() { }

	// RVA: 0x3A8E94C Offset: 0x3A8E94C VA: 0x3A8E94C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
