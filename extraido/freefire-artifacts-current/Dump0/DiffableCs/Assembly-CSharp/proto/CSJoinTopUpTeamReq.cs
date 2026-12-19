// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSJoinTopUpTeamReq // TypeDefIndex: 9740
{

	// Fields
	[ProtoMember(1)]
	public ulong team_id; // 0x10
	[ProtoMember(2)]
	public uint join_reason; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string qr_code_token; // 0x20

	// Methods

	// RVA: 0x3DB21FC Offset: 0x3DB21FC VA: 0x3DB21FC
	public void .ctor() { }
}
