// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class PCMatchResultScoreConfigDataManager : SingletonModule<PCMatchResultScoreConfigDataManager> // TypeDefIndex: 24958
{

	// Fields
	private const string overrideFileName = "scorelist.json";
	private MatchResultScoreListConfig m_ScoreListConfig; // 0x18

	// Properties
	public MatchResultScoreListConfig ScoreList { get; }

	// Methods

	// RVA: 0x456D608 Offset: 0x456D608 VA: 0x456D608
	public MatchResultScoreListConfig get_ScoreList() { }

	// RVA: 0x456D668 Offset: 0x456D668 VA: 0x456D668 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x456D994 Offset: 0x456D994 VA: 0x456D994
	public uint GetScorePerKillByGroup(uint group) { }

	// RVA: 0x456DA4C Offset: 0x456DA4C VA: 0x456DA4C
	public uint GetScoreByRankAndGroup(uint group, uint rank) { }

	// RVA: 0x456DB60 Offset: 0x456DB60 VA: 0x456DB60 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x456DBBC Offset: 0x456DBBC VA: 0x456DBBC
	public void .ctor() { }
}
