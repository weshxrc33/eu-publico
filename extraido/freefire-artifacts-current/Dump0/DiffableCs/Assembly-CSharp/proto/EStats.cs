// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EStats // TypeDefIndex: 6571
{

	// Methods

	// RVA: 0x3985B48 Offset: 0x3985B48 VA: 0x3985B48
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum MissionType // TypeDefIndex: 6564
{

	// Fields
	public int value__; // 0x0
	public const EStats.MissionType MissionType_NONE = 0;
	public const EStats.MissionType MissionType_UPGRADE_LEVEL = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum DailyMatchRewardConfigID // TypeDefIndex: 6565
{

	// Fields
	public int value__; // 0x0
	public const EStats.DailyMatchRewardConfigID DailyMatchRewardConfigID_NONE = 0;
	public const EStats.DailyMatchRewardConfigID DailyMatchRewardConfigID_SOLO_TOPN = 1;
	public const EStats.DailyMatchRewardConfigID DailyMatchRewardConfigID_DUO_TOPN = 2;
	public const EStats.DailyMatchRewardConfigID DailyMatchRewardConfigID_QUAD_TOPN = 3;
	public const EStats.DailyMatchRewardConfigID DailyMatchRewardConfigID_FIRST_MATCH = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum DailyMatchRewardType // TypeDefIndex: 6566
{

	// Fields
	public int value__; // 0x0
	public const EStats.DailyMatchRewardType DailyMatchRewardType_NONE = 0;
	public const EStats.DailyMatchRewardType DailyMatchRewardType_OUTSTANDING = 1;
	public const EStats.DailyMatchRewardType DailyMatchRewardType_FIRST_MATCH = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RelationMaskPos // TypeDefIndex: 6567
{

	// Fields
	public int value__; // 0x0
	public const EStats.RelationMaskPos RelationMaskPos_FRIEND = 0;
	public const EStats.RelationMaskPos RelationMaskPos_CONDFIDANT = 1;
	public const EStats.RelationMaskPos RelationMaskPos_MENTOR = 2;
	public const EStats.RelationMaskPos RelationMaskPos_STUDENT = 3;
	public const EStats.RelationMaskPos RelationMaskPos_MAX = 32;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum CSRankingDrawType // TypeDefIndex: 6568
{

	// Fields
	public int value__; // 0x0
	public const EStats.CSRankingDrawType CSRankingDrawType_NONE = 0;
	public const EStats.CSRankingDrawType CSRankingDrawType_NORMAL = 1;
	public const EStats.CSRankingDrawType CSRankingDrawType_INVALID_GAMETIME = 2;
	public const EStats.CSRankingDrawType CSRankingDrawType_HACKER = 3;
	public const EStats.CSRankingDrawType CSRankingDrawType_HACKER_TEAMMATE = 4;
	public const EStats.CSRankingDrawType CSRankingDrawType_HACKER_OPPONENT = 5;
	public const EStats.CSRankingDrawType CSRankingDrawType_HACKER_PREGROUP_TEAMMATE = 6;
	public const EStats.CSRankingDrawType CSRankingDrawType_HACKER_2 = 7;
	public const EStats.CSRankingDrawType CSRankingDrawType_HACKER_2_TEAMMATE = 8;
	public const EStats.CSRankingDrawType CSRankingDrawType_HACKER_2_OPPONENT = 9;
	public const EStats.CSRankingDrawType CSRankingDrawType_HACKER_2_PREGROUP_TEAMMATE = 10;
	public const EStats.CSRankingDrawType CSRankingDrawType_HACKER_3 = 11;
	public const EStats.CSRankingDrawType CSRankingDrawType_HACKER_3_OTHERS = 12;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SpectateRewardType // TypeDefIndex: 6569
{

	// Fields
	public int value__; // 0x0
	public const EStats.SpectateRewardType SpectateRewardType_NONE = 0;
	public const EStats.SpectateRewardType SpectateRewardType_COIN = 1;
	public const EStats.SpectateRewardType SpectateRewardType_GEM = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SpectateRewardSource // TypeDefIndex: 6570
{

	// Fields
	public int value__; // 0x0
	public const EStats.SpectateRewardSource SpectateRewardSource_FRIEND = 0;
	public const EStats.SpectateRewardSource SpectateRewardSource_DEAD_PLAYER = 1;
}
