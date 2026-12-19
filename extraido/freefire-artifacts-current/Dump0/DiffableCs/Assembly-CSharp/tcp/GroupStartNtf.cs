// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupStartNtf // TypeDefIndex: 1841
{

	// Fields
	[ProtoMember(1)]
	public GroupInfo group_info; // 0x10
	[ProtoMember(2)]
	public uint avg_wait_time_sec; // 0x18
	[ProtoMember(3)]
	public uint matchmaking_reason; // 0x1C

	// Methods

	// RVA: 0x2208844 Offset: 0x2208844 VA: 0x2208844
	public void .ctor() { }
}
