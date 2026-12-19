// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RecommendPlanItem : BasicLoadoutPlanItem // TypeDefIndex: 26385
{

	// Fields
	public string Region; // 0x38
	public uint[] TagsID; // 0x40
	public string Desc; // 0x48
	public bool IsV2; // 0x50
	public uint Role; // 0x54
	public uint LikeCount; // 0x58
	public ulong RecommenderAccountID; // 0x60
	public string RecommenderNickname; // 0x68
	public LoadoutScheme.RecommendTag RecommendTag; // 0x70
	public uint SchemeId; // 0x74
	public bool HasLiked; // 0x78
	public ERecommenderType RecommenderType; // 0x7C
	public NDBAPALGBFN GameMode; // 0x80
	public BadgeInfo KOLBadgeInfo; // 0x88
	public uint HeadPic; // 0x90
	public ExternalIconInfo ExternalIconInfo; // 0x98
	public uint AvatarFrame; // 0xA0
	public uint KolRole; // 0xA4

	// Methods

	// RVA: 0x4A00060 Offset: 0x4A00060 VA: 0x4A00060
	public static RecommendPlanItem op_Implicit(PlayerPlanItem playerPlan) { }

	// RVA: 0x4A00244 Offset: 0x4A00244 VA: 0x4A00244
	public void .ctor() { }
}
