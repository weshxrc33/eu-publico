// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PlayerCallbackInfo // TypeDefIndex: 6758
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public ulong inviter_id; // 0x18
	[ProtoMember(3)]
	public bool is_callback; // 0x20
	[ProtoMember(4)]
	public List<CallbackTaskInfo> task_infos; // 0x28

	// Methods

	// RVA: 0x3A867D8 Offset: 0x3A867D8 VA: 0x3A867D8
	public void .ctor() { }
}
