// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetFlame25BRedDotInfoRes // TypeDefIndex: 9799
{

	// Fields
	[ProtoMember(1)]
	public bool has_progress_claimable; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] badge_ids; // 0x18
	[ProtoMember(3)]
	public List<Flame25BLevelDesc> levels; // 0x20
	[ProtoMember(4)]
	public List<Flame25BClanDesc> clans; // 0x28
	[ProtoMember(5)]
	public Flame25BLoadingCardInfo loading_card_info; // 0x30

	// Methods

	// RVA: 0x3DB38D8 Offset: 0x3DB38D8 VA: 0x3DB38D8
	public void .ctor() { }
}
