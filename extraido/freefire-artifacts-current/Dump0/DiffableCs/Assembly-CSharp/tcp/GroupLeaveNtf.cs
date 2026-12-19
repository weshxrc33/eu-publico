// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupLeaveNtf : IMessage // TypeDefIndex: 1813
{

	// Fields
	[ProtoMember(1)]
	public ulong leaver_id; // 0x10
	[ProtoMember(2)]
	public EGroup.LeaveReason reason; // 0x18
	[ProtoMember(3)]
	public GroupInfo group_info; // 0x20

	// Methods

	// RVA: 0x2204088 Offset: 0x2204088 VA: 0x2204088
	public void .ctor() { }

	// RVA: 0x2204090 Offset: 0x2204090 VA: 0x2204090 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
