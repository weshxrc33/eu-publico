// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCAIProceduralConfigManager : SingletonModule<UGCAIProceduralConfigManager> // TypeDefIndex: 11963
{

	// Fields
	private List<UGCAI_Procedural_ThemeInfo> m_ThemeDataList; // 0x18
	private List<UGCAI_Procedural_Racing_Info> m_RaceThemeDataList; // 0x20
	private Dictionary<int, UGCAI_Procedural_ItemTag> m_ItemDataDic; // 0x28
	public int FirstCloudItemID; // 0x30

	// Methods

	// RVA: 0x50D8B08 Offset: 0x50D8B08 VA: 0x50D8B08 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x50D91F8 Offset: 0x50D91F8 VA: 0x50D91F8
	public List<UGCAI_Procedural_ThemeInfo> GetAllThemesData() { }

	// RVA: 0x50D9250 Offset: 0x50D9250 VA: 0x50D9250
	public List<UGCAI_Procedural_Racing_Info> GetAllRaceThemesData() { }

	// RVA: 0x50D92A8 Offset: 0x50D92A8 VA: 0x50D92A8
	public UGCAI_Procedural_ThemeInfo GetThemeDataByID(int id) { }

	// RVA: 0x50D93C8 Offset: 0x50D93C8 VA: 0x50D93C8
	public UGCAI_Procedural_Racing_Info GetRaceThemeDataByID(int id) { }

	// RVA: 0x50D94E8 Offset: 0x50D94E8 VA: 0x50D94E8
	public bool IsItemAvailable(int itemID) { }

	// RVA: 0x50D9588 Offset: 0x50D9588 VA: 0x50D9588 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x50D968C Offset: 0x50D968C VA: 0x50D968C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass7_0 // TypeDefIndex: 11961
{

	// Fields
	public int id; // 0x10

	// Methods

	// RVA: 0x50D93C0 Offset: 0x50D93C0 VA: 0x50D93C0
	public void .ctor() { }

	// RVA: 0x50D97E4 Offset: 0x50D97E4 VA: 0x50D97E4
	internal bool <GetThemeDataByID>b__0(UGCAI_Procedural_ThemeInfo data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass8_0 // TypeDefIndex: 11962
{

	// Fields
	public int id; // 0x10

	// Methods

	// RVA: 0x50D94E0 Offset: 0x50D94E0 VA: 0x50D94E0
	public void .ctor() { }

	// RVA: 0x50D9808 Offset: 0x50D9808 VA: 0x50D9808
	internal bool <GetRaceThemeDataByID>b__0(UGCAI_Procedural_Racing_Info data) { }
}
