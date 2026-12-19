// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class WorkshopAccountSummaryInfo // TypeDefIndex: 2441
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint exp; // 0x18
	[ProtoMember(3)]
	public uint creator_level; // 0x1C
	[ProtoMember(4)]
	public CreatorPrivilegeSwitches privilege_switches; // 0x20

	// Methods

	// RVA: 0x2317450 Offset: 0x2317450 VA: 0x2317450
	public void .ctor() { }
}
