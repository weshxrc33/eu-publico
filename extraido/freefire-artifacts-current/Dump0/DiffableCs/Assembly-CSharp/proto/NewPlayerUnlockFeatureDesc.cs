// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NewPlayerUnlockFeatureDesc : IMessage // TypeDefIndex: 10799
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string region; // 0x10
	[ProtoMember(2)]
	public uint game_mode; // 0x18
	[ProtoMember(3)]
	public uint match_mode; // 0x1C
	[ProtoMember(4)]
	public uint affix_comb_id; // 0x20
	[ProtoMember(5)]
	public bool is_open; // 0x24
	[ProtoMember(6)]
	public uint event_id; // 0x28
	[ProtoMember(7)]
	public List<GamePatternAffix> game_pattern_affixes; // 0x30
	[ProtoMember(8)]
	public bool display_in_lobby; // 0x38

	// Methods

	// RVA: 0x3FC3628 Offset: 0x3FC3628 VA: 0x3FC3628
	public void .ctor() { }

	// RVA: 0x3FC36E0 Offset: 0x3FC36E0 VA: 0x3FC36E0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
