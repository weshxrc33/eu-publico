// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WeeklyProcessStatus : IMessage // TypeDefIndex: 8255
{

	// Fields
	[ProtoMember(1)]
	public uint node_id; // 0x10
	[ProtoMember(2)]
	public EPProcess_Status status; // 0x14

	// Methods

	// RVA: 0x3BAF000 Offset: 0x3BAF000 VA: 0x3BAF000
	public void .ctor() { }

	// RVA: 0x3BAF008 Offset: 0x3BAF008 VA: 0x3BAF008 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
