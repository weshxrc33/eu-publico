// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LoadoutSupportBuffDataManager : SingletonModule<LoadoutSupportBuffDataManager> // TypeDefIndex: 11644
{

	// Fields
	public List<LoadoutSupportBuffData> m_LoadoutSupportBuffDataList; // 0x18
	public Dictionary<uint, LoadoutSupportBuffData> m_LoadoutSupportBuffDataDic; // 0x20
	private List<uint> m_LoadoutSupportBuffSlotUnlockCosts; // 0x28

	// Methods

	// RVA: 0x4CB39B4 Offset: 0x4CB39B4 VA: 0x4CB39B4 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4CB3F48 Offset: 0x4CB3F48 VA: 0x4CB3F48 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4CB4060 Offset: 0x4CB4060 VA: 0x4CB4060
	public List<LoadoutSupportBuffData> GetAllLoadoutSupportBuffData() { }

	// RVA: 0x4CB40B8 Offset: 0x4CB40B8 VA: 0x4CB40B8
	public LoadoutSupportBuffData GetLoadoutSupportBuffData(uint id) { }

	// RVA: 0x4CB4198 Offset: 0x4CB4198 VA: 0x4CB4198
	public uint GetLoadoutSupportBuffSlotUnlockCost(int index) { }

	// RVA: 0x4CB43F0 Offset: 0x4CB43F0 VA: 0x4CB43F0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 11643
{

	// Fields
	public static readonly LoadoutSupportBuffDataManager.<>c <>9; // 0x0
	public static Comparison<LoadoutSupportBuffData> <>9__3_0; // 0x8

	// Methods

	// RVA: 0x4CB4448 Offset: 0x4CB4448 VA: 0x4CB4448
	private static void .cctor() { }

	// RVA: 0x4CB44AC Offset: 0x4CB44AC VA: 0x4CB44AC
	public void .ctor() { }

	// RVA: 0x4CB44B4 Offset: 0x4CB44B4 VA: 0x4CB44B4
	internal int <OnInit>b__3_0(LoadoutSupportBuffData a, LoadoutSupportBuffData b) { }
}
