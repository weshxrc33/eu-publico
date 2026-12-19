// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupRecruitListNtf // TypeDefIndex: 1861
{

	// Fields
	[ProtoMember(1)]
	public List<GroupRecruitTeamInfo> team_infos; // 0x10
	[ProtoMember(2)]
	public EGroup.RecruitListType list_type; // 0x18

	// Methods

	// RVA: 0x2208F34 Offset: 0x2208F34 VA: 0x2208F34
	public void .ctor() { }
}
