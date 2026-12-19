// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MatchResultPosterDataManager : SingletonModule<MatchResultPosterDataManager> // TypeDefIndex: 24912
{

	// Fields
	private CSVAsyncDataMap<uint, MatchResultCommentsData> m_MatchResultCommentsDataMap; // 0x18
	private CSVAsyncDataMap<uint, MatchResultShareDataConfig> m_MatchResultShareDataConfigMap; // 0x20
	private int MaxShowDataCount; // 0x28

	// Methods

	// RVA: 0x454FDD0 Offset: 0x454FDD0 VA: 0x454FDD0 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x454FED8 Offset: 0x454FED8 VA: 0x454FED8 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x454FF34 Offset: 0x454FF34 VA: 0x454FF34
	public void InitConfigAfterLogin() { }

	// RVA: 0x4550034 Offset: 0x4550034 VA: 0x4550034
	public MatchResultCommentsData GetMatchResultCommentsData(uint id) { }

	// RVA: 0x45500F8 Offset: 0x45500F8 VA: 0x45500F8
	public List<MatchResultShareShowData> GetShareDataNeedShow(uint gamemode, MatchStats matchStats) { }

	// RVA: 0x4550BA4 Offset: 0x4550BA4 VA: 0x4550BA4
	private bool CheckAndGetCurShareDataShowData(MatchResultShareDataConfig data, MatchStats matchStats, ref float value, ref bool isHighLight, ref uint level) { }

	// RVA: 0x4551034 Offset: 0x4551034 VA: 0x4551034
	private void GetDataShowLevel(MatchResultShareDataConfig data, float value, ref uint level, ref bool isHighLight) { }

	// RVA: 0x45508BC Offset: 0x45508BC VA: 0x45508BC
	public List<MatchResultShareDataConfig> GetShareDataByGameMode(uint gamemode) { }

	// RVA: 0x4551184 Offset: 0x4551184 VA: 0x4551184
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24911
{

	// Fields
	public static readonly MatchResultPosterDataManager.<>c <>9; // 0x0
	public static Comparison<MatchResultShareDataConfig> <>9__7_0; // 0x8

	// Methods

	// RVA: 0x45511E4 Offset: 0x45511E4 VA: 0x45511E4
	private static void .cctor() { }

	// RVA: 0x4551248 Offset: 0x4551248 VA: 0x4551248
	public void .ctor() { }

	// RVA: 0x4551250 Offset: 0x4551250 VA: 0x4551250
	internal int <GetShareDataNeedShow>b__7_0(MatchResultShareDataConfig a, MatchResultShareDataConfig b) { }
}
