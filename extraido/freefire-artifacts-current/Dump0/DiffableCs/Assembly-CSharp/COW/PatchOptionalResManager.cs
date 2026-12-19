// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PatchOptionalResManager : SingletonModule<PatchOptionalResManager> // TypeDefIndex: 11743
{

	// Fields
	private List<PatchOptionalCategoryManagerData> m_CategoryManagerDataList; // 0x18
	private List<PatchOptionalTypeManagerData> m_TypeManagerDataList; // 0x20
	private Dictionary<uint, PatchOptionalResManagerData> m_ResManagaerDict; // 0x28
	private List<PatchOptionalOldResourceData> m_OldFileResource; // 0x30
	private List<PatchOptionalResDefData> m_RedefDataList; // 0x38
	private List<PatchOptionalResDefHotData> m_ReDefDeleteHotDataList; // 0x40
	private Dictionary<uint, List<uint>> m_ResTypeOptionalRedefIdDict; // 0x48
	private List<uint> m_SortedRecommendHotSortShowIdList; // 0x50
	private List<uint> m_SortedAllShowTagOptionalRedefIdWithoutRecommend; // 0x58
	private List<uint> m_SortedAllShowTagOptionalRedefIdWithRecommend; // 0x60
	private OptionalDownloadClientType clientType; // 0x68
	private static Dictionary<uint, uint> DownloadQualityMap; // 0x0
	private const string DELTED_KEYTAG = "_DeletedTag";
	public const string MAP_DOWNLOAD_KEY = "MAPDOWNLOAD_{0}";

	// Methods

	// RVA: 0x4DE6BB4 Offset: 0x4DE6BB4 VA: 0x4DE6BB4 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4DE6C08 Offset: 0x4DE6C08 VA: 0x4DE6C08 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4DE7718 Offset: 0x4DE7718 VA: 0x4DE7718
	private void LoadPatchOptionalOldResourceCSV() { }

	// RVA: 0x4DE7050 Offset: 0x4DE7050 VA: 0x4DE7050
	private void LoadPatchOptionalTypeManagerCSV() { }

	// RVA: 0x4DE6D2C Offset: 0x4DE6D2C VA: 0x4DE6D2C
	private void LoadPatchOptionalResManagerCSV() { }

	// RVA: 0x4DE7DE8 Offset: 0x4DE7DE8 VA: 0x4DE7DE8
	private void LoadPatchOptionalResDefHotDataCSV() { }

	// RVA: 0x4DE7A80 Offset: 0x4DE7A80 VA: 0x4DE7A80
	private void LoadPatchOptionalResDefCSV() { }

	// RVA: 0x4DE73B0 Offset: 0x4DE73B0 VA: 0x4DE73B0
	private void LoadPatchOptioanlCategoryManagerCSV() { }

	// RVA: 0x4DE8158 Offset: 0x4DE8158 VA: 0x4DE8158
	private void ProcessOptionalRedefIdData() { }

	// RVA: 0x4DE8BDC Offset: 0x4DE8BDC VA: 0x4DE8BDC
	public List<PatchOptionalResDefData> GetPatchOptionalResDefDatas() { }

	// RVA: 0x4DE8504 Offset: 0x4DE8504 VA: 0x4DE8504
	private void InitShowOptionalRedefIdList() { }

	// RVA: 0x4DE8D78 Offset: 0x4DE8D78 VA: 0x4DE8D78
	public List<uint> GetShowOptionalReDefId(bool needHotSort = false) { }

	// RVA: 0x4DE8890 Offset: 0x4DE8890 VA: 0x4DE8890
	private void InitRecommendOptionalRedefIdList() { }

	// RVA: 0x4DE8DEC Offset: 0x4DE8DEC VA: 0x4DE8DEC
	public List<uint> GetRecommendOptionalRedefIdList() { }

	// RVA: 0x4DE8E44 Offset: 0x4DE8E44 VA: 0x4DE8E44
	public int HotSort(uint x, uint y) { }

	// RVA: 0x4DE8EEC Offset: 0x4DE8EEC VA: 0x4DE8EEC
	public bool CheckThisPackHaveBeRelativedDeleted(uint optionalRedefID) { }

	// RVA: 0x4DE91F4 Offset: 0x4DE91F4 VA: 0x4DE91F4
	public List<uint> GetNeedDeleteResOptionalReDefIdList() { }

	// RVA: 0x4DE95DC Offset: 0x4DE95DC VA: 0x4DE95DC
	public PatchOptionalCategoryManagerData GetPatchOptionaShowData(uint OptionalReDefId) { }

	// RVA: 0x4DE9724 Offset: 0x4DE9724 VA: 0x4DE9724
	public bool IsRecommengTag(uint tag) { }

	// RVA: 0x4DE9928 Offset: 0x4DE9928 VA: 0x4DE9928
	public PatchOptionalTypeManagerData GetTypeData(uint typeId) { }

	// RVA: 0x4DE8C3C Offset: 0x4DE8C3C VA: 0x4DE8C3C
	public PatchOptionalResManagerData GetResManagerData(uint OptionalReDefId) { }

	// RVA: 0x4DE9A74 Offset: 0x4DE9A74 VA: 0x4DE9A74
	public bool GetDownloadState(uint tagId) { }

	// RVA: 0x4DE9BCC Offset: 0x4DE9BCC VA: 0x4DE9BCC
	public List<uint> GetNeedAutoDownloadResOptionalReDefIdList(List<uint> tagIdList) { }

	// RVA: 0x4DEA130 Offset: 0x4DEA130 VA: 0x4DEA130
	public void UpdateLocalMapDownloadInfo(uint optionalReDefID, bool isDownloaded) { }

	// RVA: 0x4DEA314 Offset: 0x4DEA314 VA: 0x4DEA314
	public void ProcessPatchOptionalResManagerData(List<PatchOptionalResManagerUpdateDesc> PatchOptionalResManagerDataUpdateList) { }

	// RVA: 0x4DEA74C Offset: 0x4DEA74C VA: 0x4DEA74C
	public List<uint> GetSortedTypeIdList() { }

	// RVA: 0x4DEAA14 Offset: 0x4DEAA14 VA: 0x4DEAA14
	public List<string> GetOldResourceFileAbName() { }

	// RVA: 0x4DEAD68 Offset: 0x4DEAD68 VA: 0x4DEAD68
	public List<uint> GetResDownloadTypeOptionalRedefIdList(uint resdownloadType) { }

	// RVA: 0x4DEAE64 Offset: 0x4DEAE64 VA: 0x4DEAE64
	public void .ctor() { }

	// RVA: 0x4DEB180 Offset: 0x4DEB180 VA: 0x4DEB180
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass31_0 // TypeDefIndex: 11740
{

	// Fields
	public uint OptionalReDefId; // 0x10

	// Methods

	// RVA: 0x4DE971C Offset: 0x4DE971C VA: 0x4DE971C
	public void .ctor() { }

	// RVA: 0x4DEB2A8 Offset: 0x4DEB2A8 VA: 0x4DEB2A8
	internal bool <GetPatchOptionaShowData>b__0(PatchOptionalCategoryManagerData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass32_0 // TypeDefIndex: 11741
{

	// Fields
	public uint tag; // 0x10
	public PatchOptionalCategoryManagerData show_data; // 0x18

	// Methods

	// RVA: 0x4DE9920 Offset: 0x4DE9920 VA: 0x4DE9920
	public void .ctor() { }

	// RVA: 0x4DEB2CC Offset: 0x4DEB2CC VA: 0x4DEB2CC
	internal bool <IsRecommengTag>b__0(PatchOptionalCategoryManagerData item) { }

	// RVA: 0x4DEB2F0 Offset: 0x4DEB2F0 VA: 0x4DEB2F0
	internal bool <IsRecommengTag>b__1(PatchOptionalTypeManagerData item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass33_0 // TypeDefIndex: 11742
{

	// Fields
	public uint typeId; // 0x10

	// Methods

	// RVA: 0x4DE9A6C Offset: 0x4DE9A6C VA: 0x4DE9A6C
	public void .ctor() { }

	// RVA: 0x4DEB320 Offset: 0x4DEB320 VA: 0x4DEB320
	internal bool <GetTypeData>b__0(PatchOptionalTypeManagerData a) { }
}
