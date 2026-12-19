// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RelayMartSharedDiscountCode // TypeDefIndex: 7415
{

	// Fields
	[ProtoMember(1)]
	public ulong owner_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string discount_code; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string nickname; // 0x20

	// Methods

	// RVA: 0x3A92420 Offset: 0x3A92420 VA: 0x3A92420
	public void .ctor() { }
}
