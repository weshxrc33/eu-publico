// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class TokenCupMatchInfo // TypeDefIndex: 2331
{

	// Fields
	[ProtoMember(1)]
	public ulong team_id; // 0x10
	[ProtoMember(2)]
	public uint cup_type; // 0x18
	[ProtoMember(3)]
	public uint cup_id; // 0x1C
	[DefaultValue("")]
	[ProtoMember(4)]
	public string team_name; // 0x20
	[ProtoMember(5)]
	public uint head_pic; // 0x28

	// Methods

	// RVA: 0x221091C Offset: 0x221091C VA: 0x221091C
	public void .ctor() { }
}
