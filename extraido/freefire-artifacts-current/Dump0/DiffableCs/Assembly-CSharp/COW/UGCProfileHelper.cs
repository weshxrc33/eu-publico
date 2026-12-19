// Dll : Assembly-CSharp.dll
// Namespace: COW
[Extension]
public static class UGCProfileHelper // TypeDefIndex: 14245
{

	// Methods

	[Extension]
	// RVA: 0x77CFCF0 Offset: 0x77CFCF0 VA: 0x77CFCF0
	public static bool IsUGCGame(NDBAPALGBFN gameMode) { }

	[Extension]
	// RVA: 0x77CFD50 Offset: 0x77CFD50 VA: 0x77CFD50
	public static int ExtractTeamCount(UGCMatchStats stats) { }

	[Extension]
	// RVA: 0x77CFDE4 Offset: 0x77CFDE4 VA: 0x77CFDE4
	public static int ExtractMaxTeammateCount(UGCMatchStats stats) { }

	[Extension]
	// RVA: 0x77CFEF4 Offset: 0x77CFEF4 VA: 0x77CFEF4
	public static int ExtractSelfRank(UGCMatchStats stats) { }

	[Extension]
	// RVA: 0x77D00A8 Offset: 0x77D00A8 VA: 0x77D00A8
	public static int ExtractSelfKillCount(UGCMatchStats stats) { }

	[Extension]
	// RVA: 0x77D039C Offset: 0x77D039C VA: 0x77D039C
	public static UGCPlayerStats ExtractSelfStatsFromAllPlayers(UGCMatchStats stats) { }

	[Extension]
	// RVA: 0x77D0258 Offset: 0x77D0258 VA: 0x77D0258
	public static UGCPlayerStats ExtractSelfStats(UGCMatchStats stats) { }

	[Extension]
	// RVA: 0x77CFF6C Offset: 0x77CFF6C VA: 0x77CFF6C
	public static UGCTeamStats ExtractSelfTeamStats(UGCMatchStats stats) { }

	[Extension]
	// RVA: 0x77D0718 Offset: 0x77D0718 VA: 0x77D0718
	public static bool IsTeammate(UGCMatchStats stats, ulong accountID, out bool foundUser) { }

	[IDTag(1)]
	[Extension]
	// RVA: 0x77D08B0 Offset: 0x77D08B0 VA: 0x77D08B0
	public static string Print(UGCMatchStats stats) { }

	[IDTag(0)]
	[Extension]
	// RVA: 0x77D0C30 Offset: 0x77D0C30 VA: 0x77D0C30
	public static void Print(UGCTeamStats teamStats, ref StringBuilder sb) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14242
{

	// Fields
	public static readonly UGCProfileHelper.<>c <>9; // 0x0
	public static Predicate<int> <>9__4_0; // 0x8

	// Methods

	// RVA: 0x77D1138 Offset: 0x77D1138 VA: 0x77D1138
	private static void .cctor() { }

	// RVA: 0x77D119C Offset: 0x77D119C VA: 0x77D119C
	public void .ctor() { }

	// RVA: 0x77D11A4 Offset: 0x77D11A4 VA: 0x77D11A4
	internal bool <ExtractSelfKillCount>b__4_0(int x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass6_0 // TypeDefIndex: 14243
{

	// Fields
	public UGCMatchStats stats; // 0x10

	// Methods

	// RVA: 0x77D0708 Offset: 0x77D0708 VA: 0x77D0708
	public void .ctor() { }

	// RVA: 0x77D11B0 Offset: 0x77D11B0 VA: 0x77D11B0
	internal bool <ExtractSelfStats>b__0(UGCPlayerStats x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass7_0 // TypeDefIndex: 14244
{

	// Fields
	public UGCMatchStats stats; // 0x10

	// Methods

	// RVA: 0x77D0710 Offset: 0x77D0710 VA: 0x77D0710
	public void .ctor() { }

	// RVA: 0x77D11E0 Offset: 0x77D11E0 VA: 0x77D11E0
	internal bool <ExtractSelfTeamStats>b__0(UGCTeamStats x) { }
}
