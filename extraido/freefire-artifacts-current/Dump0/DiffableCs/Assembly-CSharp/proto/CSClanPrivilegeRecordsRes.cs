// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClanPrivilegeRecordsRes // TypeDefIndex: 8044
{

	// Fields
	[ProtoMember(1)]
	public ClanPrivilegeRecord current_privilege; // 0x10
	[ProtoMember(2)]
	public List<ClanPrivilegeRecord> upcoming_privileges; // 0x18
	[ProtoMember(3)]
	public List<ClanPrivilegeHistoryRecord> history_privileges; // 0x20

	// Methods

	// RVA: 0x3BA4B44 Offset: 0x3BA4B44 VA: 0x3BA4B44
	public void .ctor() { }
}
