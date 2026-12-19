// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetTopUpTeamInfoReq // TypeDefIndex: 9730
{

	// Fields
	[ProtoMember(1)]
	public ulong team_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string lock_region; // 0x18
	[ProtoMember(3)]
	public uint squad_treasure_id; // 0x20

	// Methods

	// RVA: 0x3DB2048 Offset: 0x3DB2048 VA: 0x3DB2048
	public void .ctor() { }
}
