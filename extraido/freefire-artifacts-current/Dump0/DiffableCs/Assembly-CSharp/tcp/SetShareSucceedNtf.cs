// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class SetShareSucceedNtf // TypeDefIndex: 1880
{

	// Fields
	[ProtoMember(1)]
	public ulong sharer_id; // 0x10
	[ProtoMember(2)]
	public ulong sharee_id; // 0x18
	[ProtoMember(3)]
	public GroupMemberInfo sharee_info; // 0x20

	// Methods

	// RVA: 0x22095C0 Offset: 0x22095C0 VA: 0x22095C0
	public void .ctor() { }
}
