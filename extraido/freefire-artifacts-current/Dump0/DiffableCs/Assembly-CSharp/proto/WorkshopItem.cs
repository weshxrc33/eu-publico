// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopItem // TypeDefIndex: 7134
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string workshop_code; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string item_code; // 0x18
	[ProtoMember(3)]
	public uint item_cnt; // 0x20

	// Methods

	// RVA: 0x3A8D470 Offset: 0x3A8D470 VA: 0x3A8D470
	public void .ctor() { }
}
