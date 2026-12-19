// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ClanWarV2Stage // TypeDefIndex: 25637
{

	// Fields
	public static ClanWarV2Stage INVALID; // 0x0
	private uint m_StageID; // 0x10
	public ulong EndTimeStamp; // 0x18

	// Properties
	public uint StageID { get; }
	public uint Season { get; }
	public uint Round { get; }
	public ClanWarV2Stage.EStage StageType { get; }

	// Methods

	// RVA: 0x476AFE0 Offset: 0x476AFE0 VA: 0x476AFE0
	public uint get_StageID() { }

	// RVA: 0x476B038 Offset: 0x476B038 VA: 0x476B038
	public uint get_Season() { }

	// RVA: 0x476B0A0 Offset: 0x476B0A0 VA: 0x476B0A0
	public uint get_Round() { }

	// RVA: 0x476B120 Offset: 0x476B120 VA: 0x476B120
	public ClanWarV2Stage.EStage get_StageType() { }

	// RVA: 0x476B190 Offset: 0x476B190 VA: 0x476B190
	public void .ctor(uint season, uint round, uint stage) { }

	// RVA: 0x476B298 Offset: 0x476B298 VA: 0x476B298
	public static uint ConvertToStageID(uint season, uint round, uint stage) { }

	// RVA: 0x476B318 Offset: 0x476B318 VA: 0x476B318 Slot: 3
	public override string ToString() { }

	// RVA: 0x476B37C Offset: 0x476B37C VA: 0x476B37C
	private static void .cctor() { }

	// RVA: 0x476B3E8 Offset: 0x476B3E8 VA: 0x476B3E8
	public string <>iFixBaseProxy_ToString() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EStage // TypeDefIndex: 25636
{

	// Fields
	public int value__; // 0x0
	public const ClanWarV2Stage.EStage None = 0;
	public const ClanWarV2Stage.EStage BeforeFirstSeason = 1;
	public const ClanWarV2Stage.EStage SeasonTrans = 2;
	public const ClanWarV2Stage.EStage SeasonPre = 3;
	public const ClanWarV2Stage.EStage RoundTrans = 4;
	public const ClanWarV2Stage.EStage WarmUp = 5;
	public const ClanWarV2Stage.EStage Opening = 6;
	public const ClanWarV2Stage.EStage Settling = 7;
	public const ClanWarV2Stage.EStage SeasonEnding = 8;
	public const ClanWarV2Stage.EStage Intermission = 9;
}
