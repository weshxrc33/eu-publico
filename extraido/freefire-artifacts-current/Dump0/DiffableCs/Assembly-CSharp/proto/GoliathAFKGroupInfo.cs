// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GoliathAFKGroupInfo // TypeDefIndex: 8616
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	public ulong captain_id; // 0x18
	[ProtoMember(3)]
	public List<GoliathAFKGroupMember> members; // 0x20
	[ProtoMember(4)]
	public uint task_id; // 0x28
	[ProtoMember(5)]
	public long start_time_stamp; // 0x30
	[ProtoMember(6)]
	public long create_time_stamp; // 0x38

	// Methods

	// RVA: 0x3C9E904 Offset: 0x3C9E904 VA: 0x3C9E904
	public void .ctor() { }
}
