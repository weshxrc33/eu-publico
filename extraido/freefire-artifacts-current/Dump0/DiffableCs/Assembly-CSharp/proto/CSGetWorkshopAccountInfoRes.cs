// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetWorkshopAccountInfoRes // TypeDefIndex: 8866
{

	// Fields
	[ProtoMember(1)]
	public WorkshopAccountInfo account_info; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] label_ids; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string workshop_kol_content; // 0x20

	// Methods

	// RVA: 0x3CA3138 Offset: 0x3CA3138 VA: 0x3CA3138
	public void .ctor() { }
}
