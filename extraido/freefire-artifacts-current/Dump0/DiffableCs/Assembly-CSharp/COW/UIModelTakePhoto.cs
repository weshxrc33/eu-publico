// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelTakePhoto : UIBaseModel // TypeDefIndex: 27315
{

	// Fields
	private static string AlbumDir; // 0x0
	private IEnumerator m_DeleteFilePathsFCoroutine; // 0x20
	private Queue<AlbumPhotoInfo> NeedDeleteFilePaths; // 0x28
	private Dictionary<string, Texture2D> ThumbnailBytesCache; // 0x30
	private AlbumPhotoInfos mAlbumPhotoInfos; // 0x38
	public int LobbyFilterIdCache; // 0x40
	public int ProfileFilterIdCache; // 0x44
	public int LobbyFxIdCache; // 0x48
	public int ProfileFxIdCache; // 0x4C
	private const string STICKER_PLAYERPREF_KEY = "Sticker_{0}";
	private const string PHOTO_FRAME_PLAYERPREF_KEY = "PhotoFrame_{0}";
	private const string BACKGROUND_TAB_CLICKED_KEY = "BackgroundTabClicked_{0}";
	public const uint PropID_AlbumPhotoInfos_Ready = 1;
	public const uint PropID_GotCurrentSelectBigEventPhotoFrame = 2;
	public bool IsTakePhotoUIExist; // 0x50
	private Dictionary<uint, PhotoFrameWithResConfig> PhotoFrameConfigDicHorizontal; // 0x58
	private Dictionary<uint, PhotoFrameWithResConfig> PhotoFrameConfigDicVertical; // 0x60
	private Dictionary<uint, GroupPhotoTemplateData> GroupPhotoTemplateDic; // 0x68
	private Dictionary<uint, StickerWithResConfig> StickerConfigDic; // 0x70
	private Dictionary<uint, PhotoEditBackgroundData> PhotoDecoretonsConfigDic; // 0x78
	private List<GroupPhotoModelSettingData> GroupPhotoModelSettingList; // 0x80
	private Dictionary<uint, bool> m_PhotoFrameNewStatusDic; // 0x88
	private bool m_IsNeedUpdatePhotoFramePlayerPref; // 0x90
	private Dictionary<uint, bool> m_StickerNewStatusDic; // 0x98
	private bool m_IsNeedUpdateStickerPlayerPref; // 0xA0
	private uint[] m_CurrentSelectBigEventPhotoFrameIDList; // 0xA8
	private bool m_IsGotCurrentSelectBigEventPhotoFrameID; // 0xB0
	private Dictionary<int, PhotoFilterSettingDesc> m_PhotoFilterSettingDataDic; // 0xB8
	private bool IsQueryingAlbumPhotoInfos; // 0xC0
	private HashSet<string> m_CheckFileExistSet; // 0xC8
	private MediaMgr.IAlbumImageTexture IAlbumImageTextureCache; // 0xD0
	public const uint PropID_GotBigEventBackGrounds = 4;
	protected PhotoBgDataContainer m_PhotoBgDataContainer; // 0xD8

	// Properties
	private AlbumPhotoInfos AlbumPhotoInfos { get; }
	public Dictionary<int, PhotoFilterSettingDesc> PhotoFilterSettingDataDic { get; }

	// Methods

	// RVA: 0x4D67AC4 Offset: 0x4D67AC4 VA: 0x4D67AC4
	public void ClearLobbyFilterIdCache() { }

	// RVA: 0x4D67B28 Offset: 0x4D67B28 VA: 0x4D67B28
	public void ClearProfileFilterIdCache() { }

	// RVA: 0x4D67B8C Offset: 0x4D67B8C VA: 0x4D67B8C
	public void ClearLobbyFxIdCache() { }

	// RVA: 0x4D67BF0 Offset: 0x4D67BF0 VA: 0x4D67BF0
	public void ClearProfileFxIdCache() { }

	// RVA: 0x4D67C54 Offset: 0x4D67C54 VA: 0x4D67C54
	private AlbumPhotoInfos get_AlbumPhotoInfos() { }

	// RVA: 0x4D6837C Offset: 0x4D6837C VA: 0x4D6837C Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4D683DC Offset: 0x4D683DC VA: 0x4D683DC Slot: 4
	public override void Init() { }

	// RVA: 0x4D68440 Offset: 0x4D68440 VA: 0x4D68440
	public Dictionary<int, PhotoFilterSettingDesc> get_PhotoFilterSettingDataDic() { }

	// RVA: 0x4D684A0 Offset: 0x4D684A0 VA: 0x4D684A0
	public List<GroupPhotoTemplateData> GetAllCanShowGroupPhotoTemplate(bool isVertical, uint minMemberCount = 1) { }

	// RVA: 0x4D689BC Offset: 0x4D689BC VA: 0x4D689BC
	public GroupPhotoTemplateData GetGroupPhotoTemplateById(uint template_id) { }

	// RVA: 0x4D68A78 Offset: 0x4D68A78 VA: 0x4D68A78 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4D6971C Offset: 0x4D6971C VA: 0x4D6971C
	public void RequestCurrentSelectBigEventPhotoFrameID() { }

	// RVA: 0x4D69954 Offset: 0x4D69954 VA: 0x4D69954
	public void ProcessLoginDesc(List<GroupPhotoTemplateDesc> groupPhotoTemplateDescs, List<PhotoFrameConfigDesc> photoFrameConfigDescs, List<StickerConfigDesc> stickerConfigDescs, List<PhotoDecoretonsConfigDesc> photoDecoretonsConfigDescs, List<GroupPhotoModelSettingDesc> groupPhotoModelSettingDescs, List<GroupPhotoTemplateConfigDesc> groupPhotoTemplateConfigs) { }

	// RVA: 0x4D6B620 Offset: 0x4D6B620 VA: 0x4D6B620
	private static Vector3 ParseRankPhotoVector(string value, Vector3 fallback) { }

	// RVA: 0x4D6BC88 Offset: 0x4D6BC88 VA: 0x4D6BC88
	public PhotoFrameWithResConfig GetPhotoFrameConfigById(uint id, bool isVertical = false) { }

	// RVA: 0x4D6BD60 Offset: 0x4D6BD60 VA: 0x4D6BD60
	public List<PhotoFrameWithResConfig> GetAllCanShowPhotoFrames(bool isVertical) { }

	// RVA: 0x4D6C468 Offset: 0x4D6C468 VA: 0x4D6C468
	public StickerWithResConfig GetStickerConfigById(uint stickerId) { }

	// RVA: 0x4D6C52C Offset: 0x4D6C52C VA: 0x4D6C52C
	public List<StickerWithResConfig> GetAllCanShowStickers(uint type) { }

	// RVA: 0x4D6CBF4 Offset: 0x4D6CBF4 VA: 0x4D6CBF4
	public List<StickerWithResConfig> GetNeedDefaultShowStickerConfigs(uint type) { }

	// RVA: 0x4D6C234 Offset: 0x4D6C234 VA: 0x4D6C234
	public bool IsPhotoFrameGot(PhotoFrameConfigDesc desc) { }

	// RVA: 0x4D6CF68 Offset: 0x4D6CF68 VA: 0x4D6CF68
	private bool IsBigEventPhotoFrameGot(uint itemID) { }

	// RVA: 0x4D6D020 Offset: 0x4D6D020 VA: 0x4D6D020
	public void UpdatePhotoFrameBtnRedTip(bool isVertical) { }

	// RVA: 0x4D6D26C Offset: 0x4D6D26C VA: 0x4D6D26C
	public bool IsPhotoFrameNew(PhotoFrameConfigDesc frameConfig) { }

	// RVA: 0x4D6D3F4 Offset: 0x4D6D3F4 VA: 0x4D6D3F4
	public void MarkPhotoFrameAsNotNew(PhotoFrameConfigDesc frameConfig) { }

	// RVA: 0x4D6CA30 Offset: 0x4D6CA30 VA: 0x4D6CA30
	public bool IsStickerGot(StickerConfigDesc desc) { }

	// RVA: 0x4D6D518 Offset: 0x4D6D518 VA: 0x4D6D518
	private bool IsActivityStickerGot(uint activityID) { }

	// RVA: 0x4D6D5F4 Offset: 0x4D6D5F4 VA: 0x4D6D5F4
	public void UpdateStickerBtnRedTip(uint type) { }

	// RVA: 0x4D6D8BC Offset: 0x4D6D8BC VA: 0x4D6D8BC
	public bool IsStickerNew(StickerConfigDesc stickerConfig) { }

	// RVA: 0x4D6DA40 Offset: 0x4D6DA40 VA: 0x4D6DA40
	public void MarkStickerAsNotNew(StickerConfigDesc stickerConfig) { }

	// RVA: 0x4D6B8D0 Offset: 0x4D6B8D0 VA: 0x4D6B8D0
	private void GetPhotoFrameAndStickerNewStatusFromPlayerPref() { }

	// RVA: 0x4D68D60 Offset: 0x4D68D60 VA: 0x4D68D60
	public void UpdatePhotoFrameNewStatusPlayerPref() { }

	// RVA: 0x4D690A8 Offset: 0x4D690A8 VA: 0x4D690A8
	public void UpdateStickerNewStatusPlayerPref() { }

	// RVA: 0x4D6DB68 Offset: 0x4D6DB68 VA: 0x4D6DB68
	public bool IsGroupPhotoTemplateNew(GroupPhotoTemplateData templateData) { }

	// RVA: 0x4D6DC58 Offset: 0x4D6DC58 VA: 0x4D6DC58
	public void MarkGroupPhotoTemplateAsNotNew(GroupPhotoTemplateData templateData) { }

	// RVA: 0x4D6DD80 Offset: 0x4D6DD80 VA: 0x4D6DD80
	public bool ShouldShowBackgroundTabRedDot() { }

	// RVA: 0x4D6E224 Offset: 0x4D6E224 VA: 0x4D6E224
	public void MarkBackgroundTabAsClicked() { }

	// RVA: 0x4D6DEF4 Offset: 0x4D6DEF4 VA: 0x4D6DEF4
	public List<PhotoEditBackgroundData> GetAllCanShowPhotoEditBackgrounds() { }

	// RVA: 0x4D663AC Offset: 0x4D663AC VA: 0x4D663AC
	public List<GroupPhotoModelSettingData> GetGroupPhotoModelSettingDataByTemplateId(uint templateId) { }

	// RVA: 0x4D6E3DC Offset: 0x4D6E3DC VA: 0x4D6E3DC
	public List<GroupPhotoModelSettingData> GetGroupPhotoModelSettingDataByTemplateIdAndPosId(uint templateId, uint posId) { }

	// RVA: 0x4D67CC8 Offset: 0x4D67CC8 VA: 0x4D67CC8
	private void ReadAlbumInfo() { }

	// RVA: 0x4D6E6A8 Offset: 0x4D6E6A8 VA: 0x4D6E6A8
	private string GetAlbumJsonPath() { }

	// RVA: 0x4D653E0 Offset: 0x4D653E0 VA: 0x4D653E0
	public static string GetAlbumDir() { }

	// RVA: 0x4D6E9FC Offset: 0x4D6E9FC VA: 0x4D6E9FC
	public void AddAlbumPhotoInfo(AlbumPhotoInfo info) { }

	// RVA: 0x4D6EE14 Offset: 0x4D6EE14 VA: 0x4D6EE14
	private void RemoveAlbumPhotoInfoForSystem(List<AlbumPhotoInfo> deleteInfos) { }

	// RVA: 0x4D6F808 Offset: 0x4D6F808 VA: 0x4D6F808
	public void CheckAndDeleteExtraHighlightPhoto() { }

	// RVA: 0x4D6FF88 Offset: 0x4D6FF88 VA: 0x4D6FF88
	public void CheckScreenShotFileIsExpired() { }

	// RVA: 0x4D70508 Offset: 0x4D70508 VA: 0x4D70508
	public void RemoveAlbumPhotoInfo(List<AlbumPhotoInfo> deleteInfos, bool showtips = true) { }

	// RVA: 0x4D70D04 Offset: 0x4D70D04 VA: 0x4D70D04
	public void OnlyRemoveAlbumPhotoInfoFromJson(AlbumPhotoInfo info, bool isDeleteThumbnail = true) { }

	// RVA: 0x4D6E7B0 Offset: 0x4D6E7B0 VA: 0x4D6E7B0
	private void UpdateLocalJson() { }

	// RVA: 0x4D711BC Offset: 0x4D711BC VA: 0x4D711BC
	private void TryGetAlbumPhotoInfosInternal() { }

	// RVA: 0x4D72440 Offset: 0x4D72440 VA: 0x4D72440
	private bool CheckSystemPhotoFileIsModed(string native_identifier, MediaMgr.MediaMetaData metaData) { }

	// RVA: 0x4D71F08 Offset: 0x4D71F08 VA: 0x4D71F08
	private bool CheckScreenShotFileIsModed(AlbumPhotoInfo info) { }

	// RVA: 0x4D6F4E8 Offset: 0x4D6F4E8 VA: 0x4D6F4E8
	public void TryDeleteFileAndThumbnail(string file, string thumbnail) { }

	// RVA: 0x4D72A4C Offset: 0x4D72A4C VA: 0x4D72A4C
	public void TryGetAlbumPhotoInfos() { }

	// RVA: 0x4D72B40 Offset: 0x4D72B40 VA: 0x4D72B40
	public void DestoryThumbnailTextureCache(string path) { }

	// RVA: 0x4D72C88 Offset: 0x4D72C88 VA: 0x4D72C88
	public Texture2D GetThumbnailTexture(string path) { }

	// RVA: 0x4D72FD4 Offset: 0x4D72FD4 VA: 0x4D72FD4
	public bool OnSavePhotoAlbum(string native_identifier, string originalFilePath, Texture2D screenshotTex, out AlbumPhotoInfo info, bool isThumbnailNeedUseBytes = false, bool isScreenshot = false, bool isVertical = false, uint matchEventID = 0, uint curRound = 0, bool isUGCSave = false, bool isCutiingResult = false) { }

	// RVA: 0x4D73CE0 Offset: 0x4D73CE0 VA: 0x4D73CE0
	public bool OnSaveHighlightPhotoAlbum(string native_identifier, string originalFilePath, Texture2D screenshotTex, bool isThumbnailNeedUseBytes = false, bool isScreenshot = false, bool isVertical = false, AlbumPhotoInfo highlightAlbumPhotoInfo) { }

	// RVA: 0x4D747C8 Offset: 0x4D747C8 VA: 0x4D747C8
	public void GetAlbumPhotoTexByAlbumPhotoInfo(AlbumPhotoInfo info, Action<bool, MediaMgr.IAlbumImageTexture, string> callback) { }

	// RVA: 0x4D74DAC Offset: 0x4D74DAC VA: 0x4D74DAC
	private void TryCreateAlbumImageTexturePool() { }

	// RVA: 0x4D74E94 Offset: 0x4D74E94 VA: 0x4D74E94
	public void RequestUploadPhotoWall(byte[] photoBytes, string fileName, Action<bool, string> callback) { }

	// RVA: 0x4D75464 Offset: 0x4D75464 VA: 0x4D75464
	private void RequestReportPhotoWallUploadSuss(long uploadTime, Action<bool, string> callback) { }

	// RVA: 0x4D75258 Offset: 0x4D75258 VA: 0x4D75258
	private void FinishPhotoWallUpload(Action<bool, string> callback, bool success, string error) { }

	// RVA: 0x4D693E8 Offset: 0x4D693E8 VA: 0x4D693E8
	public void ClearAllPhotoCache() { }

	// RVA: 0x4D7576C Offset: 0x4D7576C VA: 0x4D7576C
	public void UpdateVideoMemory(UILabel lblMemory, UISprite iconCurMemory, UISprite iconTotalMemory, bool isAlbum = false) { }

	// RVA: 0x4D75BEC Offset: 0x4D75BEC VA: 0x4D75BEC
	private float FormatPlatformMemory(long value) { }

	// RVA: 0x4D75C68 Offset: 0x4D75C68 VA: 0x4D75C68
	public List<AlbumPhotoInfo> GetVaildAlbumPhotoInfos() { }

	// RVA: 0x4D75FFC Offset: 0x4D75FFC VA: 0x4D75FFC
	public List<AlbumPhotoInfo> GetHighlightPhotosByMatchId(ulong matchId) { }

	// RVA: 0x4D763B8 Offset: 0x4D763B8 VA: 0x4D763B8
	public void RefreshSelfBackpak(bool show, UIMaleAvatar avatar, bool isTryStopAnim = true) { }

	// RVA: 0x4D76578 Offset: 0x4D76578 VA: 0x4D76578
	public void RefreshSelfWeapon(bool show, UIMaleAvatar avatar, bool isTryStopAnim = true) { }

	// RVA: 0x4D76738 Offset: 0x4D76738 VA: 0x4D76738
	protected void InitPhotoBgDataContainer() { }

	// RVA: 0x4D76794 Offset: 0x4D76794 VA: 0x4D76794
	public PhotoBgDataContainer GetPhotoBgDataContainer() { }

	// RVA: 0x4D76840 Offset: 0x4D76840 VA: 0x4D76840
	public Type GetBigEventBgItemController() { }

	// RVA: 0x4D768B8 Offset: 0x4D768B8 VA: 0x4D768B8
	public void OnSelectBackground(PhotoBackGroundData bgData) { }

	// RVA: 0x4D76954 Offset: 0x4D76954 VA: 0x4D76954
	public bool IsPhotoBgTabFirstClicked() { }

	// RVA: 0x4D769E4 Offset: 0x4D769E4 VA: 0x4D769E4
	public void MarkPhotoBgTabAsFirstClicked() { }

	// RVA: 0x4D76A74 Offset: 0x4D76A74 VA: 0x4D76A74
	public bool IsUnlockPhotoBgTab() { }

	// RVA: 0x4D76B04 Offset: 0x4D76B04 VA: 0x4D76B04
	public bool ShouldShowPhotoBgTabRedDot() { }

	// RVA: 0x4D76B94 Offset: 0x4D76B94 VA: 0x4D76B94
	public void MarkPhotoBgTabAsClicked() { }

	// RVA: 0x4D76C28 Offset: 0x4D76C28 VA: 0x4D76C28
	public void RequestEquipBackgroundInfo() { }

	// RVA: 0x4D76D20 Offset: 0x4D76D20 VA: 0x4D76D20
	public List<PhotoBackGroundData> GetBigEventGroupPhotoBackGrounds() { }

	// RVA: 0x4D76E1C Offset: 0x4D76E1C VA: 0x4D76E1C
	public string GetFormatPhotoBgTimeStamp() { }

	// RVA: 0x4D69698 Offset: 0x4D69698 VA: 0x4D69698
	public void ClearBigEventGroupPhotoBackGrounds() { }

	// RVA: 0x4D76EE0 Offset: 0x4D76EE0 VA: 0x4D76EE0
	public void ProcessPhotoFilterDesc(List<PhotoFilterSettingDesc> photo_filter_setting_desc) { }

	// RVA: 0x4D770D8 Offset: 0x4D770D8 VA: 0x4D770D8
	public void .ctor() { }

	// RVA: 0x4D7742C Offset: 0x4D7742C VA: 0x4D7742C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x4D77498 Offset: 0x4D77498 VA: 0x4D77498
	private void <RequestCurrentSelectBigEventPhotoFrameID>b__41_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4D77590 Offset: 0x4D77590 VA: 0x4D77590
	private void <TryGetAlbumPhotoInfosInternal>b__81_0(Dictionary<string, MediaMgr.MediaMetaData> mediaExistence, string error) { }

	[CompilerGenerated]
	// RVA: 0x4D77BE8 Offset: 0x4D77BE8 VA: 0x4D77BE8
	private void <TryGetAlbumPhotoInfos>b__85_0(MediaMgr.MediaType mediaType, MediaMgr.MediaAccessType accessType, MediaMgr.MediaAuthStatus authStatus, string error) { }

	[CompilerGenerated]
	// RVA: 0x4D77EC4 Offset: 0x4D77EC4 VA: 0x4D77EC4
	private void <RequestEquipBackgroundInfo>b__114_0(bool success) { }

	// RVA: 0x4D77F50 Offset: 0x4D77F50 VA: 0x4D77F50
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4D77F58 Offset: 0x4D77F58 VA: 0x4D77F58
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27303
{

	// Fields
	public static readonly UIModelTakePhoto.<>c <>9; // 0x0
	public static Comparison<GroupPhotoTemplateData> <>9__38_0; // 0x8
	public static Comparison<PhotoFrameWithResConfig> <>9__45_0; // 0x10
	public static Comparison<StickerWithResConfig> <>9__47_0; // 0x18
	public static Comparison<AlbumPhotoInfo> <>9__69_0; // 0x20
	public static Comparison<AlbumPhotoInfo> <>9__72_0; // 0x28
	public static Func<AlbumPhotoInfo, string> <>9__73_0; // 0x30
	public static Action<Dictionary<string, bool>, string> <>9__73_1; // 0x38
	public static Func<AlbumPhotoInfo, long> <>9__97_0; // 0x40

	// Methods

	// RVA: 0x4D77F60 Offset: 0x4D77F60 VA: 0x4D77F60
	private static void .cctor() { }

	// RVA: 0x4D77FC4 Offset: 0x4D77FC4 VA: 0x4D77FC4
	public void .ctor() { }

	// RVA: 0x4D77FCC Offset: 0x4D77FCC VA: 0x4D77FCC
	internal int <GetAllCanShowGroupPhotoTemplate>b__38_0(GroupPhotoTemplateData a, GroupPhotoTemplateData b) { }

	// RVA: 0x4D7805C Offset: 0x4D7805C VA: 0x4D7805C
	internal int <GetAllCanShowPhotoFrames>b__45_0(PhotoFrameWithResConfig a, PhotoFrameWithResConfig b) { }

	// RVA: 0x4D780F4 Offset: 0x4D780F4 VA: 0x4D780F4
	internal int <GetAllCanShowStickers>b__47_0(StickerWithResConfig a, StickerWithResConfig b) { }

	// RVA: 0x4D7818C Offset: 0x4D7818C VA: 0x4D7818C
	internal int <ReadAlbumInfo>b__69_0(AlbumPhotoInfo a, AlbumPhotoInfo b) { }

	// RVA: 0x4D781B4 Offset: 0x4D781B4 VA: 0x4D781B4
	internal int <AddAlbumPhotoInfo>b__72_0(AlbumPhotoInfo a, AlbumPhotoInfo b) { }

	// RVA: 0x4D781DC Offset: 0x4D781DC VA: 0x4D781DC
	internal string <RemoveAlbumPhotoInfoForSystem>b__73_0(AlbumPhotoInfo info) { }

	// RVA: 0x4D781F4 Offset: 0x4D781F4 VA: 0x4D781F4
	internal void <RemoveAlbumPhotoInfoForSystem>b__73_1(Dictionary<string, bool> results, string _error) { }

	// RVA: 0x4D78330 Offset: 0x4D78330 VA: 0x4D78330
	internal long <UpdateVideoMemory>b__97_0(AlbumPhotoInfo p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass42_0 // TypeDefIndex: 27304
{

	// Fields
	public GroupPhotoTemplateDesc desc; // 0x10

	// Methods

	// RVA: 0x4D6B618 Offset: 0x4D6B618 VA: 0x4D6B618
	public void .ctor() { }

	// RVA: 0x4D78348 Offset: 0x4D78348 VA: 0x4D78348
	internal bool <ProcessLoginDesc>b__0(GroupPhotoTemplateConfigDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass73_0 // TypeDefIndex: 27305
{

	// Fields
	public AlbumPhotoInfo info; // 0x10

	// Methods

	// RVA: 0x4D6F4E0 Offset: 0x4D6F4E0 VA: 0x4D6F4E0
	public void .ctor() { }

	// RVA: 0x4D7837C Offset: 0x4D7837C VA: 0x4D7837C
	internal bool <RemoveAlbumPhotoInfoForSystem>b__2(AlbumPhotoInfo p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass76_0 // TypeDefIndex: 27306
{

	// Fields
	public UIModelTakePhoto <>4__this; // 0x10
	public List<AlbumPhotoInfo> needDeleteSystemPhoto; // 0x18
	public bool showtips; // 0x20

	// Methods

	// RVA: 0x4D70CF4 Offset: 0x4D70CF4 VA: 0x4D70CF4
	public void .ctor() { }

	// RVA: 0x4D783B0 Offset: 0x4D783B0 VA: 0x4D783B0
	internal void <RemoveAlbumPhotoInfo>b__0(MediaMgr.MediaType mediaType, MediaMgr.MediaAccessType accessType, MediaMgr.MediaAuthStatus authStatus, string error) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass76_1 // TypeDefIndex: 27307
{

	// Fields
	public AlbumPhotoInfo info; // 0x10

	// Methods

	// RVA: 0x4D70CFC Offset: 0x4D70CFC VA: 0x4D70CFC
	public void .ctor() { }

	// RVA: 0x4D78644 Offset: 0x4D78644 VA: 0x4D78644
	internal bool <RemoveAlbumPhotoInfo>b__1(AlbumPhotoInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass77_0 // TypeDefIndex: 27308
{

	// Fields
	public AlbumPhotoInfo info; // 0x10

	// Methods

	// RVA: 0x4D711B4 Offset: 0x4D711B4 VA: 0x4D711B4
	public void .ctor() { }

	// RVA: 0x4D78678 Offset: 0x4D78678 VA: 0x4D78678
	internal bool <OnlyRemoveAlbumPhotoInfoFromJson>b__0(AlbumPhotoInfo p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass81_0 // TypeDefIndex: 27309
{

	// Fields
	public KeyValuePair<string, MediaMgr.MediaMetaData> kv; // 0x10

	// Methods

	// RVA: 0x4D77BA0 Offset: 0x4D77BA0 VA: 0x4D77BA0
	public void .ctor() { }

	// RVA: 0x4D786AC Offset: 0x4D786AC VA: 0x4D786AC
	internal bool <TryGetAlbumPhotoInfosInternal>b__1(AlbumPhotoInfo p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass82_0 // TypeDefIndex: 27310
{

	// Fields
	public string native_identifier; // 0x10

	// Methods

	// RVA: 0x4D72A44 Offset: 0x4D72A44 VA: 0x4D72A44
	public void .ctor() { }

	// RVA: 0x4D78708 Offset: 0x4D78708 VA: 0x4D78708
	internal bool <CheckSystemPhotoFileIsModed>b__0(AlbumPhotoInfo p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass91_0 // TypeDefIndex: 27311
{

	// Fields
	public UIModelTakePhoto <>4__this; // 0x10
	public Action<bool, MediaMgr.IAlbumImageTexture, string> callback; // 0x18
	public AlbumPhotoInfo info; // 0x20
	public Action<string, MediaMgr.IAlbumImageTexture, string> <>9__1; // 0x28

	// Methods

	// RVA: 0x4D74DA4 Offset: 0x4D74DA4 VA: 0x4D74DA4
	public void .ctor() { }

	// RVA: 0x4D7872C Offset: 0x4D7872C VA: 0x4D7872C
	internal void <GetAlbumPhotoTexByAlbumPhotoInfo>b__0(Dictionary<string, MediaMgr.MediaMetaData> mediaExistence, string error) { }

	// RVA: 0x4D78A7C Offset: 0x4D78A7C VA: 0x4D78A7C
	internal void <GetAlbumPhotoTexByAlbumPhotoInfo>b__1(string nativeIdentifier, MediaMgr.IAlbumImageTexture albumImageTexture, string _error) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass93_0 // TypeDefIndex: 27312
{

	// Fields
	public UIModelTakePhoto <>4__this; // 0x10
	public Action<bool, string> callback; // 0x18
	public byte[] photoBytes; // 0x20

	// Methods

	// RVA: 0x4D75250 Offset: 0x4D75250 VA: 0x4D75250
	public void .ctor() { }

	// RVA: 0x4D78CE4 Offset: 0x4D78CE4 VA: 0x4D78CE4
	internal void <RequestUploadPhotoWall>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass93_1 // TypeDefIndex: 27313
{

	// Fields
	public CSGetPhotoWallUploadURLRes urlRes; // 0x10
	public UIModelTakePhoto.<>c__DisplayClass93_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x4D79054 Offset: 0x4D79054 VA: 0x4D79054
	public void .ctor() { }

	// RVA: 0x4D7905C Offset: 0x4D7905C VA: 0x4D7905C
	internal void <RequestUploadPhotoWall>b__1(bool success, string error) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass94_0 // TypeDefIndex: 27314
{

	// Fields
	public UIModelTakePhoto <>4__this; // 0x10
	public Action<bool, string> callback; // 0x18

	// Methods

	// RVA: 0x4D75724 Offset: 0x4D75724 VA: 0x4D75724
	public void .ctor() { }

	// RVA: 0x4D790B4 Offset: 0x4D790B4 VA: 0x4D790B4
	internal void <RequestReportPhotoWallUploadSuss>b__0(HttpErrorCode errorCode, object res) { }
}
