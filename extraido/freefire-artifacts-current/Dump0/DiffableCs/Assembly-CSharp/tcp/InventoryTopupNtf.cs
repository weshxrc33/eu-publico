// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class InventoryTopupNtf // TypeDefIndex: 1908
{

	// Fields
	[ProtoMember(1)]
	public uint txn_type; // 0x10
	[ProtoMember(2)]
	public int recharge_points; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string currency; // 0x18
	[ProtoMember(4)]
	public float currency_amount; // 0x20

	// Methods

	// RVA: 0x2209A44 Offset: 0x2209A44 VA: 0x2209A44
	public void .ctor() { }
}
