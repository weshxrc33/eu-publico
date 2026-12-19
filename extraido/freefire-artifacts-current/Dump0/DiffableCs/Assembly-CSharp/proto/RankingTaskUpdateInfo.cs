// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankingTaskUpdateInfo // TypeDefIndex: 7312
{

	// Fields
	[ProtoMember(1)]
	public uint task_id; // 0x10
	[ProtoMember(2)]
	public uint data; // 0x14
	[ProtoMember(3)]
	public uint state; // 0x18
	[ProtoMember(4)]
	public long expire_at; // 0x20
	[ProtoMember(5)]
	public long update_at; // 0x28

	// Methods

	// RVA: 0x3A9049C Offset: 0x3A9049C VA: 0x3A9049C
	public void .ctor() { }
}
