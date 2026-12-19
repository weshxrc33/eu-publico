// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSFFWS03ChooseTeamCardsReq // TypeDefIndex: 8769
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] choose_card_ids; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string name; // 0x18
	[ProtoMember(3)]
	public bool is_change_name; // 0x20

	// Methods

	// RVA: 0x3CA17B8 Offset: 0x3CA17B8 VA: 0x3CA17B8
	public void .ctor() { }
}
