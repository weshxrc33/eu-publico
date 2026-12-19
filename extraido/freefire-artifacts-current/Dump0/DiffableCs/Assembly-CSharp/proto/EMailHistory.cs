// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EMailHistory // TypeDefIndex: 7261
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string email; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string binded_by; // 0x18
	[ProtoMember(3)]
	public long ts; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string ip; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string memo; // 0x30

	// Methods

	// RVA: 0x3A8EEA8 Offset: 0x3A8EEA8 VA: 0x3A8EEA8
	public void .ctor() { }
}
