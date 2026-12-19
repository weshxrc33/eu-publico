// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopItemChange // TypeDefIndex: 7135
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string workshop_code; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string item_code; // 0x18
	[ProtoMember(3)]
	public int cnt_delta; // 0x20
	[ProtoMember(4)]
	public uint cnt_balance; // 0x24

	// Methods

	// RVA: 0x3A8D4E4 Offset: 0x3A8D4E4 VA: 0x3A8D4E4
	public void .ctor() { }
}
