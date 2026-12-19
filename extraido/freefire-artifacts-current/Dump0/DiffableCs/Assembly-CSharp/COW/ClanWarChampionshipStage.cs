// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ClanWarChampionshipStage // TypeDefIndex: 25629
{

	// Fields
	public uint SeasonId; // 0x10
	public uint SeasonType; // 0x14
	public uint RoundId; // 0x18
	public bool IsFirstEliminatorRound; // 0x1C
	public uint SeaRoundId; // 0x20
	public uint QualifierScore; // 0x24
	public bool OutInQualifier; // 0x28
	public bool OutInEliminator; // 0x29
	public uint OutRoundId; // 0x2C
	public uint QualifierRoundPointAdvance; // 0x30
	public uint CurEliminatorRankAdvance; // 0x34
	public ClanWarChampionshipStage.ChampionshipRoundType StageType; // 0x38
	public ClanWarChampionshipStage.EStage Stage; // 0x3C
	public long CurStageEndTime; // 0x40
	public uint CurPoints; // 0x48
	public uint CurRankInEliminator; // 0x4C
	public string CurRankRegion; // 0x50
	public bool isLastRound; // 0x58
	public uint LastEliminatorRankAdvance; // 0x5C
	public uint LastQualifierScoreAdvance; // 0x60
	public List<AwardDesc> awards; // 0x68

	// Methods

	// RVA: 0x4763A58 Offset: 0x4763A58 VA: 0x4763A58
	public uint GetStageID() { }

	// RVA: 0x4763AD4 Offset: 0x4763AD4 VA: 0x4763AD4 Slot: 3
	public override string ToString() { }

	// RVA: 0x4763BA4 Offset: 0x4763BA4 VA: 0x4763BA4
	public void .ctor() { }

	// RVA: 0x4763BAC Offset: 0x4763BAC VA: 0x4763BAC
	public string <>iFixBaseProxy_ToString() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EStage // TypeDefIndex: 25627
{

	// Fields
	public int value__; // 0x0
	public const ClanWarChampionshipStage.EStage None = 0;
	public const ClanWarChampionshipStage.EStage QualifierWarmUp = 1;
	public const ClanWarChampionshipStage.EStage QualifierMatch = 2;
	public const ClanWarChampionshipStage.EStage QualifierSettlement = 3;
	public const ClanWarChampionshipStage.EStage EliminatorWarmUp = 4;
	public const ClanWarChampionshipStage.EStage EliminatorMatch = 5;
	public const ClanWarChampionshipStage.EStage EliminatorSettlement = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ChampionshipRoundType // TypeDefIndex: 25628
{

	// Fields
	public int value__; // 0x0
	public const ClanWarChampionshipStage.ChampionshipRoundType Qualifier = 1;
	public const ClanWarChampionshipStage.ChampionshipRoundType Eliminator = 2;
}
