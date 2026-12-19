// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SASysPrestigeDesc // TypeDefIndex: 11147
{

	// Fields
	[ProtoMember(1)]
	public uint badge_id; // 0x10
	[ProtoMember(2)]
	public SASysPrestigeDesc.BadgeType badge_type; // 0x14
	[ProtoMember(3)]
	public uint match_mode; // 0x18
	[ProtoMember(4)]
	public uint game_mode; // 0x1C
	[ProtoMember(5)]
	public uint ref_id; // 0x20
	[ProtoMember(6)]
	public uint prestige; // 0x24
	[DefaultValue("")]
	[ProtoMember(7)]
	public string icon_name; // 0x28
	[ProtoMember(8)]
	[DefaultValue("")]
	public string icon_bg_name; // 0x30
	[DefaultValue("")]
	[ProtoMember(9)]
	public string achievement_des; // 0x38

	// Methods

	// RVA: 0x41B3544 Offset: 0x41B3544 VA: 0x41B3544
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum BadgeType // TypeDefIndex: 11146
{

	// Fields
	public int value__; // 0x0
	public const SASysPrestigeDesc.BadgeType None = 0;
	public const SASysPrestigeDesc.BadgeType RANKING_RATING_POINT = 1;
	public const SASysPrestigeDesc.BadgeType GOLD_SILVER_MEDAL = 2;
	public const SASysPrestigeDesc.BadgeType MVP = 3;
	public const SASysPrestigeDesc.BadgeType INGAME_ACHIEVEMENT = 4;
	public const SASysPrestigeDesc.BadgeType EVENT_ACHIEVEMENT = 5;
	public const SASysPrestigeDesc.BadgeType SPECIAL_HIGHLIGHT = 6;
}
