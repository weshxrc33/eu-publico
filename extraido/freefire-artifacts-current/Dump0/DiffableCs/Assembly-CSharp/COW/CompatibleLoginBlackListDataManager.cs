// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CompatibleLoginBlackListDataManager : SingletonModule<CompatibleLoginBlackListDataManager> // TypeDefIndex: 24785
{

	// Fields
	private HashSet<string> m_BlackListNavigationNames; // 0x18

	// Properties
	private HashSet<string> BlackListNavigationNames { get; }

	// Methods

	// RVA: 0x44ED780 Offset: 0x44ED780 VA: 0x44ED780
	private HashSet<string> get_BlackListNavigationNames() { }

	// RVA: 0x44EDA8C Offset: 0x44EDA8C VA: 0x44EDA8C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x44EDB28 Offset: 0x44EDB28 VA: 0x44EDB28 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x44EDB84 Offset: 0x44EDB84 VA: 0x44EDB84
	public bool NavigationCanAccess(string navigationName) { }

	// RVA: 0x44EDC68 Offset: 0x44EDC68 VA: 0x44EDC68
	public bool IsInBlackList(string name) { }

	// RVA: 0x44EDD4C Offset: 0x44EDD4C VA: 0x44EDD4C
	public void .ctor() { }
}
