// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupReadyReq // TypeDefIndex: 1817
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	public bool ready; // 0x18
	[ProtoMember(3)]
	public bool quick_start; // 0x19
	[ProtoMember(4)]
	public uint matchmaking_reason; // 0x1C
	[ProtoMember(5)]
	public uint ready_reason; // 0x20

	// Methods

	// RVA: 0x22043A4 Offset: 0x22043A4 VA: 0x22043A4
	public void .ctor() { }
}
