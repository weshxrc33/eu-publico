// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankingTaskInfo : IMessage // TypeDefIndex: 9169
{

	// Fields
	[ProtoMember(1)]
	public RankingTaskCdtDesc task_desc; // 0x10
	[ProtoMember(2)]
	public ERankingTask.State state; // 0x18
	[ProtoMember(3)]
	public uint data; // 0x1C
	[ProtoMember(4)]
	public long expire_at; // 0x20

	// Methods

	// RVA: 0x3CAE1C8 Offset: 0x3CAE1C8 VA: 0x3CAE1C8
	public void .ctor() { }

	// RVA: 0x3CAE1D0 Offset: 0x3CAE1D0 VA: 0x3CAE1D0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
