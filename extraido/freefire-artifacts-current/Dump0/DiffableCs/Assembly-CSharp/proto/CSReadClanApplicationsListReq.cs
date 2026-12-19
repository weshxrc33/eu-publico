// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSReadClanApplicationsListReq // TypeDefIndex: 8017
{

	// Fields
	[ProtoMember(1)]
	public ulong clan_id; // 0x10
	[ProtoMember(2)]
	public List<ClanApplicationReadInfo> application_read_list; // 0x18

	// Methods

	// RVA: 0x3BA3DF0 Offset: 0x3BA3DF0 VA: 0x3BA3DF0
	public void .ctor() { }
}
