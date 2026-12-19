// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GameModeStatsRankManager : SingletonModule<GameModeStatsRankManager> // TypeDefIndex: 24872
{

	// Fields
	private List<GameModeStatsRank> m_GameModeStatsRankList; // 0x18

	// Methods

	// RVA: 0x453C834 Offset: 0x453C834 VA: 0x453C834 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x453C8E4 Offset: 0x453C8E4 VA: 0x453C8E4 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x453CB48 Offset: 0x453CB48 VA: 0x453CB48
	public GameModeStatsRank GetGameModeStatsRankDataByPoint(uint point) { }

	// RVA: 0x453CD44 Offset: 0x453CD44 VA: 0x453CD44
	public List<GameModeStatsRank> GetGameModeStatsRankList() { }

	// RVA: 0x453CDA4 Offset: 0x453CDA4 VA: 0x453CDA4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24871
{

	// Fields
	public static readonly GameModeStatsRankManager.<>c <>9; // 0x0
	public static Converter<CSVBaseData, GameModeStatsRank> <>9__2_0; // 0x8

	// Methods

	// RVA: 0x453CE4C Offset: 0x453CE4C VA: 0x453CE4C
	private static void .cctor() { }

	// RVA: 0x453CEB0 Offset: 0x453CEB0 VA: 0x453CEB0
	public void .ctor() { }

	// RVA: 0x453CEB8 Offset: 0x453CEB8 VA: 0x453CEB8
	internal GameModeStatsRank <OnInit>b__2_0(CSVBaseData input) { }
}
