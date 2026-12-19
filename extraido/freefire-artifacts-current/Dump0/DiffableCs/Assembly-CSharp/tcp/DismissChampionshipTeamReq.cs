// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class DismissChampionshipTeamReq // TypeDefIndex: 1620
{

	// Fields
	[ProtoMember(1)]
	public ulong team_id; // 0x10
	[ProtoMember(2)]
	public ulong dismisser_id; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string team_name; // 0x20

	// Methods

	// RVA: 0x2200E38 Offset: 0x2200E38 VA: 0x2200E38
	public void .ctor() { }
}
