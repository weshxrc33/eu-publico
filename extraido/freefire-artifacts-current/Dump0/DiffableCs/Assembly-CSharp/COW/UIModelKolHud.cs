// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelKolHud : UIBaseModel // TypeDefIndex: 26284
{

	// Fields
	public uint SlcKolHudIndex; // 0x1C
	public ulong SlcKolHudAcoountId; // 0x20
	public List<HudLikedInfo> HudLikedInfoList; // 0x28
	private List<KolHudItemData> m_KolHudItemDataList; // 0x30
	private KolHudItemData m_OfficialKolHudItemData; // 0x38
	private KolHudDetail m_OfficialKolHudDetail; // 0x40
	private List<KolHudDetail> m_KolHudDetailList; // 0x48
	private List<KolHudRecommendDesc> m_KolConfigList; // 0x50
	private KolHudRecommendLimitDesc m_KolConfigLimitDesc; // 0x58
	public const uint PropID_KolHudItemDataListUpdate = 2;
	public const uint PropID_KolHudDetailUpdate = 4;
	public const uint PropID_KolConfigListUpdate = 8;
	public const uint PropID_KolHudLikedUpdate = 16;
	public const int PropID_PublishHudUploadOK = 32;
	public const int PropID_PublishHudUploadFail = 64;
	public const int PropID_KolSelfHudDetailUpdate = 128;
	public int HudUseSelectionIndex; // 0x60
	public const string ShareCodeGuideKey = "KolHud_ShareCode_Guide";
	private List<HudTag> m_HudTagList; // 0x68
	public Dictionary<int, string> HudTagDict; // 0x70
	private List<HudUploadItem> m_HudUploadItems; // 0x78
	private List<HudUploadItem> m_HudUploadItemsCache; // 0x80
	private int m_HudUploadSelection; // 0x88
	private bool m_HudTagDataLoaded; // 0x8C
	public const int GUIDE_CTRL_PANEL_DEPTH = 100;
	private WaitingResponseHandler m_WaitingHandlerResponse; // 0x90
	private bool m_RequestedKolHudList; // 0x98
	private bool m_HasLoadKolHudDetail; // 0x99
	private List<HudLikedInfo> m_RequestingHudLikedInfoList; // 0xA0
	private List<HudLikedInfo> m_RunningHudDetailRequestList; // 0xA8

	// Properties
	public List<KolHudItemData> KolHudItemDataList { get; }
	public List<KolHudRecommendDesc> KolConfigList { get; }
	public KolHudRecommendLimitDesc KolConfigLimitDesc { get; }
	public List<HudTag> HudTagList { get; }
	public List<HudUploadItem> HudUploadItems { get; }
	public List<HudUploadItem> HudUploadItemsCache { get; }
	public int HudUploadSelection { get; set; }
	public bool HasLoadKolHudDetail { get; }
	public bool RequestedKolHudList { get; }

	// Methods

	// RVA: 0x4970F28 Offset: 0x4970F28 VA: 0x4970F28
	public List<KolHudItemData> get_KolHudItemDataList() { }

	// RVA: 0x4970F88 Offset: 0x4970F88 VA: 0x4970F88
	public List<KolHudRecommendDesc> get_KolConfigList() { }

	// RVA: 0x4970FE8 Offset: 0x4970FE8 VA: 0x4970FE8
	public KolHudRecommendLimitDesc get_KolConfigLimitDesc() { }

	// RVA: 0x4971048 Offset: 0x4971048 VA: 0x4971048
	public List<HudTag> get_HudTagList() { }

	// RVA: 0x49710A8 Offset: 0x49710A8 VA: 0x49710A8
	public List<HudUploadItem> get_HudUploadItems() { }

	// RVA: 0x4971108 Offset: 0x4971108 VA: 0x4971108
	public List<HudUploadItem> get_HudUploadItemsCache() { }

	// RVA: 0x4971168 Offset: 0x4971168 VA: 0x4971168
	public int get_HudUploadSelection() { }

	// RVA: 0x49711C0 Offset: 0x49711C0 VA: 0x49711C0
	public void set_HudUploadSelection(int value) { }

	// RVA: 0x4971228 Offset: 0x4971228 VA: 0x4971228
	public bool get_HasLoadKolHudDetail() { }

	// RVA: 0x4971288 Offset: 0x4971288 VA: 0x4971288
	public bool get_RequestedKolHudList() { }

	// RVA: 0x49712E8 Offset: 0x49712E8 VA: 0x49712E8 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4971348 Offset: 0x4971348 VA: 0x4971348 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x49716D8 Offset: 0x49716D8 VA: 0x49716D8
	public void LoadHudTagData() { }

	// RVA: 0x49719D8 Offset: 0x49719D8 VA: 0x49719D8
	public bool HasHudLiked(uint hud_index, ulong account_id) { }

	// RVA: 0x4971B04 Offset: 0x4971B04 VA: 0x4971B04
	public void RequestLikeHud(uint hud_index, ulong account_id) { }

	// RVA: 0x4971E60 Offset: 0x4971E60 VA: 0x4971E60
	public void RequestKolHudList() { }

	// RVA: 0x4972184 Offset: 0x4972184 VA: 0x4972184
	private void SortKolHudItemDataList() { }

	// RVA: 0x4972408 Offset: 0x4972408 VA: 0x4972408
	private void BatchRequestKolHudDetailInCache() { }

	// RVA: 0x4972828 Offset: 0x4972828 VA: 0x4972828
	public void TryRequestKolHudDetail(ulong account_id, uint hud_index) { }

	// RVA: 0x49724A4 Offset: 0x49724A4 VA: 0x49724A4
	private void BatchRequestKolHudDetail() { }

	// RVA: 0x49729E4 Offset: 0x49729E4 VA: 0x49729E4
	public void RequestKolConfig() { }

	// RVA: 0x4972CC4 Offset: 0x4972CC4 VA: 0x4972CC4
	public KolHudDetail GetKolHudDetail(ulong account_id, uint hud_index) { }

	// RVA: 0x4972E0C Offset: 0x4972E0C VA: 0x4972E0C
	public KolHudItemData GetKolHudItemData(ulong account_id, uint hud_index) { }

	// RVA: 0x4972F54 Offset: 0x4972F54 VA: 0x4972F54
	public List<KolHudItemData> GetTagKolHudItemDataList(uint tag_id) { }

	// RVA: 0x4973278 Offset: 0x4973278 VA: 0x4973278
	public List<KolHudItemData> GetRandomKolHudItemDataList(int count = 3) { }

	// RVA: 0x4973554 Offset: 0x4973554 VA: 0x4973554
	public List<KolHudItemData> GetSearchKolHudItemDataList(string searchText) { }

	// RVA: 0x4973A08 Offset: 0x4973A08 VA: 0x4973A08
	public void UseShareHudConfig(byte[] hud_settings, int presetIndex) { }

	// RVA: 0x4973F1C Offset: 0x4973F1C VA: 0x4973F1C
	public void UseShareHudSensitivity(float[] sensitivitySettings, bool isUseSensitivity) { }

	[IDTag(1)]
	// RVA: 0x4974088 Offset: 0x4974088 VA: 0x4974088
	private void CreateHudUploadItemsSnapshot() { }

	// RVA: 0x497462C Offset: 0x497462C VA: 0x497462C
	public void RequestKolUploadHudInfo() { }

	// RVA: 0x4974A0C Offset: 0x4974A0C VA: 0x4974A0C
	public void RequestKolSelfHudDetail(List<ulong> account_ids, List<uint> hud_indexes) { }

	[IDTag(0)]
	// RVA: 0x49742F0 Offset: 0x49742F0 VA: 0x49742F0
	private HudUploadItem CreateHudUploadItemsSnapshot(HudUploadItem source) { }

	// RVA: 0x4974D0C Offset: 0x4974D0C VA: 0x4974D0C
	public bool IsHudConfigsChanged(HudConfigs hudConfigs1, HudConfigs hudConfigs2) { }

	// RVA: 0x4974ED4 Offset: 0x4974ED4 VA: 0x4974ED4
	private bool IsByteArrayEqual(byte[] left, byte[] right) { }

	// RVA: 0x4974FA0 Offset: 0x4974FA0 VA: 0x4974FA0
	public bool IsHudUploadItemsChanged(int toggleIdx, List<int> publishDisableReasonList) { }

	// RVA: 0x49752F0 Offset: 0x49752F0 VA: 0x49752F0
	public bool IsHudUploadItemsFull(int toggleIdx, List<int> publishDisableReasonList) { }

	// RVA: 0x4975638 Offset: 0x4975638 VA: 0x4975638
	public void RequestPublishHudUpload(int toggleIdx) { }

	// RVA: 0x4975B2C Offset: 0x4975B2C VA: 0x4975B2C
	public void RequestDeleteHudUpload(int toggleIdx) { }

	// RVA: 0x4975DC8 Offset: 0x4975DC8 VA: 0x4975DC8
	public string GetHudUploadTagsDataByID(uint tagId) { }

	// RVA: 0x4975E8C Offset: 0x4975E8C VA: 0x4975E8C
	public void RollBackHudUploadItems() { }

	// RVA: 0x49760E8 Offset: 0x49760E8 VA: 0x49760E8
	public bool IsHudUploadSeletionDefault() { }

	// RVA: 0x49761DC Offset: 0x49761DC VA: 0x49761DC
	public HudConfigs GetHudConfigsByHudIdx(int hudIdx) { }

	// RVA: 0x49765A0 Offset: 0x49765A0 VA: 0x49765A0
	public HudConfigItem GetHudUploadConfigByNameAndIndex(string hudName, int index) { }

	// RVA: 0x4976760 Offset: 0x4976760 VA: 0x4976760
	public bool IsUserKol() { }

	// RVA: 0x49769F0 Offset: 0x49769F0 VA: 0x49769F0
	public int GetHudUploadGrenadeDir(int toggleIdx) { }

	// RVA: 0x4976B30 Offset: 0x4976B30 VA: 0x4976B30
	public string GetHudLikeNumTxt(long likeNum) { }

	// RVA: 0x4976CF0 Offset: 0x4976CF0 VA: 0x4976CF0
	public void .ctor() { }

	// RVA: 0x4977000 Offset: 0x4977000 VA: 0x4977000
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_0 // TypeDefIndex: 26275
{

	// Fields
	public UIModelKolHud <>4__this; // 0x10
	public HudLikedInfo hudLikedInfo; // 0x18
	public uint hud_index; // 0x20
	public ulong account_id; // 0x28

	// Methods

	// RVA: 0x4971E58 Offset: 0x4971E58 VA: 0x4971E58
	public void .ctor() { }

	// RVA: 0x4977008 Offset: 0x4977008 VA: 0x4977008
	internal void <RequestLikeHud>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass54_0 // TypeDefIndex: 26276
{

	// Fields
	public UIModelKolHud <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x497217C Offset: 0x497217C VA: 0x497217C
	public void .ctor() { }

	// RVA: 0x49773F8 Offset: 0x49773F8 VA: 0x49773F8
	internal void <RequestKolHudList>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass55_0 // TypeDefIndex: 26277
{

	// Fields
	public uint hotStd; // 0x10
	public Dictionary<ulong, uint> sortIdMap; // 0x18

	// Methods

	// RVA: 0x4972400 Offset: 0x4972400 VA: 0x4972400
	public void .ctor() { }

	// RVA: 0x4977EFC Offset: 0x4977EFC VA: 0x4977EFC
	internal int <SortKolHudItemDataList>b__0(KolHudItemData a, KolHudItemData b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass58_0 // TypeDefIndex: 26278
{

	// Fields
	public UIModelKolHud <>4__this; // 0x10
	public ulong[] kolIds; // 0x18
	public uint[] kolHudIndexes; // 0x20

	// Methods

	// RVA: 0x49729DC Offset: 0x49729DC VA: 0x49729DC
	public void .ctor() { }

	// RVA: 0x49780CC Offset: 0x49780CC VA: 0x49780CC
	internal void <BatchRequestKolHudDetail>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass59_0 // TypeDefIndex: 26279
{

	// Fields
	public UIModelKolHud <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4972CBC Offset: 0x4972CBC VA: 0x4972CBC
	public void .ctor() { }

	// RVA: 0x4978490 Offset: 0x4978490 VA: 0x4978490
	internal void <RequestKolConfig>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass68_0 // TypeDefIndex: 26280
{

	// Fields
	public UIModelKolHud <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4974A04 Offset: 0x4974A04 VA: 0x4974A04
	public void .ctor() { }

	// RVA: 0x4978614 Offset: 0x4978614 VA: 0x4978614
	internal void <RequestKolUploadHudInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass69_0 // TypeDefIndex: 26281
{

	// Fields
	public UIModelKolHud <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4974D04 Offset: 0x4974D04 VA: 0x4974D04
	public void .ctor() { }

	// RVA: 0x4978C60 Offset: 0x4978C60 VA: 0x4978C60
	internal void <RequestKolSelfHudDetail>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass75_0 // TypeDefIndex: 26282
{

	// Fields
	public UIModelKolHud <>4__this; // 0x10
	public string cmd; // 0x18
	public int toggleIdx; // 0x20

	// Methods

	// RVA: 0x4975B24 Offset: 0x4975B24 VA: 0x4975B24
	public void .ctor() { }

	// RVA: 0x4979198 Offset: 0x4979198 VA: 0x4979198
	internal void <RequestPublishHudUpload>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass76_0 // TypeDefIndex: 26283
{

	// Fields
	public UIModelKolHud <>4__this; // 0x10
	public string cmd; // 0x18
	public int toggleIdx; // 0x20

	// Methods

	// RVA: 0x4975DC0 Offset: 0x4975DC0 VA: 0x4975DC0
	public void .ctor() { }

	// RVA: 0x4979664 Offset: 0x4979664 VA: 0x4979664
	internal void <RequestDeleteHudUpload>b__0(HttpErrorCode errorCode, object res) { }
}
