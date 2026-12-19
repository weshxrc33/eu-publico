// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupStopNtf // TypeDefIndex: 1816
{

	// Fields
	[ProtoMember(1)]
	public GroupMemberInfo stoper_info; // 0x10
	[ProtoMember(2)]
	public GroupInfo group_info; // 0x18
	[ProtoMember(3)]
	public EGroup.StopReason stop_reason; // 0x20

	// Methods

	// RVA: 0x220439C Offset: 0x220439C VA: 0x220439C
	public void .ctor() { }
}
