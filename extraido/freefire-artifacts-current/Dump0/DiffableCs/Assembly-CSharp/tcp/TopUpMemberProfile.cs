// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class TopUpMemberProfile // TypeDefIndex: 2425
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string lock_region; // 0x18
	[ProtoMember(3)]
	public uint head_pic; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string nickname; // 0x28
	[ProtoMember(5)]
	public uint banner_id; // 0x30

	// Methods

	// RVA: 0x231698C Offset: 0x231698C VA: 0x231698C
	public void .ctor() { }
}
