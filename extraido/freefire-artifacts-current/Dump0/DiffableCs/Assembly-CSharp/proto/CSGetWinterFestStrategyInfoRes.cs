// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetWinterFestStrategyInfoRes // TypeDefIndex: 8697
{

	// Fields
	[ProtoMember(1)]
	public WinterFestStrategyAccountInfo game_info; // 0x10
	[ProtoMember(2)]
	public List<MiniGameItem> all_items; // 0x18
	[ProtoMember(3)]
	public List<WinterFestStrategyHelpLog> history; // 0x20
	[ProtoMember(4)]
	public bool is_first_enter; // 0x28

	// Methods

	// RVA: 0x3CA017C Offset: 0x3CA017C VA: 0x3CA017C
	public void .ctor() { }
}
