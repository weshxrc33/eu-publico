// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BirthdayConfigDataManager : SingletonModule<BirthdayConfigDataManager> // TypeDefIndex: 24743
{

	// Fields
	private CSVAsyncDataMap<uint, BirthdayConfigData> m_Dict; // 0x18

	// Methods

	// RVA: 0x44D316C Offset: 0x44D316C VA: 0x44D316C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x44D3274 Offset: 0x44D3274 VA: 0x44D3274 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x44D3310 Offset: 0x44D3310 VA: 0x44D3310 Slot: 9
	public override bool NeedResetCleanup() { }

	// RVA: 0x44D3370 Offset: 0x44D3370 VA: 0x44D3370
	public BirthdayConfigData GetBirthdayConfigDataById(uint id) { }

	// RVA: 0x44D3434 Offset: 0x44D3434 VA: 0x44D3434
	public List<BirthdayConfigData> GetBirthdayConfigDataList() { }

	// RVA: 0x44D3818 Offset: 0x44D3818 VA: 0x44D3818
	public List<uint> GetBirthdayConfigAchievementIdList() { }

	// RVA: 0x44D3B20 Offset: 0x44D3B20 VA: 0x44D3B20
	public uint GetAnniversaryYear(uint days) { }

	// RVA: 0x44D42FC Offset: 0x44D42FC VA: 0x44D42FC
	public uint GetRegisterDays() { }

	// RVA: 0x44D45E8 Offset: 0x44D45E8 VA: 0x44D45E8
	public DateTime GetAnniversaryDatTime(uint anniversary) { }

	// RVA: 0x44D4784 Offset: 0x44D4784 VA: 0x44D4784
	public void .ctor() { }

	// RVA: 0x44D482C Offset: 0x44D482C VA: 0x44D482C
	public bool <>iFixBaseProxy_NeedResetCleanup() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24742
{

	// Fields
	public static readonly BirthdayConfigDataManager.<>c <>9; // 0x0
	public static Comparison<BirthdayConfigData> <>9__5_0; // 0x8

	// Methods

	// RVA: 0x44D488C Offset: 0x44D488C VA: 0x44D488C
	private static void .cctor() { }

	// RVA: 0x44D48F0 Offset: 0x44D48F0 VA: 0x44D48F0
	public void .ctor() { }

	// RVA: 0x44D48F8 Offset: 0x44D48F8 VA: 0x44D48F8
	internal int <GetBirthdayConfigDataList>b__5_0(BirthdayConfigData a, BirthdayConfigData b) { }
}
