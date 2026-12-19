// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PreveteranInfo // TypeDefIndex: 7891
{

	// Fields
	[ProtoMember(1)]
	public bool is_pre_veteran; // 0x10
	[ProtoMember(2)]
	public uint pre_veteran_task_id; // 0x14
	[ProtoMember(3)]
	public EAttendance.PreVeteranActionType pre_veteran_type; // 0x18
	[ProtoMember(4)]
	public long start_time; // 0x20
	[ProtoMember(5)]
	public long end_time; // 0x28

	// Methods

	// RVA: 0x3B9DF58 Offset: 0x3B9DF58 VA: 0x3B9DF58
	public void .ctor() { }
}
