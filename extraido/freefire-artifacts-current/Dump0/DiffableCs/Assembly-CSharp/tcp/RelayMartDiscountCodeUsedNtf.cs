// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RelayMartDiscountCodeUsedNtf // TypeDefIndex: 2078
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string discount_code; // 0x10
	[ProtoMember(2)]
	public ulong user_id; // 0x18
	[ProtoMember(3)]
	public uint rebate_diamonds; // 0x20

	// Methods

	// RVA: 0x220BE80 Offset: 0x220BE80 VA: 0x220BE80
	public void .ctor() { }
}
