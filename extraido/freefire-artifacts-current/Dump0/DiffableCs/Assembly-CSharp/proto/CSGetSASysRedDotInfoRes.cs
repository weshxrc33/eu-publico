// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetSASysRedDotInfoRes // TypeDefIndex: 10168
{

	// Fields
	[ProtoMember(1)]
	public bool has_progress_claimable; // 0x10
	[ProtoMember(2)]
	public List<SASysLevelDesc> levels; // 0x18
	[ProtoMember(3)]
	public List<SASysClanDesc> clans; // 0x20
	[ProtoMember(4)]
	public SASysLoadingCardInfo loading_card_info; // 0x28
	[ProtoMember(5)]
	public List<SASysAccountInfo.BadgePrestige> new_badge_prestiges; // 0x30
	[ProtoMember(6)]
	public List<CSGetSASysRedDotInfoRes.BadgeIconInfo> new_badge_icons; // 0x38

	// Methods

	// RVA: 0x3DBB74C Offset: 0x3DBB74C VA: 0x3DBB74C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class BadgeIconInfo // TypeDefIndex: 10167
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string icon_name; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] ids; // 0x18

	// Methods

	// RVA: 0x3DBB8D4 Offset: 0x3DBB8D4 VA: 0x3DBB8D4
	public void .ctor() { }
}
