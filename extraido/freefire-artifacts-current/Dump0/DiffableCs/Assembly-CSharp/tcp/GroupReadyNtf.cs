// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupReadyNtf // TypeDefIndex: 1820
{

	// Fields
	[ProtoMember(1)]
	public GroupInfo group_info; // 0x10
	[ProtoMember(2)]
	public ulong account_id; // 0x18
	[ProtoMember(3)]
	public uint ready_reason; // 0x20

	// Methods

	// RVA: 0x2204458 Offset: 0x2204458 VA: 0x2204458
	public void .ctor() { }
}
