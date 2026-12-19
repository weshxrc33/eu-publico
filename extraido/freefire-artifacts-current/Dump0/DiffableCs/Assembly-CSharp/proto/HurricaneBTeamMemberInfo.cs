// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class HurricaneBTeamMemberInfo // TypeDefIndex: 9092
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string nickname; // 0x18
	[ProtoMember(3)]
	public uint star_count; // 0x20
	[ProtoMember(4)]
	public bool have_ep; // 0x24

	// Methods

	// RVA: 0x3CABB48 Offset: 0x3CABB48 VA: 0x3CABB48
	public void .ctor() { }
}
