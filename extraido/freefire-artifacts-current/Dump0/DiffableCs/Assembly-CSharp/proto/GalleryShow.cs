// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GalleryShow // TypeDefIndex: 6608
{

	// Methods

	// RVA: 0x3985B70 Offset: 0x3985B70 VA: 0x3985B70
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum InfoType // TypeDefIndex: 6603
{

	// Fields
	public int value__; // 0x0
	public const GalleryShow.InfoType InfoType_NONE = 0;
	public const GalleryShow.InfoType InfoType_ITEM = 1;
	public const GalleryShow.InfoType InfoType_BATTLEPASS = 2;
	public const GalleryShow.InfoType InfoType_ACHIEVEMENT = 3;
	public const GalleryShow.InfoType InfoType_WEAPONEXP = 4;
	public const GalleryShow.InfoType InfoType_SIGNATURE = 5;
	public const GalleryShow.InfoType InfoType_BUDDYINFO = 6;
	public const GalleryShow.InfoType InfoType_RANKINGSTATS = 7;
	public const GalleryShow.InfoType InfoType_LEADERBOARDTITLE = 8;
	public const GalleryShow.InfoType InfoType_CLANINFO = 9;
	public const GalleryShow.InfoType InfoType_CLANHISOTRYLEADERBOARD = 10;
	public const GalleryShow.InfoType InfoType_ACHIEVEMENT_STATS = 11;
	public const GalleryShow.InfoType InfoType_BADGE = 12;
	public const GalleryShow.InfoType InfoType_SOCIALMEDIA = 13;
	public const GalleryShow.InfoType InfoType_SPARK = 14;
	public const GalleryShow.InfoType InfoType_OCCUPATION = 15;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RankingStatsType // TypeDefIndex: 6604
{

	// Fields
	public int value__; // 0x0
	public const GalleryShow.RankingStatsType RankingStatsType_NONE = 0;
	public const GalleryShow.RankingStatsType RankingStatsType_BR = 1;
	public const GalleryShow.RankingStatsType RankingStatsType_CS = 2;
	public const GalleryShow.RankingStatsType RankingStatsType_CS_PEAK = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum OccupationType // TypeDefIndex: 6605
{

	// Fields
	public int value__; // 0x0
	public const GalleryShow.OccupationType OccupationType_NONE = 0;
	public const GalleryShow.OccupationType OccupationType_BR = 1;
	public const GalleryShow.OccupationType OccupationType_CS = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum LeaderboardTitleType // TypeDefIndex: 6606
{

	// Fields
	public int value__; // 0x0
	public const GalleryShow.LeaderboardTitleType LeaderboardTitleType_NONE = 0;
	public const GalleryShow.LeaderboardTitleType LeaderboardTitleType_WEAPONPOWER = 1;
	public const GalleryShow.LeaderboardTitleType LeaderboardTitleType_BRRANK = 2;
	public const GalleryShow.LeaderboardTitleType LeaderboardTitleType_CSRANK = 3;
	public const GalleryShow.LeaderboardTitleType LeaderboardTitleType_CLAN = 4;
	public const GalleryShow.LeaderboardTitleType LeaderboardTitleType_CSPEAK = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SocialMediaType // TypeDefIndex: 6607
{

	// Fields
	public int value__; // 0x0
	public const GalleryShow.SocialMediaType SocialMediaType_NONE = 0;
	public const GalleryShow.SocialMediaType SocialMediaType_FB = 3;
	public const GalleryShow.SocialMediaType SocialMediaType_VK = 5;
	public const GalleryShow.SocialMediaType SocialMediaType_TT = 15;
	public const GalleryShow.SocialMediaType SocialMediaType_YTB = 16;
}
