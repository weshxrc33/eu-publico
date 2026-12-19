// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MobileHistory // TypeDefIndex: 7260
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string mobile; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string binded_by; // 0x18
	[ProtoMember(3)]
	public long ts; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string ip; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string memo; // 0x30

	// Methods

	// RVA: 0x3A8EE14 Offset: 0x3A8EE14 VA: 0x3A8EE14
	public void .ctor() { }
}
