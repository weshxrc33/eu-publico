// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetHurricaneBTeamInfoRes // TypeDefIndex: 9093
{

	// Fields
	[ProtoMember(1)]
	public List<HurricaneBTeamMemberInfo> members; // 0x10
	[ProtoMember(2)]
	public uint member_count; // 0x18
	[ProtoMember(3)]
	public uint team_process; // 0x1C
	[ProtoMember(4)]
	public uint claimed_process; // 0x20

	// Methods

	// RVA: 0x3CABBAC Offset: 0x3CABBAC VA: 0x3CABBAC
	public void .ctor() { }
}
