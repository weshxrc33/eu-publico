// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class JumpsuitHelpInfo // TypeDefIndex: 9016
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string nick_name; // 0x18
	[ProtoMember(3)]
	public bool token_claimed; // 0x20
	[ProtoMember(4)]
	public long help_time; // 0x28

	// Methods

	// RVA: 0x3CA97A0 Offset: 0x3CA97A0 VA: 0x3CA97A0
	public void .ctor() { }
}
