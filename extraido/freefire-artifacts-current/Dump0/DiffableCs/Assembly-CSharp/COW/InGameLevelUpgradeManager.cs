// Dll : Assembly-CSharp.dll
// Namespace: COW
public class InGameLevelUpgradeManager : SingletonModule<InGameLevelUpgradeManager> // TypeDefIndex: 13733
{

	// Fields
	public static byte TeamCrystalNeedFragments; // 0x0
	private List<InGameLevelUpgradeSource> m_CompleteInGameLevelUpgradeSourceList; // 0x18
	private List<InGameLevelUpgradeSource> m_FragmentInGameLevelUpgradeSourceList; // 0x20
	private Dictionary<uint, List<InGameLevelUpgrade>> m_IDToInGameLevelUpgradeListDic; // 0x28

	// Methods

	// RVA: 0x68F2FA4 Offset: 0x68F2FA4 VA: 0x68F2FA4 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x68F3990 Offset: 0x68F3990 VA: 0x68F3990 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x68F2FFC Offset: 0x68F2FFC VA: 0x68F2FFC
	private void InitData() { }

	// RVA: 0x68F39E8 Offset: 0x68F39E8 VA: 0x68F39E8
	private void ClearData() { }

	// RVA: 0x68F3B14 Offset: 0x68F3B14 VA: 0x68F3B14
	public List<InGameLevelUpgradeSource> GetInGameLevelUpgradeSourceList(DAGDMKKHHFC upgradeGemType) { }

	// RVA: 0x68F3C08 Offset: 0x68F3C08 VA: 0x68F3C08
	public List<InGameLevelUpgrade> GetInGameLevelUpgradeList(uint loadoutID) { }

	// RVA: 0x68F3DA0 Offset: 0x68F3DA0 VA: 0x68F3DA0
	public List<InGameLevelUpgrade> GetUnlockedUpgradeListAccordingToCurrentLevel(uint currentLevel, uint loadoutID) { }

	// RVA: 0x68F4138 Offset: 0x68F4138 VA: 0x68F4138
	public InGameLevelUpgrade GetNextUpgradeData(uint currentLevel, uint loadoutID) { }

	// RVA: 0x68F4250 Offset: 0x68F4250 VA: 0x68F4250
	public void .ctor() { }

	// RVA: 0x68F42A8 Offset: 0x68F42A8 VA: 0x68F42A8
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 13731
{

	// Fields
	public static readonly InGameLevelUpgradeManager.<>c <>9; // 0x0
	public static Comparison<InGameLevelUpgrade> <>9__6_0; // 0x8

	// Methods

	// RVA: 0x68F42F8 Offset: 0x68F42F8 VA: 0x68F42F8
	private static void .cctor() { }

	// RVA: 0x68F435C Offset: 0x68F435C VA: 0x68F435C
	public void .ctor() { }

	// RVA: 0x68F4364 Offset: 0x68F4364 VA: 0x68F4364
	internal int <InitData>b__6_0(InGameLevelUpgrade a, InGameLevelUpgrade b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass10_0 // TypeDefIndex: 13732
{

	// Fields
	public List<InGameLevelUpgrade> inGameLevelUpgradeList; // 0x10
	public int i; // 0x18
	public Predicate<InGameLevelUpgrade> <>9__0; // 0x20

	// Methods

	// RVA: 0x68F4130 Offset: 0x68F4130 VA: 0x68F4130
	public void .ctor() { }

	// RVA: 0x68F4390 Offset: 0x68F4390 VA: 0x68F4390
	internal bool <GetUnlockedUpgradeListAccordingToCurrentLevel>b__0(InGameLevelUpgrade e) { }
}
