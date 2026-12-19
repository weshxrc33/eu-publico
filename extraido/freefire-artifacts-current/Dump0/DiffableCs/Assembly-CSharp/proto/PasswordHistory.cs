// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PasswordHistory // TypeDefIndex: 7262
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string binded_by; // 0x10
	[ProtoMember(2)]
	public long ts; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string ip; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string memo; // 0x28

	// Methods

	// RVA: 0x3A8EF3C Offset: 0x3A8EF3C VA: 0x3A8EF3C
	public void .ctor() { }
}
