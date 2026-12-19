// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DailyProcessStatus : IMessage // TypeDefIndex: 8256
{

	// Fields
	[ProtoMember(1)]
	public uint node_id; // 0x10
	[ProtoMember(2)]
	public EPProcess_Status status; // 0x14

	// Methods

	// RVA: 0x3BAF084 Offset: 0x3BAF084 VA: 0x3BAF084
	public void .ctor() { }

	// RVA: 0x3BAF08C Offset: 0x3BAF08C VA: 0x3BAF08C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
