// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DailyQuestRewardsStatus : IMessage // TypeDefIndex: 8252
{

	// Fields
	[ProtoMember(1)]
	public uint process_id; // 0x10
	[ProtoMember(2)]
	public EPTarget_Status status; // 0x14

	// Methods

	// RVA: 0x3BAEA38 Offset: 0x3BAEA38 VA: 0x3BAEA38
	public void .ctor() { }

	// RVA: 0x3BAEA40 Offset: 0x3BAEA40 VA: 0x3BAEA40 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
