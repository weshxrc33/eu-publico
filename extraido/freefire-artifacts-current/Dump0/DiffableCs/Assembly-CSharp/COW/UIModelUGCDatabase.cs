// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelUGCDatabase : UIBaseModel // TypeDefIndex: 27362
{

	// Fields
	public const uint PropID_LeaderboardChanged = 2;
	public const uint PropID_AssociationDataStorageChanged = 4;
	public const uint PropID_PlatformInfosChanged = 8;
	public const uint PropID_DataStorageChanged = 16;
	private Dictionary<string, WorkshopDataStorage> m_DataStorageDict; // 0x20
	private Dictionary<ulong, DataStoragePlatformInfo> m_PlatformInfoDict; // 0x28
	private Dictionary<string, UIModelUGCDatabase.LeaderboardCache> m_LeaderboardCacheDict; // 0x30
	private UniqueIDGenerator m_RequestIDGenerator; // 0x38
	private bool m_PlatformLeaderboardSwitch; // 0x40

	// Properties
	public bool PlatformLeaderboardSwitch { get; set; }

	// Methods

	// RVA: 0x4D8ECDC Offset: 0x4D8ECDC VA: 0x4D8ECDC Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4D8ED3C Offset: 0x4D8ED3C VA: 0x4D8ED3C
	public bool get_PlatformLeaderboardSwitch() { }

	// RVA: 0x4D8ED94 Offset: 0x4D8ED94 VA: 0x4D8ED94
	internal void set_PlatformLeaderboardSwitch(bool value) { }

	// RVA: 0x4D8EDFC Offset: 0x4D8EDFC VA: 0x4D8EDFC Slot: 4
	public override void Init() { }

	// RVA: 0x4D8F01C Offset: 0x4D8F01C VA: 0x4D8F01C
	public WorkshopLeaderboard GetLeaderboardFromCache(string workshopCode, string leaderboardName) { }

	// RVA: 0x4D8F298 Offset: 0x4D8F298 VA: 0x4D8F298
	public WorkshopLeaderboardContent GetLeaderboardContentFromCache(string workshopCode, string leaderboardName, string key) { }

	// RVA: 0x4D8F4B0 Offset: 0x4D8F4B0 VA: 0x4D8F4B0
	public bool FindLeaderboardContentFromCache(string workshopCode, string leaderboardName, string key, out int index, out WorkshopLeaderboardContent content) { }

	// RVA: 0x4D8F644 Offset: 0x4D8F644 VA: 0x4D8F644
	public WorkshopDataStorage GetAssociationDataStorageFromCache(string workshopCode, string sheetName) { }

	// RVA: 0x4D8F780 Offset: 0x4D8F780 VA: 0x4D8F780
	public WorkshopDataStorageContent GetDataStorageContentByKey(string workshopCode, string sheetName, string key) { }

	// RVA: 0x4D8FAD8 Offset: 0x4D8FAD8 VA: 0x4D8FAD8
	public DataStoragePlatformInfo GetPlatformInfo(ulong accountId) { }

	// RVA: 0x4D8FB9C Offset: 0x4D8FB9C VA: 0x4D8FB9C
	public bool HasPlatformInfo(ulong accountId) { }

	// RVA: 0x4D8FC3C Offset: 0x4D8FC3C VA: 0x4D8FC3C
	public void ClearLeaderboardCache(string workshopCode, string leaderboardName) { }

	// RVA: 0x4D8FD60 Offset: 0x4D8FD60 VA: 0x4D8FD60
	public string DatabaseDataToString(JIEBAOPFLAM data) { }

	// RVA: 0x4D90524 Offset: 0x4D90524 VA: 0x4D90524
	public void RequestGetWorkshopLeaderboard(string workshopCode, string leaderboardName) { }

	// RVA: 0x4D908EC Offset: 0x4D908EC VA: 0x4D908EC
	public void RequestGetAssociationDataStorage(string workshopCode, string sheetName, IEnumerable<WorkshopLeaderboardContent> leaderboardItor) { }

	// RVA: 0x4D91020 Offset: 0x4D91020 VA: 0x4D91020
	public uint RequestGetWorkshopDataStorageByKey(string workshopCode, string sheetName, string keyStr) { }

	// RVA: 0x4D9153C Offset: 0x4D9153C VA: 0x4D9153C
	public uint RequestGetDataStoragePlatformInfos(List<ulong> accountIds) { }

	// RVA: 0x4D8EF04 Offset: 0x4D8EF04 VA: 0x4D8EF04
	public DataStoragePlatformInfo ToPlatformInfo(BaseProfileInfo info) { }

	// RVA: 0x4D8F158 Offset: 0x4D8F158 VA: 0x4D8F158
	protected UIModelUGCDatabase.LeaderboardCache GetLeaderboardCache(string workshopCode, string leaderboardName) { }

	// RVA: 0x4D8F9F0 Offset: 0x4D8F9F0 VA: 0x4D8F9F0
	private string GetCacheKey(string workshopCode, string tableName) { }

	// RVA: 0x4D917B0 Offset: 0x4D917B0 VA: 0x4D917B0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4D91924 Offset: 0x4D91924 VA: 0x4D91924
	private void <RequestGetWorkshopLeaderboard>b__27_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4D91EF0 Offset: 0x4D91EF0 VA: 0x4D91EF0
	public void <>iFixBaseProxy_Init() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ETableType // TypeDefIndex: 27353
{

	// Fields
	public int value__; // 0x0
	public const UIModelUGCDatabase.ETableType Leaderboard = 0;
	public const UIModelUGCDatabase.ETableType DataStorage = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LeaderboardShowMetaData // TypeDefIndex: 27355
{

	// Fields
	public readonly string WorkshopCode; // 0x10
	public string LeaderboardName; // 0x18
	public string AssociationStorageName; // 0x20
	public bool ShowDataStorage; // 0x28
	public bool ShowPlatformProfile; // 0x29
	public bool ShowSelf; // 0x2A
	public List<UIModelUGCDatabase.LeaderboardShowHeader> Headers; // 0x30

	// Methods

	// RVA: 0x4D91EF8 Offset: 0x4D91EF8 VA: 0x4D91EF8
	public void .ctor(string workshopCode) { }

	// RVA: 0x4D91FA0 Offset: 0x4D91FA0 VA: 0x4D91FA0
	public void Init(WorkshopLeaderboard leaderboard) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27354
{

	// Fields
	public static readonly UIModelUGCDatabase.LeaderboardShowMetaData.<>c <>9; // 0x0
	public static Comparison<UIModelUGCDatabase.LeaderboardShowHeader> <>9__8_0; // 0x8

	// Methods

	// RVA: 0x4D927B8 Offset: 0x4D927B8 VA: 0x4D927B8
	private static void .cctor() { }

	// RVA: 0x4D9281C Offset: 0x4D9281C VA: 0x4D9281C
	public void .ctor() { }

	// RVA: 0x4D92824 Offset: 0x4D92824 VA: 0x4D92824
	internal int <Init>b__8_0(UIModelUGCDatabase.LeaderboardShowHeader x, UIModelUGCDatabase.LeaderboardShowHeader y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LeaderboardShowHeader // TypeDefIndex: 27356
{

	// Fields
	public int ShowIndex; // 0x10
	public UIModelUGCDatabase.ETableType TableType; // 0x14
	public uint DataIndex; // 0x18
	public string ShowName; // 0x20

	// Methods

	// RVA: 0x4D926FC Offset: 0x4D926FC VA: 0x4D926FC
	public void CopyFrom(JCOMBNEPICB headerInfo) { }

	// RVA: 0x4D926F4 Offset: 0x4D926F4 VA: 0x4D926F4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class LeaderboardCache // TypeDefIndex: 27357
{

	// Fields
	public WorkshopLeaderboard Leaderboard; // 0x10
	public WorkshopDataStorage DataStorage; // 0x18
	public double UpdateTimeMs; // 0x20
	public readonly string WorkshopCode; // 0x28

	// Methods

	// RVA: 0x4D91E7C Offset: 0x4D91E7C VA: 0x4D91E7C
	public void .ctor(string workshopCode) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27358
{

	// Fields
	public static readonly UIModelUGCDatabase.<>c <>9; // 0x0
	public static Comparison<WorkshopLeaderboardContent> <>9__27_1; // 0x8

	// Methods

	// RVA: 0x4D92850 Offset: 0x4D92850 VA: 0x4D92850
	private static void .cctor() { }

	// RVA: 0x4D928B4 Offset: 0x4D928B4 VA: 0x4D928B4
	public void .ctor() { }

	// RVA: 0x4D928BC Offset: 0x4D928BC VA: 0x4D928BC
	internal int <RequestGetWorkshopLeaderboard>b__27_1(WorkshopLeaderboardContent x, WorkshopLeaderboardContent y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 27359
{

	// Fields
	public UIModelUGCDatabase <>4__this; // 0x10
	public string workshopCode; // 0x18

	// Methods

	// RVA: 0x4D91018 Offset: 0x4D91018 VA: 0x4D91018
	public void .ctor() { }

	// RVA: 0x4D928E8 Offset: 0x4D928E8 VA: 0x4D928E8
	internal void <RequestGetAssociationDataStorage>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass29_0 // TypeDefIndex: 27360
{

	// Fields
	public UIModelUGCDatabase <>4__this; // 0x10
	public string workshopCode; // 0x18
	public uint requestID; // 0x20

	// Methods

	// RVA: 0x4D91534 Offset: 0x4D91534 VA: 0x4D91534
	public void .ctor() { }

	// RVA: 0x4D92D50 Offset: 0x4D92D50 VA: 0x4D92D50
	internal void <RequestGetWorkshopDataStorageByKey>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass30_0 // TypeDefIndex: 27361
{

	// Fields
	public UIModelUGCDatabase <>4__this; // 0x10
	public uint requestID; // 0x18

	// Methods

	// RVA: 0x4D917A8 Offset: 0x4D917A8 VA: 0x4D917A8
	public void .ctor() { }

	// RVA: 0x4D930B4 Offset: 0x4D930B4 VA: 0x4D930B4
	internal void <RequestGetDataStoragePlatformInfos>b__0(HttpErrorCode errorCode, object res) { }
}
