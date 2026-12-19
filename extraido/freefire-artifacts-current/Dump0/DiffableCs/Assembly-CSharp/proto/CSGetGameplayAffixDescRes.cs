// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetGameplayAffixDescRes : IMessage // TypeDefIndex: 8315
{

	// Fields
	[ProtoMember(1)]
	public List<GameplayAffixDesc> gameplay_affix_desc; // 0x10

	// Methods

	// RVA: 0x3C93E20 Offset: 0x3C93E20 VA: 0x3C93E20
	public void .ctor() { }

	// RVA: 0x3C93EAC Offset: 0x3C93EAC VA: 0x3C93EAC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
