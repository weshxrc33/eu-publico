// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FFWSTeamInfoDesc // TypeDefIndex: 10622
{

	// Fields
	[ProtoMember(1)]
	public uint team_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string team_icon; // 0x18
	[ProtoMember(3)]
	public uint weight; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string url; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string team_name; // 0x30

	// Methods

	// RVA: 0x3FBB578 Offset: 0x3FBB578 VA: 0x3FBB578
	public void .ctor() { }
}
