// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class StopRoomMatchmakingNtf // TypeDefIndex: 1847
{

	// Fields
	[ProtoMember(1)]
	public GroupMemberInfo stoper_info; // 0x10
	[ProtoMember(2)]
	public GroupInfo group_info; // 0x18
	[ProtoMember(3)]
	public EGroup.StopReason stop_reason; // 0x20

	// Methods

	// RVA: 0x2208988 Offset: 0x2208988 VA: 0x2208988
	public void .ctor() { }
}
