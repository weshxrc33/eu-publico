// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSLockRelayMartDiscountCodeRes // TypeDefIndex: 9857
{

	// Fields
	[ProtoMember(1)]
	public long lock_expire_time; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string discount_code; // 0x18
	[ProtoMember(3)]
	public ulong owner_id; // 0x20

	// Methods

	// RVA: 0x3DB4A08 Offset: 0x3DB4A08 VA: 0x3DB4A08
	public void .ctor() { }
}
