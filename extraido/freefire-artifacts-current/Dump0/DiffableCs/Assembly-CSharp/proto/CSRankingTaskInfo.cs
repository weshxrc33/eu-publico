// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSRankingTaskInfo : IMessage // TypeDefIndex: 9346
{

	// Fields
	[ProtoMember(1)]
	public CSRankingTaskCdtDesc task_desc; // 0x10
	[ProtoMember(2)]
	public ERankingTask.State state; // 0x18
	[ProtoMember(3)]
	public uint data; // 0x1C
	[ProtoMember(4)]
	public long expire_at; // 0x20

	// Methods

	// RVA: 0x3CB2AF0 Offset: 0x3CB2AF0 VA: 0x3CB2AF0
	public void .ctor() { }

	// RVA: 0x3CB2AF8 Offset: 0x3CB2AF8 VA: 0x3CB2AF8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
