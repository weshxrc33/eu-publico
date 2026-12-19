// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UINIP26SYSStarPickSimulator // TypeDefIndex: 15200
{

	// Methods

	// RVA: 0x18CD9AC Offset: 0x18CD9AC VA: 0x18CD9AC
	public static UINIP26SYSStarPickSimulator.HitPopup ApplyHit(UINIP26SYSStarPickSimulator.StarPickMeteor meteor, UINIP26SYSStarPickSimulator.EHitKind kind) { }

	// RVA: 0x18CDF70 Offset: 0x18CDF70 VA: 0x18CDF70
	public static void ScoreMeteor(UINIP26SYSStarPickSimulator.StarPickMeteor meteor, int nodeIndex) { }

	// RVA: 0x18CDE98 Offset: 0x18CDE98 VA: 0x18CDE98
	private static void ClampMeteorScore(UINIP26SYSStarPickSimulator.StarPickMeteor meteor) { }

	// RVA: 0x18CE0F0 Offset: 0x18CE0F0 VA: 0x18CE0F0
	private static void ReduceScoreOverflow(UINIP26SYSStarPickSimulator.StarPickMeteor meteor, int overflow) { }

	// RVA: 0x18CE2AC Offset: 0x18CE2AC VA: 0x18CE2AC
	private static int CutScore(ref int score, int overflow) { }

	// RVA: 0x18CE338 Offset: 0x18CE338 VA: 0x18CE338
	public static void AppendMeteorHits(List<UINIP26SYSStarPickSimulator.StarPickHit> hits, UINIP26SYSStarPickSimulator.StarPickMeteor meteor) { }

	// RVA: 0x18CE6C4 Offset: 0x18CE6C4 VA: 0x18CE6C4
	public static void FinalizeLucky(UINIP26SYSStarPickSimulator.StarPickRound round) { }

	// RVA: 0x18CE39C Offset: 0x18CE39C VA: 0x18CE39C
	private static void AppendVisualHits(List<UINIP26SYSStarPickSimulator.StarPickHit> hits, UINIP26SYSStarPickSimulator.StarPickMeteor meteor) { }

	// RVA: 0x18CE9B0 Offset: 0x18CE9B0 VA: 0x18CE9B0
	private static UINIP26SYSStarPickSimulator.StarPickHit CreateHit(UINIP26SYSStarPickSimulator.EHitKind kind, int score, int lighthouseScore) { }

	// RVA: 0x18CEA74 Offset: 0x18CEA74 VA: 0x18CEA74
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EHitKind // TypeDefIndex: 15195
{

	// Fields
	public int value__; // 0x0
	public const UINIP26SYSStarPickSimulator.EHitKind Miss = 0;
	public const UINIP26SYSStarPickSimulator.EHitKind White = 1;
	public const UINIP26SYSStarPickSimulator.EHitKind Gold = 2;
	public const UINIP26SYSStarPickSimulator.EHitKind Red = 3;
	public const UINIP26SYSStarPickSimulator.EHitKind Lighthouse = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class StarPickHit // TypeDefIndex: 15196
{

	// Fields
	public UINIP26SYSStarPickSimulator.EHitKind Kind; // 0x10
	public int Score; // 0x14
	public int LighthouseScore; // 0x18

	// Methods

	// RVA: 0x18CEA6C Offset: 0x18CEA6C VA: 0x18CEA6C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class StarPickMeteor // TypeDefIndex: 15197
{

	// Fields
	public int Index; // 0x10
	public int WhiteHitCount; // 0x14
	public int WhiteScore; // 0x18
	public int GoldHitCount; // 0x1C
	public int GoldScore; // 0x20
	public int RedHitCount; // 0x24
	public int RedMultiplier; // 0x28
	public int LighthouseScore; // 0x2C
	public int TotalScore; // 0x30
	public bool Skipped; // 0x34

	// Methods

	// RVA: 0x18C7148 Offset: 0x18C7148 VA: 0x18C7148
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct HitPopup // TypeDefIndex: 15198
{

	// Fields
	public UINIP26SYSStarPickSimulator.EHitKind Kind; // 0x0
	public int Value; // 0x4
	public UINIP26SYSScoreFloatKind FloatKind; // 0x8
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class StarPickRound // TypeDefIndex: 15199
{

	// Fields
	public List<UINIP26SYSStarPickSimulator.StarPickHit> Hits; // 0x10
	public List<UINIP26SYSStarPickSimulator.StarPickMeteor> Meteors; // 0x18
	public int SummonCount; // 0x20
	public int WhiteScore; // 0x24
	public int GoldScore; // 0x28
	public int LighthouseScore; // 0x2C
	public int TotalScore; // 0x30
	public uint Starlight; // 0x34
	public int HighestStarScore; // 0x38
	public UINIP26SYSStarPickSimulator.StarPickMeteor LuckyMeteor; // 0x40
	public int LuckyRank; // 0x48
	public double LuckySurpassPercent; // 0x50

	// Properties
	public bool HasLuckyStar { get; }

	// Methods

	// RVA: 0x18CEA7C Offset: 0x18CEA7C VA: 0x18CEA7C
	public bool get_HasLuckyStar() { }

	// RVA: 0x18CEAF4 Offset: 0x18CEAF4 VA: 0x18CEAF4
	public void .ctor() { }
}
