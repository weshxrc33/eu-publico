// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class NewbieRecommendWeaponDetailDataManager : SingletonModule<NewbieRecommendWeaponDetailDataManager> // TypeDefIndex: 27578
{

	// Fields
	private List<NewbieWeaponRecommendData> m_NewbieWeaponRecommendDataLists; // 0x18
	private CSVAsyncDataMap<uint, NewbieWeaponRecommendData> m_CsvData; // 0x20
	private CSVAsyncDataMap<uint, NewbieWeaponRecommendDetailData> m_NewbieWeaponConfigDict; // 0x28
	private Dictionary<uint, List<NewbieWeaponRecommendData>> m_ShowTypeToRecommendWeaponTypes; // 0x30
	private List<NewbieWeaponRecommendData> m_NewbieRecommendWeaponTypes; // 0x38
	private List<NewbieWeaponRecommendData> m_OtherWeaponTypeShow; // 0x40
	private Dictionary<uint, List<NewbieWeaponRecommendDetailData>> m_WeaponTypeToRecommendWeapon; // 0x48
	private bool m_Init; // 0x50
	public const int MAX_DETAIL_DATA_COUNT = 2;
	public const int WEAPONTYPES_MAX_COUNT = 9;
	private bool m_HaveRefreshAnyWeaponType; // 0x51

	// Methods

	// RVA: 0x4E55210 Offset: 0x4E55210 VA: 0x4E55210 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4E5526C Offset: 0x4E5526C VA: 0x4E5526C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4E553E4 Offset: 0x4E553E4 VA: 0x4E553E4 Slot: 9
	public override bool NeedResetCleanup() { }

	// RVA: 0x4E55444 Offset: 0x4E55444 VA: 0x4E55444
	public void ReSetInit() { }

	// RVA: 0x4E5549C Offset: 0x4E5549C VA: 0x4E5549C
	public void InitCsvData() { }

	// RVA: 0x4E555F0 Offset: 0x4E555F0 VA: 0x4E555F0
	public NewbieWeaponRecommendDetailData GetNewWeaponRecommendDetailData(uint weaponId) { }

	// RVA: 0x4E556B4 Offset: 0x4E556B4 VA: 0x4E556B4
	public void RefreshNewbieShowWeapon() { }

	// RVA: 0x4E56608 Offset: 0x4E56608 VA: 0x4E56608
	public List<NewbieWeaponRecommendData> GetNewbieRecommendWeaponTypes() { }

	// RVA: 0x4E56668 Offset: 0x4E56668 VA: 0x4E56668
	public List<NewbieWeaponRecommendData> GetOtherShowWeaponTypes() { }

	// RVA: 0x4E566C8 Offset: 0x4E566C8 VA: 0x4E566C8
	public List<NewbieWeaponRecommendDetailData> GetNewbieRecommendWeaponByType(uint weaponType) { }

	// RVA: 0x4E5678C Offset: 0x4E5678C VA: 0x4E5678C
	private bool IsOverNewbieRecommendWeaponExp(uint weaponId) { }

	// RVA: 0x4E56890 Offset: 0x4E56890 VA: 0x4E56890
	private bool IsAnyWeaponOverNewbieRecommendWeaponExp(NewbieWeaponRecommendData data) { }

	// RVA: 0x4E56954 Offset: 0x4E56954 VA: 0x4E56954
	public bool IsNewbieRecommendWeapon(uint weaponId) { }

	// RVA: 0x4E56B38 Offset: 0x4E56B38 VA: 0x4E56B38
	public bool HaveRefreshWeaponType() { }

	// RVA: 0x4E56B98 Offset: 0x4E56B98 VA: 0x4E56B98
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4E56D30 Offset: 0x4E56D30 VA: 0x4E56D30
	private int <RefreshNewbieShowWeapon>b__17_1(NewbieWeaponRecommendData x, NewbieWeaponRecommendData y) { }

	[CompilerGenerated]
	// RVA: 0x4E56E48 Offset: 0x4E56E48 VA: 0x4E56E48
	private int <RefreshNewbieShowWeapon>b__17_2(NewbieWeaponRecommendDetailData x, NewbieWeaponRecommendDetailData y) { }

	// RVA: 0x4E56F5C Offset: 0x4E56F5C VA: 0x4E56F5C
	public bool <>iFixBaseProxy_NeedResetCleanup() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27577
{

	// Fields
	public static readonly NewbieRecommendWeaponDetailDataManager.<>c <>9; // 0x0
	public static Comparison<NewbieWeaponRecommendData> <>9__17_0; // 0x8

	// Methods

	// RVA: 0x4E56FBC Offset: 0x4E56FBC VA: 0x4E56FBC
	private static void .cctor() { }

	// RVA: 0x4E57020 Offset: 0x4E57020 VA: 0x4E57020
	public void .ctor() { }

	// RVA: 0x4E57028 Offset: 0x4E57028 VA: 0x4E57028
	internal int <RefreshNewbieShowWeapon>b__17_0(NewbieWeaponRecommendData x, NewbieWeaponRecommendData y) { }
}
