// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EPDiscountDesc // TypeDefIndex: 8250
{

	// Fields
	[ProtoMember(1)]
	public uint discount; // 0x10
	[ProtoMember(2)]
	public bool is_show; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string exp_group; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string account_group; // 0x20

	// Methods

	// RVA: 0x3BAE920 Offset: 0x3BAE920 VA: 0x3BAE920
	public void .ctor() { }
}
