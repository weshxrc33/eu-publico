// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NewPlayerLimitedTaskDesc // TypeDefIndex: 10490
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint task_id; // 0x14
	[ProtoMember(3)]
	public AwardDesc award; // 0x18
	[ProtoMember(4)]
	public bool is_default; // 0x20

	// Methods

	// RVA: 0x3FB569C Offset: 0x3FB569C VA: 0x3FB569C
	public void .ctor() { }
}
