// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CallbackTaskInfo // TypeDefIndex: 6757
{

	// Fields
	[ProtoMember(2)]
	public uint task_id; // 0x10
	[ProtoMember(3)]
	public uint cdt_value; // 0x14
	[ProtoMember(4)]
	public EFriend.CallbackTaskState state; // 0x18
	private int type; // 0x1C

	// Properties
	public int Type { get; }

	// Methods

	// RVA: 0x3A867C0 Offset: 0x3A867C0 VA: 0x3A867C0
	public void .ctor() { }

	// RVA: 0x3A867C8 Offset: 0x3A867C8 VA: 0x3A867C8
	public int get_Type() { }

	// RVA: 0x3A867D0 Offset: 0x3A867D0 VA: 0x3A867D0
	public void SetType(int cdtType) { }
}
