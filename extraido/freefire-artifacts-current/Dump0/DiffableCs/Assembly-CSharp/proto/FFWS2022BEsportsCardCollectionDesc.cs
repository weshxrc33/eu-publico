// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FFWS2022BEsportsCardCollectionDesc // TypeDefIndex: 10819
{

	// Fields
	[ProtoMember(1)]
	public uint index; // 0x10
	[ProtoMember(2)]
	public uint card_id; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string card_title; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string card_details; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string small_icon; // 0x28
	[DefaultValue("")]
	[ProtoMember(6)]
	public string big_icon1; // 0x30
	[DefaultValue("")]
	[ProtoMember(7)]
	public string big_icon2; // 0x38

	// Methods

	// RVA: 0x40A6234 Offset: 0x40A6234 VA: 0x40A6234
	public void .ctor() { }
}
