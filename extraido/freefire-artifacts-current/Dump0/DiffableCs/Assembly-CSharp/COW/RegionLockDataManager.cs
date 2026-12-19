// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RegionLockDataManager : SingletonModule<RegionLockDataManager> // TypeDefIndex: 24985
{

	// Fields
	private Dictionary<string, List<string>> m_DictIPRegionToIDRegion; // 0x18
	private bool m_DataLoaded; // 0x20
	private CSVAsyncDataMap<string, RegionLock> m_DictRegionLock; // 0x28

	// Methods

	// RVA: 0x4578730 Offset: 0x4578730 VA: 0x4578730 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x457891C Offset: 0x457891C VA: 0x457891C
	protected void loadData() { }

	// RVA: 0x4578CFC Offset: 0x4578CFC VA: 0x4578CFC
	public void ReloadLockRegionData() { }

	// RVA: 0x4578DB4 Offset: 0x4578DB4 VA: 0x4578DB4 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4578E78 Offset: 0x4578E78 VA: 0x4578E78
	public string ResolveLockRegion(string requestRegion, string countryCode) { }

	// RVA: 0x45790F0 Offset: 0x45790F0 VA: 0x45790F0
	public string GetIDRegionFromIPRegion(string countryCode) { }

	// RVA: 0x45791E0 Offset: 0x45791E0 VA: 0x45791E0
	public List<string> GetIDRegionsFromIPRegion(string countryCode) { }

	// RVA: 0x45792B4 Offset: 0x45792B4 VA: 0x45792B4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24984
{

	// Fields
	public static readonly RegionLockDataManager.<>c <>9; // 0x0
	public static Func<RegionLock, string> <>9__3_0; // 0x8

	// Methods

	// RVA: 0x457935C Offset: 0x457935C VA: 0x457935C
	private static void .cctor() { }

	// RVA: 0x45793C0 Offset: 0x45793C0 VA: 0x45793C0
	public void .ctor() { }

	// RVA: 0x45793C8 Offset: 0x45793C8 VA: 0x45793C8
	internal string <OnInit>b__3_0(RegionLock value) { }
}
