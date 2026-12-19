// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AntiAddictionChildrenInfo // TypeDefIndex: 7426
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string nickname; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string age_type; // 0x20
	[ProtoMember(4)]
	public long bind_at; // 0x28

	// Methods

	// RVA: 0x3A92DFC Offset: 0x3A92DFC VA: 0x3A92DFC
	public void .ctor() { }
}
