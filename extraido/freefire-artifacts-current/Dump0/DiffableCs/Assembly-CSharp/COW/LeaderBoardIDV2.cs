// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LeaderBoardIDV2 // TypeDefIndex: 26328
{

	// Fields
	public uint ID; // 0x10

	// Properties
	public LeaderBoardIDV2.EBoardType BoardType { get; }
	public uint Param1 { get; }
	public uint Param2 { get; }
	public uint Param3 { get; }

	// Methods

	// RVA: 0x49CCCE8 Offset: 0x49CCCE8 VA: 0x49CCCE8
	public LeaderBoardIDV2.EBoardType get_BoardType() { }

	// RVA: 0x49CCE18 Offset: 0x49CCE18 VA: 0x49CCE18
	public uint get_Param1() { }

	// RVA: 0x49CCF48 Offset: 0x49CCF48 VA: 0x49CCF48
	public uint get_Param2() { }

	// RVA: 0x49CD078 Offset: 0x49CD078 VA: 0x49CD078
	public uint get_Param3() { }

	// RVA: 0x49CD188 Offset: 0x49CD188 VA: 0x49CD188
	public void .ctor(uint id) { }

	// RVA: 0x49CD1B4 Offset: 0x49CD1B4 VA: 0x49CD1B4
	public void .ctor(LeaderBoardIDV2.EBoardType type, uint param1 = 0, uint param2 = 0, uint param3 = 0) { }

	// RVA: 0x49CCD9C Offset: 0x49CCD9C VA: 0x49CCD9C
	public static LeaderBoardIDV2.EBoardType GetBoardTypeFromID(uint id) { }

	// RVA: 0x49CCECC Offset: 0x49CCECC VA: 0x49CCECC
	public static uint GetParam1FromID(uint id) { }

	// RVA: 0x49CCFFC Offset: 0x49CCFFC VA: 0x49CCFFC
	public static uint GetParam2FromID(uint id) { }

	// RVA: 0x49CD11C Offset: 0x49CD11C VA: 0x49CD11C
	public static uint GetParam3FromID(uint id) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EBoardType // TypeDefIndex: 26325
{

	// Fields
	public int value__; // 0x0
	public const LeaderBoardIDV2.EBoardType None = 0;
	public const LeaderBoardIDV2.EBoardType GuildWarIndividual = 1;
	public const LeaderBoardIDV2.EBoardType GuildWarGuild = 2;
	public const LeaderBoardIDV2.EBoardType GuildActive = 3;
	public const LeaderBoardIDV2.EBoardType GuildWarChampionship = 4;
	public const LeaderBoardIDV2.EBoardType HCRank = 5;
	public const LeaderBoardIDV2.EBoardType HCWorth = 6;
	public const LeaderBoardIDV2.EBoardType HCProfit = 7;
	public const LeaderBoardIDV2.EBoardType LimitedTimeRank = 8;
	public const LeaderBoardIDV2.EBoardType PrimeMonthly = 9;
	public const LeaderBoardIDV2.EBoardType PrimeYearly = 10;
	public const LeaderBoardIDV2.EBoardType PrimeTotally = 11;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EParam1Type // TypeDefIndex: 26326
{

	// Fields
	public int value__; // 0x0
	public const LeaderBoardIDV2.EParam1Type None = 0;
	public const LeaderBoardIDV2.EParam1Type Friend = 1;
	public const LeaderBoardIDV2.EParam1Type Region = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EParam2Type // TypeDefIndex: 26327
{

	// Fields
	public int value__; // 0x0
	public const LeaderBoardIDV2.EParam2Type None = 0;
	public const LeaderBoardIDV2.EParam2Type Ladder = 1;
}
