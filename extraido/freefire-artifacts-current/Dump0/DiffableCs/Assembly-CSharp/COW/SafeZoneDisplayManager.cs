// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SafeZoneDisplayManager : SingletonModule<SafeZoneDisplayManager> // TypeDefIndex: 11855
{

	// Fields
	private CSVAsyncDataMap<uint, SafeZoneDisplayData> m_DataMap; // 0x18

	// Methods

	// RVA: 0x500B7B4 Offset: 0x500B7B4 VA: 0x500B7B4 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x500B8B4 Offset: 0x500B8B4 VA: 0x500B8B4 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x500B948 Offset: 0x500B948 VA: 0x500B948
	public SafeZoneDisplayData GetDataByID(uint id) { }

	// RVA: 0x500BA0C Offset: 0x500BA0C VA: 0x500BA0C
	public SafeZoneDisplayData GetDataByDamage(float damage) { }

	// RVA: 0x500BC44 Offset: 0x500BC44 VA: 0x500BC44
	public List<SafeZoneDisplayData> GetAllData() { }

	// RVA: 0x500BFE0 Offset: 0x500BFE0 VA: 0x500BFE0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 11854
{

	// Fields
	public static readonly SafeZoneDisplayManager.<>c <>9; // 0x0
	public static Comparison<SafeZoneDisplayData> <>9__5_0; // 0x8

	// Methods

	// RVA: 0x500C038 Offset: 0x500C038 VA: 0x500C038
	private static void .cctor() { }

	// RVA: 0x500C09C Offset: 0x500C09C VA: 0x500C09C
	public void .ctor() { }

	// RVA: 0x500C0A4 Offset: 0x500C0A4 VA: 0x500C0A4
	internal int <GetAllData>b__5_0(SafeZoneDisplayData left, SafeZoneDisplayData right) { }
}
