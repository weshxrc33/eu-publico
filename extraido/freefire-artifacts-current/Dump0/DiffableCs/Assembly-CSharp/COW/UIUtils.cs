// Dll : Assembly-CSharp.dll
// Namespace: COW
[Extension]
internal static class UIUtils // TypeDefIndex: 24641
{

	// Fields
	public static string MicPressedIcon; // 0x0
	public static string MicPressedTeamIcon; // 0x8
	public static string MicTeamIcon; // 0x10
	public static string MicOpenIcon; // 0x18
	public static string MicCloseIcon; // 0x20
	public static string PlatformIcon_Guest; // 0x28
	public static string PlatformIcon_HW; // 0x30
	public static string PlatformIcon_VK; // 0x38
	public static string PlatformIcon_FB; // 0x40
	public static string PlatformIcon_FF_VK; // 0x48
	public static string PlatformIcon_Google; // 0x50
	public static string PlatformIcon_Garena; // 0x58
	public static string[] LevelSpirteNameArray; // 0x60
	public static string[] ProfileTagLevel; // 0x68
	public static string POSITIVE_DELTA_COLOR; // 0x70
	public static string NEGATIVE_DELTA_COLOR; // 0x78
	public static string WIN_STREAK_ICON; // 0x80
	public static string WIN_STREAK_ICON_SPECIAL; // 0x88
	public static uint DefaultBoxIconItemID; // 0x90
	public static string[] LevelCommonSpirteNameArray; // 0x98
	public const string NewBgSpriteName = "UI_Ingame_Hud_Common_Circle_bg";
	public const string PocketRevivePointPlacerSpriteName = "UI_btn_ResurrectionMachine";
	public const string IceWallEquipmentPlacerSpriteName = "FF_ingame_hud_icon_Fortress";
	public const string AstrolGatePlacerSpriteName = "Hud_Trea25_Icon_Planetarium";
	public static Color NewBgActiveColor; // 0xA0
	public static Color NewIconActiveColor; // 0xB0
	public static Color NewIconCommonColor; // 0xC0
	private static OMDOLGHHCIC m_AsyncLoadTickets; // 0xD0
	public static Rect SCREEN_MARGIN_RATIO; // 0xD8
	private const string SCREENSHOT_FILE_NAME = "Free Fire Screenshot.png";
	private const string TEMP_SCREENSHOT_FILE_NAME = "Free Fire Screenshot Temp.png";
	public static float MAP_WIDTH; // 0xE8
	public static string CLICK_FILTER_MAP; // 0xF0
	public static string CLICK_FILTER_GROUP; // 0xF8
	public static string CLICK_FILTER_PVE_MAP; // 0x100
	public static string CLICK_FILTER_TEAM; // 0x108
	public static string CLICK_FILTER_GIFTRECEIVERLIST; // 0x110
	public static string CLICK_FILTER_TUTORIAL; // 0x118
	public static string CLICK_FILTER_VOUCHERLIST; // 0x120
	public static string CLICK_FILTER_TEAM_MODE_BTN; // 0x128
	public static string CLICK_FILTER_HC_GROUP; // 0x130
	public static string CLICK_FILTER_HC_TEAM_MODE_BTN; // 0x138
	public static string CLICK_FILTER_HC_DIFFICULTY_BTN; // 0x140
	public static string CLICK_FILTER_HC_DIFFICULTY_PANEL; // 0x148
	public const float PERFECT_PROPROTION_TO_ICONBOXWIDTH = 1;
	public const float PERFECT_PROPROTION_TO_ICONBOXHEIGHT = 0.5;
	private static string HINDI_CULTURE_CODE; // 0x150
	private static int[] HINDI_NUMBER_GROUP_SIZE; // 0x158
	private static readonly Color[] MARKCOLOR; // 0x160
	private static readonly Color[] MARKCOLOR_BEAM; // 0x168
	private static readonly Color[] MARKCOLOR_TEAM; // 0x170
	private static readonly Color HP_COLOR_NORMAL; // 0x178
	private static readonly Color HP_COLOR_WARNING; // 0x188
	private static readonly Color HP_COLOR_DANGER; // 0x198
	private static readonly Color SP_COLOR; // 0x1A8
	public static readonly Color HP_COLOR_KNOCK_DOWN; // 0x1B8
	public static readonly Color HP_COLOR_KNOCK_DOWN_NOBLOOD; // 0x1C8
	private static readonly Color HP_COLOR_NORMAL_VEHICLE; // 0x1D8
	private static readonly Color HP_COLOR_DANGER_VEHICLE; // 0x1E8
	private static readonly Color HP_COLOR_WOUNDED_VEHICLE; // 0x1F8
	private static readonly Color EP_COLOR_NORMAL; // 0x208
	private static readonly Color EP_COLOR_DISABLE; // 0x218
	private static readonly Color EP_COLOR_SKILL_BLOOD_POOL; // 0x228
	private static readonly Color EP_COLOR_SKILL_BLOOD_POOL_SKIN; // 0x238
	private static readonly Color EP_COLOR_SKILL_PERSONA; // 0x248
	private static readonly Color EP_COLOR_SKILL_PERSONA_LABEL; // 0x258
	private static readonly Color ELITEPASS_COLOR; // 0x268
	public static readonly Color ITEM_COLOR_NEW; // 0x278
	public static readonly Color ITEM_COLOR_DISCOUNT; // 0x288
	public static readonly Color ITEM_COLOR_LIMIT; // 0x298
	public static readonly Color ITEM_COLOR_HOT; // 0x2A8
	public static readonly Color ITEM_COLOR_EXPIRE; // 0x2B8
	public static readonly Color ITEM_COLOR_PREVIEW; // 0x2C8
	public static readonly Color ITEM_COLOR_GRENADE_CHOOSE; // 0x2D8
	public static readonly Color ITEM_COLOR_GRENADE_COMMON; // 0x2E8
	public static readonly Color ITEM_COLOR_LOADOUT_CHARGE; // 0x2F8
	public static readonly Color SKILL_COLOR_TYPE_G; // 0x308
	public static readonly Color SKILL_COLOR_TYPE_Y; // 0x318
	public static readonly Color SKILL_COLOR_TYPE_R; // 0x328
	public static readonly Color STANDARD_FF_YELLOW; // 0x338
	public static readonly Color HP_CHANGE_COLOR; // 0x348
	public static readonly Color HP_CHANGE_COLOR_NO_BLOOD; // 0x358
	private const string FF_INGAME_HUD_KEY_SPRITE = "UI_fire_bg";
	private static Action _OnRenderedScreenshot; // 0x368
	private static int _ScreenshotWaitingCameras; // 0x370
	private static Color ColorHide; // 0x374
	private static Color ColorShow; // 0x384
	private static List<Color> TeamColorList; // 0x398
	public static string[] UpgradeGemIconStateList; // 0x3A0
	public const string UGCRuntimeMapTextureName = "UGCRuntimeMapTex";

	// Properties
	public static string DefaultScreenshotFilePath { get; }
	public static string DefaultTempScreenshotFilePath { get; }
	public static string HonorChallengeScreenshotFilePath { get; }
	public static string TempHighlightPhotoFilePath { get; }
	public static string PosterScreenshotSavePath { get; }
	public static string AdminAbuseScreenshotSavePath { get; }
	public static ResourceID DEFAULT_OPT_ATLASID { get; }

	// Methods

	// RVA: 0x44674B8 Offset: 0x44674B8 VA: 0x44674B8
	public static string get_DefaultScreenshotFilePath() { }

	// RVA: 0x44675A4 Offset: 0x44675A4 VA: 0x44675A4
	public static string get_DefaultTempScreenshotFilePath() { }

	// RVA: 0x4467690 Offset: 0x4467690 VA: 0x4467690
	public static string get_HonorChallengeScreenshotFilePath() { }

	// RVA: 0x4467784 Offset: 0x4467784 VA: 0x4467784
	public static string get_TempHighlightPhotoFilePath() { }

	// RVA: 0x4467878 Offset: 0x4467878 VA: 0x4467878
	public static string get_PosterScreenshotSavePath() { }

	// RVA: 0x446796C Offset: 0x446796C VA: 0x446796C
	public static string get_AdminAbuseScreenshotSavePath() { }

	// RVA: 0x4467A58 Offset: 0x4467A58 VA: 0x4467A58
	public static ResourceID get_DEFAULT_OPT_ATLASID() { }

	// RVA: 0x4467AFC Offset: 0x4467AFC VA: 0x4467AFC
	public static bool IsEquippedByID(uint id) { }

	// RVA: 0x446839C Offset: 0x446839C VA: 0x446839C
	public static bool IsClothesSetEquipByID(uint id) { }

	// RVA: 0x4468600 Offset: 0x4468600 VA: 0x4468600
	public static bool IsDefaultItemByID(uint id) { }

	// RVA: 0x4468748 Offset: 0x4468748 VA: 0x4468748
	public static bool IsCanEquipeByID(uint id) { }

	// RVA: 0x44688D4 Offset: 0x44688D4 VA: 0x44688D4
	public static string WrapText(UILabel label, string value) { }

	// RVA: 0x44689CC Offset: 0x44689CC VA: 0x44689CC
	public static string SeparateDigit(int number, string cultureCode) { }

	// RVA: 0x4468BB4 Offset: 0x4468BB4 VA: 0x4468BB4
	public static string FormatCount(ulong count) { }

	// RVA: 0x4468DD8 Offset: 0x4468DD8 VA: 0x4468DD8
	public static float GetAnimDuratin(Animation animation, string clipName) { }

	// RVA: 0x4468F90 Offset: 0x4468F90 VA: 0x4468F90
	public static void PauseResumeGameObjectAnim(GameObject go, bool pause) { }

	// RVA: 0x446A220 Offset: 0x446A220 VA: 0x446A220
	public static void ResetAnimation(Animation animation, string clipName) { }

	// RVA: 0x446A434 Offset: 0x446A434 VA: 0x446A434
	public static void SkipLastAnimation(Animation animation, string clipName) { }

	// RVA: 0x446A618 Offset: 0x446A618 VA: 0x446A618
	public static void SkipAnimation(Animation animation, string clipName) { }

	// RVA: 0x446A81C Offset: 0x446A81C VA: 0x446A81C
	public static void ResetAllAnimation(Animation animation) { }

	// RVA: 0x446ABF0 Offset: 0x446ABF0 VA: 0x446ABF0
	public static uint PlayAnimAndCallFunWhenAnimEnds(Animation anim, string animName, Action action) { }

	// RVA: 0x446AE1C Offset: 0x446AE1C VA: 0x446AE1C
	public static bool AdjustSlotSpriteSize(UISprite InSprite, Vector2 InMargin) { }

	// RVA: 0x446B144 Offset: 0x446B144 VA: 0x446B144
	public static Color GetColorByItemLevel(int level) { }

	// RVA: 0x446B220 Offset: 0x446B220 VA: 0x446B220
	public static Color GetColorByBuffLevel(int level) { }

	// RVA: 0x446B33C Offset: 0x446B33C VA: 0x446B33C
	public static Color GetBeamColorByTeam(int teamIndex, byte teamId) { }

	// RVA: 0x446B690 Offset: 0x446B690 VA: 0x446B690
	public static Color GetBeamColorByTeamIndexRoom(int teamIndex) { }

	// RVA: 0x446B7A4 Offset: 0x446B7A4 VA: 0x446B7A4
	public static Color GetMarkColorByTeamIndex2(int teamIndex, bool loopFilter = true) { }

	// RVA: 0x446B9A4 Offset: 0x446B9A4 VA: 0x446B9A4
	public static Color GetMarkColorByTeamIndex(int teamIndex) { }

	// RVA: 0x446BB98 Offset: 0x446BB98 VA: 0x446BB98
	public static Color GetMarkColorByTeamIndexRoom(int teamIndex) { }

	// RVA: 0x446BCB8 Offset: 0x446BCB8 VA: 0x446BCB8
	public static Color GetMarkColorByTeam(int teamIndex, byte teamId) { }

	// RVA: 0x446BDEC Offset: 0x446BDEC VA: 0x446BDEC
	public static Color GetRoomOBPlayerStateTeamColor(byte scTeamId) { }

	// RVA: 0x446BF0C Offset: 0x446BF0C VA: 0x446BF0C
	public static string GetMarkStrWithName(string name, int teamIndex, HMGPJFPFGNN targetId, string extraStr1 = "  ", string extraStr2 = "  ") { }

	// RVA: 0x446C22C Offset: 0x446C22C VA: 0x446C22C
	public static Color GetVehicleHPColor(float ratio) { }

	// RVA: 0x446C374 Offset: 0x446C374 VA: 0x446C374
	public static Color GetVehicleHPColorForHorse(float ratio) { }

	[IDTag(0)]
	// RVA: 0x446C520 Offset: 0x446C520 VA: 0x446C520
	public static Color GetHPColor(bool isDieing, float ratio) { }

	[IDTag(1)]
	// RVA: 0x446C700 Offset: 0x446C700 VA: 0x446C700
	public static Color GetHPColor(Player player, float ratio) { }

	// RVA: 0x446C86C Offset: 0x446C86C VA: 0x446C86C
	public static Color GetSPColor() { }

	// RVA: 0x446C914 Offset: 0x446C914 VA: 0x446C914
	public static bool GetEPColor(Player player, out Color barColor1, out Color barColor2, out Color labelColor) { }

	// RVA: 0x446CC48 Offset: 0x446CC48 VA: 0x446CC48
	public static Color GetElitePassColor(bool isFirePass) { }

	// RVA: 0x446CD04 Offset: 0x446CD04 VA: 0x446CD04
	public static Color GetHPChangedColor() { }

	// RVA: 0x446CE10 Offset: 0x446CE10 VA: 0x446CE10
	public static void SetTagStyle(uint tagType, UISprite tagIcon, uint gameMode, uint matchMode) { }

	// RVA: 0x446D11C Offset: 0x446D11C VA: 0x446D11C
	public static bool BindAtlasSpriteByResourceID(ResourceID InResID, UISprite InSprite, Action<bool> onCDNLoaded) { }

	[IDTag(0)]
	// RVA: 0x446D4C0 Offset: 0x446D4C0 VA: 0x446D4C0
	public static void BindFFIngameHudSprite(UISprite InSprite, string InSpriteName) { }

	[IDTag(1)]
	// RVA: 0x446D6D8 Offset: 0x446D6D8 VA: 0x446D6D8
	public static void BindFFIngameHudSprite(Transform InParent, string InPath, string InSpriteName) { }

	// RVA: 0x446D880 Offset: 0x446D880 VA: 0x446D880
	public static uint BindAtlasSpriteByResourceIDAsync(ResourceID InResID, UISprite InSprite, Action<UISprite> action) { }

	[IDTag(0)]
	// RVA: 0x446DC20 Offset: 0x446DC20 VA: 0x446DC20
	public static void SetActive(GameObject go, bool state) { }

	// RVA: 0x446DD40 Offset: 0x446DD40 VA: 0x446DD40
	public static string ToEnglishOrdinal(int number) { }

	[IDTag(1)]
	// RVA: 0x446DEB0 Offset: 0x446DEB0 VA: 0x446DEB0
	public static void SetActive(VFXCreateHelper go, bool state) { }

	// RVA: 0x446DFF4 Offset: 0x446DFF4 VA: 0x446DFF4
	public static bool GetAtlasSpriteByResourceID(ResourceID InResID, out string OutStrSprite, out UIAtlas OutAtlas) { }

	// RVA: 0x446E43C Offset: 0x446E43C VA: 0x446E43C
	public static uint GetAtlasSpriteByResourceIDAsync(int spriteInstanceID, ResourceID InResID, Action<string, UIAtlas> callBack) { }

	// RVA: 0x446E7A8 Offset: 0x446E7A8 VA: 0x446E7A8
	public static bool Vector3StringToVector3(string str, char splitChar, out Vector3 result) { }

	// RVA: 0x446E8CC Offset: 0x446E8CC VA: 0x446E8CC
	public static bool Vector4StringToVector4(string str, char splitChar, out Vector4 result) { }

	// RVA: 0x446EA0C Offset: 0x446EA0C VA: 0x446EA0C
	public static bool Vector2StringToVector2(string str, char splitChar, out Vector2 result) { }

	// RVA: 0x446EB0C Offset: 0x446EB0C VA: 0x446EB0C
	public static void ChangeLayer(Transform trans, string targetLayer) { }

	// RVA: 0x446EEEC Offset: 0x446EEEC VA: 0x446EEEC
	public static void SetHippoCrisisLevelIcon(UISprite sprite, uint level) { }

	// RVA: 0x446F178 Offset: 0x446F178 VA: 0x446F178
	public static string GetLevelSprite(int EquipmentLevel) { }

	// RVA: 0x446F288 Offset: 0x446F288 VA: 0x446F288
	public static string GetLevelCommonSprite(int level) { }

	// RVA: 0x446EFF8 Offset: 0x446EFF8 VA: 0x446EFF8
	public static void SetSpriteNameByString(UISprite sprite, string spriteName, UIUtils.SpriteScaleType scaleType = 2, bool makePixelPerfect = true) { }

	// RVA: 0x446F7F0 Offset: 0x446F7F0 VA: 0x446F7F0
	public static void SetSpriteNameByStringAsync(UISprite sprite, string spriteName, UIUtils.SpriteScaleType scaleType = 2, bool makePixelPerfect = true) { }

	// RVA: 0x446FC28 Offset: 0x446FC28 VA: 0x446FC28
	public static void TryAddBluePrintComposeItem(UISprite bluePrintSprite, uint bluePrintItemID, bool makepixelPerfect = false) { }

	// RVA: 0x4470698 Offset: 0x4470698 VA: 0x4470698
	public static void ShowComposeIconSprite(UISprite sprite, bool isActive) { }

	// RVA: 0x4470824 Offset: 0x4470824 VA: 0x4470824
	public static Vector3[] CalcWigetCornerLocalPos(UIWidget target) { }

	// RVA: 0x44709C8 Offset: 0x44709C8 VA: 0x44709C8
	public static void SetTextureUrl(UINetworkTexture cdnTex, string url, UIUtils.TextureScaleType scaleType = 0, Action callback, bool releaseUnused = false, bool needCache = true) { }

	// RVA: 0x4470BF0 Offset: 0x4470BF0 VA: 0x4470BF0
	public static bool SetSpriteNameWithId(UISprite sprite, ResourceID resourceID, UIUtils.SpriteScaleType scaleType = 2, bool makePixelPerfect = true, uint id = 0) { }

	// RVA: 0x446F3A8 Offset: 0x446F3A8 VA: 0x446F3A8
	public static void SetSpriteName(UISprite sprite, ResourceID resourceID, UIUtils.SpriteScaleType scaleType = 2, bool makePixelPerfect = true, Action callbackLoaded) { }

	// RVA: 0x4471064 Offset: 0x4471064 VA: 0x4471064
	public static void MakeTextureFit(UITexture texture, UIUtils.TextureScaleType scaleType, int w, int h) { }

	// RVA: 0x4470DF8 Offset: 0x4470DF8 VA: 0x4470DF8
	public static void MakeSpriteFit(UISprite sprite, UIUtils.SpriteScaleType scaleType = 2, bool makePixelPerfect = true) { }

	// RVA: 0x4471238 Offset: 0x4471238 VA: 0x4471238
	public static void SetSkinElement(UISprite sprite, string name, bool async, string defaultName, UIUtils.SpriteScaleType scaleType = 2, bool makePixelPerfect = false) { }

	// RVA: 0x446F970 Offset: 0x446F970 VA: 0x446F970
	public static uint SetSpriteNameAsync(UISprite sprite, ResourceID resourceID, UIUtils.SpriteScaleType scaleType = 2, bool makePixelPerfect = true, Action loadedCallback) { }

	// RVA: 0x447146C Offset: 0x447146C VA: 0x447146C
	private static void OnAtlasSpriteLoaded(UISprite sprite, string spriteName, UIAtlas atlas, UIUtils.SpriteScaleType scaleType, bool makePixelPerfect) { }

	// RVA: 0x447175C Offset: 0x447175C VA: 0x447175C
	public static void CancelUIAtlasAsyncLoad(uint ticket) { }

	// RVA: 0x4471814 Offset: 0x4471814 VA: 0x4471814
	public static void SetSpriteTokenIcon(UISprite targetSprite, EInventory.AwardType tokenType, uint tokenID, UIUtils.SpriteScaleType scaleType = 2, bool makePixelPerfect = true) { }

	[IDTag(0)]
	// RVA: 0x4471B8C Offset: 0x4471B8C VA: 0x4471B8C
	public static void SetSpriteItemIcon(UISprite targetSprite, Vector2 maxSize, ResourceID iconRes, bool enableEnlarge = false) { }

	[IDTag(1)]
	// RVA: 0x447202C Offset: 0x447202C VA: 0x447202C
	public static void SetSpriteItemIcon(UISprite targetSprite, Vector2 maxSize, ResourceID iconRes, UISprite Bg, Vector2 BgPending, bool BgFixedHeight = true) { }

	// RVA: 0x44721B4 Offset: 0x44721B4 VA: 0x44721B4
	public static void MoveScrollViewToBottom(UIScrollView scrollView) { }

	// RVA: -1 Offset: -1
	public static bool IsSameList<T>(List<T> list_a, List<T> list_b) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79E99A4 Offset: 0x79E99A4 VA: 0x79E99A4
	|-UIUtils.IsSameList<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x4472420 Offset: 0x4472420 VA: 0x4472420
	public static void SaveScreenshot(string filePath, UIUtils.OnSavedScreenshot saved, bool needRotationResultPic, int width = 0, int height = 0, bool isIgnoreUI = false, bool waitForOneFrame = false, Camera[] useCustomCameras, UIUtils.OnCreatedScreenshot created) { }

	// RVA: 0x4473330 Offset: 0x4473330 VA: 0x4473330
	public static RenderTexture RenderToRT(RenderTexture targetRT, Action done, int width = 0, int height = 0, bool isIgnoreUI = true, Camera[] useCustomCameras) { }

	// RVA: 0x4473598 Offset: 0x4473598 VA: 0x4473598
	public static void SaveRTToFile(RenderTexture rt, string filePath, UIUtils.OnSavedScreenshotRT saved, bool needRotationResultPic, UIUtils.OnCreatedScreenshotRT created) { }

	// RVA: 0x44738C8 Offset: 0x44738C8 VA: 0x44738C8
	public static Texture2D RotationTexture(Texture2D originalTexture, bool clockwise = true) { }

	// RVA: 0x4473B38 Offset: 0x4473B38 VA: 0x4473B38
	public static bool SaveImageToFile(Texture2D image, string filePath, bool tryDeleteFirst = true) { }

	// RVA: 0x4473EEC Offset: 0x4473EEC VA: 0x4473EEC
	public static Texture2D ResizeTexture(Texture2D source, int width, int height, UIUtils.ResizedTexStyle style = 0) { }

	// RVA: 0x44742A4 Offset: 0x44742A4 VA: 0x44742A4
	public static UIUtils.ImageType GetImageType(byte[] src) { }

	// RVA: 0x44744F0 Offset: 0x44744F0 VA: 0x44744F0
	private static void OnRenderedScreenshot() { }

	[IDTag(1)]
	// RVA: 0x44745DC Offset: 0x44745DC VA: 0x44745DC
	private static void OnCameraRenderedScreenshot(UIUtils.ScreenshotRenderHandler handler) { }

	// RVA: 0x4474724 Offset: 0x4474724 VA: 0x4474724
	private static void OnCameraUpdateScreenshot(UIUtils.ScreenshotRenderNewHandler handler) { }

	[IDTag(0)]
	// RVA: 0x447483C Offset: 0x447483C VA: 0x447483C
	private static void OnCameraRenderedScreenshot(UIUtils.ScreenshotRenderNewHandler handler) { }

	// RVA: 0x44749FC Offset: 0x44749FC VA: 0x44749FC
	private static void OnCameraUpdateScreenshoWithoutDestory(UIUtils.ScreenshotRenderNewHandler handler) { }

	// RVA: 0x4474A50 Offset: 0x4474A50 VA: 0x4474A50
	private static void OnCameraRenderedScreenshotWithDestory(UIUtils.ScreenshotRenderNewHandler handler) { }

	// RVA: 0x44726D0 Offset: 0x44726D0 VA: 0x44726D0
	public static void RenderScreenshot(RenderTexture screenshot, Action done, bool isIgnoreUI = false, bool waitForOneFrame = false, Camera[] useCustomCameras, bool destroyOnCameraRendered = false, bool renderToScreen = true) { }

	// RVA: 0x4474D14 Offset: 0x4474D14 VA: 0x4474D14
	public static int GetRareTypeSortValueByItemID(uint id) { }

	// RVA: 0x4474DF4 Offset: 0x4474DF4 VA: 0x4474DF4
	public static int GetRareTypeSortValue(uint rare) { }

	// RVA: 0x4474E70 Offset: 0x4474E70 VA: 0x4474E70
	public static List<string> GenerateProbabilityStringOnlyQuality(List<RareProbability> probabilityList, string content) { }

	// RVA: 0x4475834 Offset: 0x4475834 VA: 0x4475834
	public static List<string> GenerateProbabilityString(List<RareProbability> rare_pr, List<ItemProbability> item_pr, List<AwardTypeProbability> award_type_pr, ESwitch.SwitchFunc probabilitySwitchDesc, uint firstItemId = 0) { }

	// RVA: 0x4477150 Offset: 0x4477150 VA: 0x4477150
	public static void GenerateRareTypeProbability(List<RareProbability> rare_pr, ESwitch.SwitchFunc probabilitySwitchDesc, out List<uint> rareList, out List<string> probabilityList) { }

	// RVA: 0x4477938 Offset: 0x4477938 VA: 0x4477938
	public static void GenerateItemProbability(uint gachaID, List<ItemProbability> item_pr, List<AwardTypeProbability> award_type_pr, ESwitch.SwitchFunc probabilitySwitchDesc, out List<UIGachaRulesPopUpRateItemData> itemInfoList, uint firstItemId = 0) { }

	// RVA: 0x44754BC Offset: 0x44754BC VA: 0x44754BC
	public static string GenerateDecimalProbability(string content, uint probability) { }

	// RVA: 0x4476ED8 Offset: 0x4476ED8 VA: 0x4476ED8
	public static string ItemLimitTimeFormat(uint deltaTime) { }

	// RVA: 0x4478A80 Offset: 0x4478A80 VA: 0x4478A80
	public static void CalFullScreenSize(out float width, out float height) { }

	// RVA: 0x4478C44 Offset: 0x4478C44 VA: 0x4478C44
	public static void CalcFullScreenUISize_ExcludeNotch(out float width, out float height) { }

	// RVA: 0x4478D68 Offset: 0x4478D68 VA: 0x4478D68
	public static void SetCSFactionName(bool isTeamA, UILabel label) { }

	// RVA: 0x4478E50 Offset: 0x4478E50 VA: 0x4478E50
	public static void SetCSFactionIntroduction(bool isTeamA, UILabel label) { }

	// RVA: 0x4478F38 Offset: 0x4478F38 VA: 0x4478F38
	public static void SetCSFactionIcon(bool isTeamA, UISprite sprite, bool isLarge = true) { }

	// RVA: 0x447912C Offset: 0x447912C VA: 0x447912C
	public static void SetCSFactionIconNew(bool isTeamA, UISprite sprite, bool isLarge = true) { }

	// RVA: 0x4479084 Offset: 0x4479084 VA: 0x4479084
	public static string CSFactionIcon(bool isTeamA) { }

	// RVA: 0x4479278 Offset: 0x4479278 VA: 0x4479278
	public static string CSFactionIconNew(bool isTeamA) { }

	// RVA: 0x4479320 Offset: 0x4479320 VA: 0x4479320
	public static void SetFactionIcon(bool attack, UISprite sprite) { }

	// RVA: 0x4479464 Offset: 0x4479464 VA: 0x4479464
	public static string FactionIcon(bool attack) { }

	// RVA: 0x447950C Offset: 0x447950C VA: 0x447950C
	public static void SetFactionDescription(bool isAttack, UILabel label) { }

	// RVA: 0x44795F4 Offset: 0x44795F4 VA: 0x44795F4
	public static void FilterInput(UIInput input) { }

	// RVA: 0x4479718 Offset: 0x4479718 VA: 0x4479718
	public static CSSharedItemData GetNeedChangeItem(CSSharedItemData itemdata) { }

	// RVA: 0x4479944 Offset: 0x4479944 VA: 0x4479944
	public static bool CheckNeedChangeIcon(CSSharedItemData itemdata, out ResourceID resid, out bool isGemOrCoin) { }

	[IDTag(0)]
	// RVA: 0x446FF88 Offset: 0x446FF88 VA: 0x446FF88
	public static void AddIncubatorComposeIcon(UISprite bluePrintIcon, ResourceID resID, bool isNeedSpecialModification) { }

	[IDTag(1)]
	// RVA: 0x44703B8 Offset: 0x44703B8 VA: 0x44703B8
	public static void AddIncubatorComposeIcon(UISprite bluePrintIcon, UIAtlas atlas, string name, bool isNeedSpecialModification) { }

	// RVA: 0x4479DEC Offset: 0x4479DEC VA: 0x4479DEC
	private static void SetIncubatorComposeIcon(UISprite boxIcon, UISprite sprite, bool isNeedSpecialModification) { }

	[IDTag(0)]
	// RVA: 0x447A1B8 Offset: 0x447A1B8 VA: 0x447A1B8
	public static void ChangeIcon(UISprite boxIcon, ResourceID resID, string name, Vector3 pos, bool isGemOrCoin) { }

	[IDTag(1)]
	// RVA: 0x447A4C8 Offset: 0x447A4C8 VA: 0x447A4C8
	public static void ChangeIcon(UISprite boxIcon, UIAtlas atlas, string name, Vector3 pos, bool isGemOrCoin) { }

	// RVA: 0x447A748 Offset: 0x447A748 VA: 0x447A748
	private static void SetComposeIcon(UISprite boxIcon, UISprite sprite, Vector3 pos, bool isGemOrCoin) { }

	// RVA: 0x447AA94 Offset: 0x447AA94 VA: 0x447AA94
	public static void SetQualityBG(int Quality, UISprite QualityBG, UISprite QualityNameBG01, UISprite SpriteQualityPlus, UISprite SpriteOrangeQualityPlus) { }

	// RVA: 0x447AE68 Offset: 0x447AE68 VA: 0x447AE68
	public static void SetQualityMidBG(int Quality, UISprite QualityBG, UISprite QualityNameBG01, UISprite SpriteQualityPlus, UISprite SpriteOrangeQualityPlus) { }

	// RVA: 0x447B23C Offset: 0x447B23C VA: 0x447B23C
	public static void SetQualityBG2(int Quality, UISprite QualityBG, UISprite QualityNameBG01, UISprite SpriteQualityPlus, UISprite SpriteOrangeQualityPlus) { }

	// RVA: 0x447B610 Offset: 0x447B610 VA: 0x447B610
	public static void SetQualityBG3(int Quality, UISprite QualityBG, UISprite QualityNameBG01, UISprite SpriteQualityPlus, UISprite SpriteOrangeQualityPlus) { }

	// RVA: 0x447B9E4 Offset: 0x447B9E4 VA: 0x447B9E4
	public static void SetQualityProfileCustom(int Quality, UISprite QualityBG, UISprite QualityLight, UISprite SpriteQualityPlus, UISprite SpriteOrangeQualityPlus) { }

	// RVA: 0x447BD90 Offset: 0x447BD90 VA: 0x447BD90
	public static void SetQualityWeapon(int Quality, UISprite QualityBG, UISprite QualityNameBG01, UISprite SpriteQualityPlus, UISprite SpriteOrangeQualityPlus) { }

	// RVA: 0x447C16C Offset: 0x447C16C VA: 0x447C16C
	public static void SetQualityWithNoBG(int Quality, UISprite QualityNameBG01, UISprite SpriteQualityPlus, UISprite SpriteOrangeQualityPlus) { }

	// RVA: 0x447C408 Offset: 0x447C408 VA: 0x447C408
	public static void SetWeaponQualityBG(int Quality, UISprite QualityBG, UISprite QualityNameBG01, UISprite SpriteQualityPlus, UISprite SpriteOrangeQualityPlus) { }

	// RVA: 0x447C7E4 Offset: 0x447C7E4 VA: 0x447C7E4
	public static Color GetHCQualityColor(uint quality, bool isQualityLine = false) { }

	// RVA: 0x447C880 Offset: 0x447C880 VA: 0x447C880
	public static void SetHCQualityAtlasSprite(int Quality, UISprite QualityBG) { }

	// RVA: 0x447CA44 Offset: 0x447CA44 VA: 0x447CA44
	public static void SetQualityBGWithoutBg01(int Quality, UISprite QualityBG, UISprite SpriteQualityPlus, UISprite SpriteOrangeQualityPlus) { }

	// RVA: 0x447CCD8 Offset: 0x447CCD8 VA: 0x447CCD8
	public static void SetSpriteByNum(int num, UISprite[] sprites, string spriteNamePrefix) { }

	// RVA: 0x447CE78 Offset: 0x447CE78 VA: 0x447CE78
	public static string FormatBigNum(string num, int digit = 3, string sign = ",") { }

	// RVA: 0x447D1B4 Offset: 0x447D1B4 VA: 0x447D1B4
	public static void InitNGUINotchSetting(bool reset = false) { }

	// RVA: 0x447D844 Offset: 0x447D844 VA: 0x447D844
	public static bool IsBG1500x750(ResourceID bg) { }

	// RVA: 0x447E9A4 Offset: 0x447E9A4 VA: 0x447E9A4
	public static bool IsBG1834x1070(ResourceID bg) { }

	// RVA: 0x447E9F8 Offset: 0x447E9F8 VA: 0x447E9F8
	public static Vector2 FitBgSize(int width, int height) { }

	// RVA: 0x447ECFC Offset: 0x447ECFC VA: 0x447ECFC
	public static void ClipCDNTexture(UINetworkTexture cdnTexture) { }

	// RVA: 0x447EF74 Offset: 0x447EF74 VA: 0x447EF74
	public static Texture2D GetWorkShopMap(uint mapID) { }

	// RVA: 0x447F0E0 Offset: 0x447F0E0 VA: 0x447F0E0
	public static Texture2D GetWorkShopMiniMap(uint mapID) { }

	// RVA: 0x447F254 Offset: 0x447F254 VA: 0x447F254
	public static Vector2 ProjectToMapUVPos(uint mapID, Vector2 pos2D) { }

	// RVA: 0x447F360 Offset: 0x447F360 VA: 0x447F360
	public static void BuildWorkShopMap(SceneEditSlotInfo slotInfo, UITexture bitMaptexture, UISprite iconSprite, UITexture iconSpriteSpawnParent) { }

	// RVA: 0x4480160 Offset: 0x4480160 VA: 0x4480160
	public static bool NeedShowProfileInfo() { }

	// RVA: 0x448026C Offset: 0x448026C VA: 0x448026C
	public static float CalRatioByGroupMode(MHDHIJFMCHE mode) { }

	// RVA: 0x44802D4 Offset: 0x44802D4 VA: 0x44802D4
	public static int CalMatchInfoBgWidth(MHDHIJFMCHE mode) { }

	// RVA: 0x448034C Offset: 0x448034C VA: 0x448034C
	public static void AdjustClipPanelWithActiveWidth(UIPanel scrollViewPanel, bool changeChild = true) { }

	// RVA: 0x44806F8 Offset: 0x44806F8 VA: 0x44806F8
	public static void SetButtonActiveAndGray(UIButton button, bool active) { }

	// RVA: 0x4480878 Offset: 0x4480878 VA: 0x4480878
	public static void SetUILabelWithSprite(UILabel label, string text, List<ResourceID> resourceList) { }

	// RVA: 0x4480F6C Offset: 0x4480F6C VA: 0x4480F6C
	public static void AddAllDragViewIgnorePlayerInput(Transform root) { }

	// RVA: 0x4481128 Offset: 0x4481128 VA: 0x4481128
	public static void ClearIgnoreUserInputState() { }

	// RVA: 0x4481240 Offset: 0x4481240 VA: 0x4481240
	public static StandardTabTagConfig GetStandardTabTagConfig(EEventTag eEvent) { }

	// RVA: 0x44813D4 Offset: 0x44813D4 VA: 0x44813D4
	public static void SetLabelColor(UILabel label, string labelColor, string gradientTop = "", string gradientBottom = "") { }

	// RVA: 0x44815B8 Offset: 0x44815B8 VA: 0x44815B8
	public static bool CreateVFXByResName(Transform parent, string resName) { }

	// RVA: 0x4481848 Offset: 0x4481848 VA: 0x4481848
	public static GameObject CreateVFXByResID(Transform parent, ResourceID resId, bool needReset = true) { }

	// RVA: 0x4481AB8 Offset: 0x4481AB8 VA: 0x4481AB8
	public static GameObject CreateVFXByStringName(Transform parent, string resName) { }

	// RVA: 0x4481D74 Offset: 0x4481D74 VA: 0x4481D74
	public static void SetSpriteViewByResName(UISprite sprite, string resName) { }

	// RVA: 0x4481F10 Offset: 0x4481F10 VA: 0x4481F10
	public static void SetEntranceClick(string newbietype, NewbieGuideId guideId) { }

	// RVA: 0x4482190 Offset: 0x4482190 VA: 0x4482190
	public static void ShowEntranceLockTip(uint entranceId) { }

	// RVA: 0x44823FC Offset: 0x44823FC VA: 0x44823FC
	public static void ShowEntranceLockTipByLevel(uint unLockLevel) { }

	// RVA: 0x4482610 Offset: 0x4482610 VA: 0x4482610
	public static string GetText(bool locSwitch, string key, object[] args) { }

	[Extension]
	// RVA: 0x448282C Offset: 0x448282C VA: 0x448282C
	public static bool Play(Animation self, string clipName, out float clipLength) { }

	[Extension]
	// RVA: 0x448294C Offset: 0x448294C VA: 0x448294C
	public static void Sample(Animation self, string clipName, float samplePercentage) { }

	[Extension]
	[Obsolete("if there are three animation clips, the order of animation state will change at runtime after Animation.Play()")]
	// RVA: 0x4482A48 Offset: 0x4482A48 VA: 0x4482A48
	public static AnimationState GetAnimStateByIndex(Animation self, int clipIndex) { }

	[Obsolete("if there are three animation clips, the order of animation state will change at runtime after Animation.Play()")]
	[Extension]
	// RVA: 0x4482D74 Offset: 0x4482D74 VA: 0x4482D74
	public static void PlayByIndex(Animation self, int index) { }

	[Obsolete("if there are three animation clips, the order of animation state will change at runtime after Animation.Play()")]
	[Extension]
	// RVA: 0x4482E6C Offset: 0x4482E6C VA: 0x4482E6C
	public static void SampleByIndex(Animation self, int clipIndex, float samplePercentage) { }

	// RVA: 0x4482FB8 Offset: 0x4482FB8 VA: 0x4482FB8
	public static uint CalculateFloorDiscountPercentage(uint originalPrice, uint discountPrice) { }

	[Extension]
	// RVA: 0x44831B4 Offset: 0x44831B4 VA: 0x44831B4
	public static string[] GetAnimationClipNameArrayWithHelper(Animation self) { }

	// RVA: 0x44832AC Offset: 0x44832AC VA: 0x44832AC
	public static void AdaptationBGSize(UIWidget widget) { }

	[IDTag(1)]
	// RVA: 0x44833EC Offset: 0x44833EC VA: 0x44833EC
	public static void GetMiniMapAndAreaNameRes(uint mapId, string lang, out ResourceID miniMapRes, out ResourceID areaNameRes, bool pcMiniMap = false) { }

	[IDTag(0)]
	// RVA: 0x4483540 Offset: 0x4483540 VA: 0x4483540
	public static void GetMiniMapAndAreaNameRes(uint mapId, string lang, out ResourceID miniMapRes, out ResourceID areaNameRes, bool pcMiniMap, uint specialLayerMapId, uint specialLayerId, CGNABIPCLIJ activityType = 0) { }

	// RVA: 0x4483BB8 Offset: 0x4483BB8 VA: 0x4483BB8
	public static ResourceID GetMiniMapName(uint map_id, string lang) { }

	// RVA: 0x4483C8C Offset: 0x4483C8C VA: 0x4483C8C
	public static void SetLWFactionName(int teamIndex, UILabel label) { }

	// RVA: 0x4483E40 Offset: 0x4483E40 VA: 0x4483E40
	public static void SetLWFactionIcon(int teamIndex, UISprite sprite) { }

	// RVA: 0x4483FC8 Offset: 0x4483FC8 VA: 0x4483FC8
	public static void ChestChangeText(ChestChangeTextData changeText, UILabel originalLabel, UILabel label) { }

	// RVA: 0x44842D8 Offset: 0x44842D8 VA: 0x44842D8
	private static void ResetChestChangeText(UILabel originalLabel, UILabel changedLabel) { }

	// RVA: 0x44844E4 Offset: 0x44844E4 VA: 0x44844E4
	public static void ChestChangeColor(ChestChangeTextData changeText, UIColor originalColor, UIColor color) { }

	// RVA: 0x4484694 Offset: 0x4484694 VA: 0x4484694
	private static void ResetChestChangeColor(UIColor originalColor, UIColor changedColor) { }

	// RVA: 0x44847CC Offset: 0x44847CC VA: 0x44847CC
	public static void ChestChangeSprite(ChestChangeTextData changeText, UISprite originalSprite, UISprite sprite) { }

	// RVA: 0x448497C Offset: 0x448497C VA: 0x448497C
	private static void ResetChestChangeSprite(UISprite originalSprite, UISprite changedSprite) { }

	// RVA: 0x4484AB4 Offset: 0x4484AB4 VA: 0x4484AB4
	public static void SetLWRankIcon(int teamIndex, UISprite sprite) { }

	// RVA: 0x446B580 Offset: 0x446B580 VA: 0x446B580
	public static Color GetTeamColor(int index) { }

	[Extension]
	[IDTag(0)]
	// RVA: 0x4484C38 Offset: 0x4484C38 VA: 0x4484C38
	public static string getScenePath(Transform obj) { }

	[Extension]
	[IDTag(1)]
	// RVA: 0x4484DDC Offset: 0x4484DDC VA: 0x4484DDC
	public static string getScenePath(GameObject gameObj) { }

	// RVA: 0x4484F00 Offset: 0x4484F00 VA: 0x4484F00
	public static bool SetupHudWeaponIconWithID(uint weaponID, UISprite weaponIcon) { }

	// RVA: 0x4485080 Offset: 0x4485080 VA: 0x4485080
	public static string GetPersistentDataTypeToLocKey(HKOGNEEIDPA t) { }

	// RVA: 0x4485244 Offset: 0x4485244 VA: 0x4485244
	public static string GetPersistentDataTypeValue(HKOGNEEIDPA t, float val) { }

	// RVA: -1 Offset: -1
	public static void ShuffleList<T>(List<T> list) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EA014 Offset: 0x79EA014 VA: 0x79EA014
	|-UIUtils.ShuffleList<object>
	|
	|-RVA: 0x79EA140 Offset: 0x79EA140 VA: 0x79EA140
	|-UIUtils.ShuffleList<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x44853A4 Offset: 0x44853A4 VA: 0x44853A4
	public static int AdjustPanelsDepthWithBase(Transform panelsRoot, int baseDepth) { }

	// RVA: 0x44856E8 Offset: 0x44856E8 VA: 0x44856E8
	public static string SecFormat(uint _sec) { }

	// RVA: 0x44857F4 Offset: 0x44857F4 VA: 0x44857F4
	private static string ZeroFill(uint n) { }

	// RVA: 0x44858B4 Offset: 0x44858B4 VA: 0x44858B4
	public static string CapitalizeFirstLetter(string input) { }

	[Extension]
	// RVA: 0x44859C8 Offset: 0x44859C8 VA: 0x44859C8
	public static Quaternion CalReverseRotation(Quaternion self) { }

	// RVA: 0x4485B9C Offset: 0x4485B9C VA: 0x4485B9C
	public static Quaternion CalReverseRotationByRotZ(float mapRotationZ) { }

	// RVA: 0x4485C48 Offset: 0x4485C48 VA: 0x4485C48
	public static void SetTechDeviceItemBG(UISprite techDeviceBg, GHCINCDMBFG itemDataEffectLevel, bool isPassive = false) { }

	// RVA: 0x4485DD0 Offset: 0x4485DD0 VA: 0x4485DD0
	public static Color GetColorByString(string str) { }

	// RVA: 0x4485E58 Offset: 0x4485E58 VA: 0x4485E58
	public static bool Float3ToVector3(float[] floats, out Vector3 v3) { }

	// RVA: 0x4485F40 Offset: 0x4485F40 VA: 0x4485F40
	public static string GetUpgradeGemIconSpriteName(UIUtils.EUpgradeGemIconState state) { }

	// RVA: 0x4485FFC Offset: 0x4485FFC VA: 0x4485FFC
	public static Texture2D BilinearInterpolationResize(Texture2D source, int targetWidth, int targetHeight) { }

	// RVA: 0x4486164 Offset: 0x4486164 VA: 0x4486164
	public static Color GetColorWithAlphaByString(string colorStr) { }

	// RVA: 0x4486290 Offset: 0x4486290 VA: 0x4486290
	public static long ConvertTicksToTimeStampMs(long ticks) { }

	// RVA: 0x447FF48 Offset: 0x447FF48 VA: 0x447FF48
	public static void DestroyUGCRuntimeMapTexture(UITexture texture) { }

	// RVA: 0x4486318 Offset: 0x4486318 VA: 0x4486318
	public static bool ShouldShowUGCCustomCover(SceneEditSlotInfo slotInfo, bool allowUnapprovedCover = false) { }

	// RVA: 0x4486394 Offset: 0x4486394 VA: 0x4486394
	public static bool TryGetUGCMapCoverUrl(SceneEditSlotInfo slotInfo, ERecommendationType recommendationType, out string url, bool allowUnapprovedCover = false) { }

	// RVA: 0x44865FC Offset: 0x44865FC VA: 0x44865FC
	public static string GetUGCMapDefaultCoverUrl(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x44866C4 Offset: 0x44866C4 VA: 0x44866C4
	public static void SetUGCMapBg(SceneEditSlotInfo slotInfo, ERecommendationType recommendationType, UINetworkTexture cdnSlotIcon, UITexture gameMapBg, UITexture gameBitMap, UITexture gameBitOutlineMap, UISprite iconItemSprite, bool allowUnapprovedCover = false) { }

	// RVA: 0x4486D08 Offset: 0x4486D08 VA: 0x4486D08
	public static void SetUGCMapBgEditor(SceneEditSlotInfo slotInfo, ERecommendationType recommendationType, GameObject gameMapRoot, UINetworkTexture cdnSlotIcon, UITexture gameMapBg, UITexture gameBitMap, UITexture gameBitOutlineMap, bool allowUnapprovedCover = false) { }

	// RVA: 0x44872FC Offset: 0x44872FC VA: 0x44872FC
	public static void SetupShareButton(PlatformType platformType, UIButton button, UISprite sprite, int content) { }

	// RVA: 0x4487514 Offset: 0x4487514 VA: 0x4487514
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TextureScaleType // TypeDefIndex: 24605
{

	// Fields
	public int value__; // 0x0
	public const UIUtils.TextureScaleType None = 0;
	public const UIUtils.TextureScaleType WidthFixed = 1;
	public const UIUtils.TextureScaleType HeightFixed = 2;
	public const UIUtils.TextureScaleType Fit = 3;
	public const UIUtils.TextureScaleType Auto = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SpriteScaleType // TypeDefIndex: 24606
{

	// Fields
	public int value__; // 0x0
	public const UIUtils.SpriteScaleType WidthFixed = 0;
	public const UIUtils.SpriteScaleType HeightFixed = 1;
	public const UIUtils.SpriteScaleType Fit = 2;
	public const UIUtils.SpriteScaleType BestFillBoarder = 3;
	public const UIUtils.SpriteScaleType BestFillBoarderNoSpace = 4;
	public const UIUtils.SpriteScaleType FillFitNoSpace = 5;
	public const UIUtils.SpriteScaleType ShrinkFit = 6;
	public const UIUtils.SpriteScaleType ShrinkFitNoSpace = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ResizedTexStyle // TypeDefIndex: 24607
{

	// Fields
	public int value__; // 0x0
	public const UIUtils.ResizedTexStyle Ori = 0;
	public const UIUtils.ResizedTexStyle BaseOnWidth = 1;
	public const UIUtils.ResizedTexStyle BaseOnHeight = 2;
	public const UIUtils.ResizedTexStyle Auto = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ImageType // TypeDefIndex: 24608
{

	// Fields
	public int value__; // 0x0
	public const UIUtils.ImageType Null = 0;
	public const UIUtils.ImageType Png = 1;
	public const UIUtils.ImageType Jpg = 2;
	public const UIUtils.ImageType Gif = 3;
	public const UIUtils.ImageType Bmp = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ScreenshotType // TypeDefIndex: 24609
{

	// Fields
	public int value__; // 0x0
	public const UIUtils.ScreenshotType None = 0;
	public const UIUtils.ScreenshotType PlayerProfile = 1;
	public const UIUtils.ScreenshotType GameHistory = 2;
	public const UIUtils.ScreenshotType GachaReward = 3;
	public const UIUtils.ScreenshotType GachaLuckyBag = 4;
	public const UIUtils.ScreenshotType GainItem = 5;
	public const UIUtils.ScreenshotType LeaderBoard = 6;
	public const UIUtils.ScreenshotType RankLobby = 7;
	public const UIUtils.ScreenshotType RankSeasonInfo = 8;
	public const UIUtils.ScreenshotType PreviewCG = 9;
	public const UIUtils.ScreenshotType Pet = 10;
	public const UIUtils.ScreenshotType IAPBundle = 11;
	public const UIUtils.ScreenshotType ChampionshipStats = 13;
	public const UIUtils.ScreenshotType ElitePassShare = 14;
	public const UIUtils.ScreenshotType RankComparison = 15;
	public const UIUtils.ScreenshotType MatchResult = 16;
	public const UIUtils.ScreenshotType MysteryMall = 18;
	public const UIUtils.ScreenshotType WeaponSkinMain = 19;
	public const UIUtils.ScreenshotType WeaponSkinUpgrader = 20;
	public const UIUtils.ScreenshotType Bounty = 21;
	public const UIUtils.ScreenshotType IngamePhotograph = 22;
	public const UIUtils.ScreenshotType PortraitCloseup = 23;
	public const UIUtils.ScreenshotType FriendGraph = 24;
	public const UIUtils.ScreenshotType HDYard = 25;
	public const UIUtils.ScreenshotType BR_MVP_Show = 26;
	public const UIUtils.ScreenshotType CS_MVP_Show = 27;
	public const UIUtils.ScreenshotType SplashBannerLiveTv = 28;
	public const UIUtils.ScreenshotType CupMatch = 29;
	public const UIUtils.ScreenshotType FourSymbols = 30;
	public const UIUtils.ScreenshotType MusicFestAlbumMian = 31;
	public const UIUtils.ScreenshotType MusicFestPhoto1 = 32;
	public const UIUtils.ScreenshotType OBMatchResult = 53;
	public const UIUtils.ScreenshotType WebViewCaptureScreenshot = 54;
	public const UIUtils.ScreenshotType Winterfest = 55;
	public const UIUtils.ScreenshotType SceneEdit = 56;
	public const UIUtils.ScreenshotType HurricaneB = 57;
	public const UIUtils.ScreenshotType BoybandB = 59;
	public const UIUtils.ScreenshotType BigEventTemplate = 60;
	public const UIUtils.ScreenshotType FFWS03 = 61;
	public const UIUtils.ScreenshotType FFWS03Bill = 62;
	public const UIUtils.ScreenshotType LadderMatchInfo = 63;
	public const UIUtils.ScreenshotType AvatarLink = 64;
	public const UIUtils.ScreenshotType SingersB = 65;
	public const UIUtils.ScreenshotType PotentiaB = 66;
	public const UIUtils.ScreenshotType WeaponSkinPokedex = 67;
	public const UIUtils.ScreenshotType FootballGameMatchResult = 68;
	public const UIUtils.ScreenshotType PotentiaBCompare = 69;
	public const UIUtils.ScreenshotType WinStreak = 70;
	public const UIUtils.ScreenshotType BooyahPassUnlock = 73;
	public const UIUtils.ScreenshotType PersonalProgress = 75;
	public const UIUtils.ScreenshotType NewageB = 76;
	public const UIUtils.ScreenshotType VerticalPreviewColth = 77;
	public const UIUtils.ScreenshotType VerticalPreviewCollection = 78;
	public const UIUtils.ScreenshotType SystemScreenShot = 79;
	public const UIUtils.ScreenshotType KitchenB = 82;
	public const UIUtils.ScreenshotType LadderLeaderBoardAward = 83;
	public const UIUtils.ScreenshotType LadderLeaderBoard = 84;
	public const UIUtils.ScreenshotType MatchResultWinStreak = 87;
	public const UIUtils.ScreenshotType MatchResultWinStreakSpecial = 88;
	public const UIUtils.ScreenshotType ProfileWeapon = 89;
	public const UIUtils.ScreenshotType SixthBCorePlay = 90;
	public const UIUtils.ScreenshotType MatchResultNormalPage = 91;
	public const UIUtils.ScreenshotType MatchResultDataPage = 92;
	public const UIUtils.ScreenshotType MatchResultAvatarPage = 93;
	public const UIUtils.ScreenshotType ClanWarV2RoundResult = 94;
	public const UIUtils.ScreenshotType SeasonYear = 95;
	public const UIUtils.ScreenshotType ClanWarV2Main = 96;
	public const UIUtils.ScreenshotType LeaderBoard_GuildWar_Guild = 97;
	public const UIUtils.ScreenshotType LeaderBoard_GuildWar_Individual = 98;
	public const UIUtils.ScreenshotType ClanWeekReport = 99;
	public const UIUtils.ScreenshotType ProfileOccupation = 100;
	public const UIUtils.ScreenshotType ProfileHighestTitle = 101;
	public const UIUtils.ScreenshotType GachaRewardWithLaunchTag = 102;
	public const UIUtils.ScreenshotType HippoCrisisMatchIncome = 103;
	public const UIUtils.ScreenshotType ClanWarTournament = 104;
	public const UIUtils.ScreenshotType OutGameTakePhotoLobby = 105;
	public const UIUtils.ScreenshotType GroupTakePhoto = 106;
	public const UIUtils.ScreenshotType InGameTakePhoto = 107;
	public const UIUtils.ScreenshotType OutGameTakePhotoProfile = 108;
	public const UIUtils.ScreenshotType GroupTakePhotoVertical = 109;
	public const UIUtils.ScreenshotType SeasonReplayTakePhoto = 110;
	public const UIUtils.ScreenshotType GachaRewardGachaFeature = 111;
	public const UIUtils.ScreenshotType Prime = 112;
	public const UIUtils.ScreenshotType Album = 113;
	public const UIUtils.ScreenshotType FullScreenPreview = 114;
	public const UIUtils.ScreenshotType SquadTreasureTakePhoto = 115;
	public const UIUtils.ScreenshotType Achievement = 1017;
	public const UIUtils.ScreenshotType AchievementDetail = 1018;
	public const UIUtils.ScreenshotType SeasonReplayOverview = 1019;
	public const UIUtils.ScreenshotType SeasonReplayDestinyWeapon = 1020;
	public const UIUtils.ScreenshotType SeasonReplaySocial = 1021;
	public const UIUtils.ScreenshotType SeasonReplayBattleStyle = 1022;
	public const UIUtils.ScreenshotType ClanWarEmblem = 1023;
	public const UIUtils.ScreenshotType ClanPrivilege = 1024;
	public const UIUtils.ScreenshotType AnniversaryRemind = 1025;
	public const UIUtils.ScreenshotType MatchResultCSPeak = 1026;
	public const UIUtils.ScreenshotType CsPeakWeek = 1027;
	public const UIUtils.ScreenshotType CsPeakTournamentHallOfFame = 1028;
	public const UIUtils.ScreenshotType CsPeakTournamentHallOfFameLeaderBoardExpand = 1029;
	public const UIUtils.ScreenshotType OTPSavePassword = 1099;
	public const UIUtils.ScreenshotType UGCMapShare = 1100;
	public const UIUtils.ScreenshotType HightlightPhoto = 1122;
	public const UIUtils.ScreenshotType UGCTakePhoto = 1126;
	public const UIUtils.ScreenshotType InGameVerticalTakePhoto = 1127;
	public const UIUtils.ScreenshotType SparkPetShare = 1128;
	public const UIUtils.ScreenshotType PhotoWallShare = 1129;
	public const UIUtils.ScreenshotType MysteryShopLuckyShare = 1131;
	public const UIUtils.ScreenshotType ProfileOverviewBRRank = 1132;
	public const UIUtils.ScreenshotType ProfileOverviewCSRank = 1133;
	public const UIUtils.ScreenshotType ProfileOverviewCasual = 1134;
	public const UIUtils.ScreenshotType RoomRuleShareCard = 1135;
	public const UIUtils.ScreenshotType RoomPresetShareCard = 1136;
	public const UIUtils.ScreenshotType UGCAchievementsShare = 1137;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ShareUrlType // TypeDefIndex: 24610
{

	// Fields
	public int value__; // 0x0
	public const UIUtils.ShareUrlType None = 1000;
	public const UIUtils.ShareUrlType InviteFriend = 1001;
	public const UIUtils.ShareUrlType InviteToGroup = 1002;
	public const UIUtils.ShareUrlType ActivityFriendCallback = 1003;
	public const UIUtils.ShareUrlType InviteToClan = 1005;
	public const UIUtils.ShareUrlType InviteToRoom = 1006;
	public const UIUtils.ShareUrlType SuperCarInvite = 1008;
	public const UIUtils.ShareUrlType WorkShop = 1009;
	public const UIUtils.ShareUrlType BigEventFriendCallback = 1010;
	public const UIUtils.ShareUrlType LCDP2 = 1011;
	public const UIUtils.ShareUrlType HurricaneB = 1012;
	public const UIUtils.ShareUrlType LadderMatch = 1013;
	public const UIUtils.ShareUrlType BigEventTemplate = 1014;
	public const UIUtils.ShareUrlType DigitaluniverseB = 1015;
	public const UIUtils.ShareUrlType WeaponProficiency = 1016;
	public const UIUtils.ShareUrlType SecretMessage = 1101;
	public const UIUtils.ShareUrlType ScreenShotMessageWindow = 1102;
	public const UIUtils.ShareUrlType SixthBCorePlayShare = 1103;
	public const UIUtils.ShareUrlType BigEvent = 1104;
	public const UIUtils.ShareUrlType BigEvent_Warmup = 1105;
	public const UIUtils.ShareUrlType NColor24BCollection = 1106;
	public const UIUtils.ShareUrlType EigntnBSignet = 1107;
	public const UIUtils.ShareUrlType InviteToJoinRoom = 1108;
	public const UIUtils.ShareUrlType VideoPreview = 1109;
	public const UIUtils.ShareUrlType NColor25BCollection = 1118;
	public const UIUtils.ShareUrlType NColor25BKeepsake = 1119;
	public const UIUtils.ShareUrlType NColor25BCombat = 1120;
	public const UIUtils.ShareUrlType BigEventSpecial1 = 1123;
	public const UIUtils.ShareUrlType BigEventSpecial2 = 1124;
	public const UIUtils.ShareUrlType BigEventSpecial3 = 1125;
	public const UIUtils.ShareUrlType SquadTreasure = 1201;
	public const UIUtils.ShareUrlType HUDShare = 1202;
	public const UIUtils.ShareUrlType RelayMart = 1203;
	public const UIUtils.ShareUrlType FunResult = 1204;
	public const UIUtils.ShareUrlType HonorChallengeFunResult = 1205;
	public const UIUtils.ShareUrlType NB2RESYSCollection = 1206;
	public const UIUtils.ShareUrlType NB2RESYSKeepsake = 1207;
	public const UIUtils.ShareUrlType NB2RESYSCombat = 1208;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EShareScreenType // TypeDefIndex: 24611
{

	// Fields
	public int value__; // 0x0
	public const UIUtils.EShareScreenType LandScape = 0;
	public const UIUtils.EShareScreenType Portrait = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnSavedScreenshot : MulticastDelegate // TypeDefIndex: 24612
{

	// Methods

	// RVA: 0x4488CC0 Offset: 0x4488CC0 VA: 0x4488CC0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x4488D64 Offset: 0x4488D64 VA: 0x4488D64 Slot: 13
	public virtual void Invoke(bool result, Texture2D screenshot);

	// RVA: 0x4488D78 Offset: 0x4488D78 VA: 0x4488D78 Slot: 14
	public virtual IAsyncResult BeginInvoke(bool result, Texture2D screenshot, AsyncCallback callback, object object);

	// RVA: 0x4488E38 Offset: 0x4488E38 VA: 0x4488E38 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnCreatedScreenshot : MulticastDelegate // TypeDefIndex: 24613
{

	// Methods

	// RVA: 0x4488EC8 Offset: 0x4488EC8 VA: 0x4488EC8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x4488F7C Offset: 0x4488F7C VA: 0x4488F7C Slot: 13
	public virtual void Invoke(Texture2D screenshot);

	// RVA: 0x4488F90 Offset: 0x4488F90 VA: 0x4488F90 Slot: 14
	public virtual IAsyncResult BeginInvoke(Texture2D screenshot, AsyncCallback callback, object object);

	// RVA: 0x4488FE0 Offset: 0x4488FE0 VA: 0x4488FE0 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnSavedScreenshotRT : MulticastDelegate // TypeDefIndex: 24614
{

	// Methods

	// RVA: 0x448905C Offset: 0x448905C VA: 0x448905C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x4489100 Offset: 0x4489100 VA: 0x4489100 Slot: 13
	public virtual void Invoke(bool result, Texture2D screenshot);

	// RVA: 0x4489114 Offset: 0x4489114 VA: 0x4489114 Slot: 14
	public virtual IAsyncResult BeginInvoke(bool result, Texture2D screenshot, AsyncCallback callback, object object);

	// RVA: 0x44891D4 Offset: 0x44891D4 VA: 0x44891D4 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnCreatedScreenshotRT : MulticastDelegate // TypeDefIndex: 24615
{

	// Methods

	// RVA: 0x4489264 Offset: 0x4489264 VA: 0x4489264
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x4489318 Offset: 0x4489318 VA: 0x4489318 Slot: 13
	public virtual void Invoke(Texture2D screenshot);

	// RVA: 0x448932C Offset: 0x448932C VA: 0x448932C Slot: 14
	public virtual IAsyncResult BeginInvoke(Texture2D screenshot, AsyncCallback callback, object object);

	// RVA: 0x448937C Offset: 0x448937C VA: 0x448937C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ScreenshotRenderHandler : MonoBehaviour // TypeDefIndex: 24617
{

	// Fields
	public UIUtils.ScreenshotRenderHandler.RenderedCallback OnRendered; // 0x20
	public bool AllowHDR; // 0x28

	// Methods

	// RVA: 0x4489388 Offset: 0x4489388 VA: 0x4489388
	private void OnPreCull() { }

	// RVA: 0x448951C Offset: 0x448951C VA: 0x448951C
	private void OnPostRender() { }

	// RVA: 0x44895E0 Offset: 0x44895E0 VA: 0x44895E0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class RenderedCallback : MulticastDelegate // TypeDefIndex: 24616
{

	// Methods

	// RVA: 0x4489860 Offset: 0x4489860 VA: 0x4489860
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x4489984 Offset: 0x4489984 VA: 0x4489984 Slot: 13
	public virtual void Invoke(UIUtils.ScreenshotRenderHandler handler);

	// RVA: 0x4489998 Offset: 0x4489998 VA: 0x4489998 Slot: 14
	public virtual IAsyncResult BeginInvoke(UIUtils.ScreenshotRenderHandler handler, AsyncCallback callback, object object);

	// RVA: 0x44899E8 Offset: 0x44899E8 VA: 0x44899E8 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ScreenshotRenderNewHandler : MonoBehaviour // TypeDefIndex: 24620
{

	// Fields
	public UIUtils.ScreenshotRenderNewHandler.RenderedCallback OnRendered; // 0x20
	public UIUtils.ScreenshotRenderNewHandler.UpdateCallback OnUpdate; // 0x28
	public bool AllowHDR; // 0x30
	public PostEffectManager PostEffect; // 0x38
	private Camera m_Cam; // 0x40
	public bool NeedRenderToScreen; // 0x48

	// Methods

	// RVA: 0x44899F4 Offset: 0x44899F4 VA: 0x44899F4
	private void Update() { }

	// RVA: 0x4489B24 Offset: 0x4489B24 VA: 0x4489B24
	private void OnPostRender() { }

	// RVA: 0x4489C68 Offset: 0x4489C68 VA: 0x4489C68
	public void SetTargetTexture(RenderTexture rt) { }

	// RVA: 0x4489D80 Offset: 0x4489D80 VA: 0x4489D80
	public RenderTexture GetTargetTexture() { }

	// RVA: 0x4489E8C Offset: 0x4489E8C VA: 0x4489E8C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class RenderedCallback : MulticastDelegate // TypeDefIndex: 24618
{

	// Methods

	// RVA: 0x448A10C Offset: 0x448A10C VA: 0x448A10C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x448A230 Offset: 0x448A230 VA: 0x448A230 Slot: 13
	public virtual void Invoke(UIUtils.ScreenshotRenderNewHandler handler);

	// RVA: 0x448A244 Offset: 0x448A244 VA: 0x448A244 Slot: 14
	public virtual IAsyncResult BeginInvoke(UIUtils.ScreenshotRenderNewHandler handler, AsyncCallback callback, object object);

	// RVA: 0x448A294 Offset: 0x448A294 VA: 0x448A294 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class UpdateCallback : MulticastDelegate // TypeDefIndex: 24619
{

	// Methods

	// RVA: 0x448A518 Offset: 0x448A518 VA: 0x448A518
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x448A63C Offset: 0x448A63C VA: 0x448A63C Slot: 13
	public virtual void Invoke(UIUtils.ScreenshotRenderNewHandler handler);

	// RVA: 0x448A650 Offset: 0x448A650 VA: 0x448A650 Slot: 14
	public virtual IAsyncResult BeginInvoke(UIUtils.ScreenshotRenderNewHandler handler, AsyncCallback callback, object object);

	// RVA: 0x448A6A0 Offset: 0x448A6A0 VA: 0x448A6A0 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EUpgradeGemIconState // TypeDefIndex: 24621
{

	// Fields
	public int value__; // 0x0
	public const UIUtils.EUpgradeGemIconState Empty = 0;
	public const UIUtils.EUpgradeGemIconState One = 1;
	public const UIUtils.EUpgradeGemIconState Two = 2;
	public const UIUtils.EUpgradeGemIconState Three = 3;
	public const UIUtils.EUpgradeGemIconState Full = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class SNS_Content // TypeDefIndex: 24622
{

	// Fields
	public const int TEXT = 0;
	public const int IMAGE = 1;
	public const int VIDEO = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24623
{

	// Fields
	public static readonly UIUtils.<>c <>9; // 0x0
	public static Comparison<Camera> <>9__194_1; // 0x8
	public static Comparison<RareProbability> <>9__197_0; // 0x10
	public static Comparison<ItemProbabilityInfo> <>9__198_0; // 0x18
	public static Comparison<RareProbability> <>9__198_2; // 0x20
	public static Comparison<RareProbability> <>9__199_0; // 0x28
	public static Comparison<ItemProbabilityInfo> <>9__200_0; // 0x30

	// Methods

	// RVA: 0x448A6AC Offset: 0x448A6AC VA: 0x448A6AC
	private static void .cctor() { }

	// RVA: 0x448A710 Offset: 0x448A710 VA: 0x448A710
	public void .ctor() { }

	// RVA: 0x448A718 Offset: 0x448A718 VA: 0x448A718
	internal int <RenderScreenshot>b__194_1(Camera a, Camera b) { }

	// RVA: 0x448A7B4 Offset: 0x448A7B4 VA: 0x448A7B4
	internal int <GenerateProbabilityStringOnlyQuality>b__197_0(RareProbability itemA, RareProbability itemB) { }

	// RVA: 0x448A870 Offset: 0x448A870 VA: 0x448A870
	internal int <GenerateProbabilityString>b__198_0(ItemProbabilityInfo infoA, ItemProbabilityInfo infoB) { }

	// RVA: 0x448A940 Offset: 0x448A940 VA: 0x448A940
	internal int <GenerateProbabilityString>b__198_2(RareProbability itemA, RareProbability itemB) { }

	// RVA: 0x448A9E8 Offset: 0x448A9E8 VA: 0x448A9E8
	internal int <GenerateRareTypeProbability>b__199_0(RareProbability itemA, RareProbability itemB) { }

	// RVA: 0x448AA90 Offset: 0x448AA90 VA: 0x448AA90
	internal int <GenerateItemProbability>b__200_0(ItemProbabilityInfo infoA, ItemProbabilityInfo infoB) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass138_0 // TypeDefIndex: 24624
{

	// Fields
	public int key; // 0x10
	public ResourceID InResID; // 0x14
	public UISprite InSprite; // 0x18
	public Action<UISprite> action; // 0x20

	// Methods

	// RVA: 0x448AB60 Offset: 0x448AB60 VA: 0x448AB60
	public void .ctor() { }

	// RVA: 0x448AB68 Offset: 0x448AB68 VA: 0x448AB68
	internal void <BindAtlasSpriteByResourceIDAsync>b__0(uint ticket, bool succeeded, Object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass143_0 // TypeDefIndex: 24625
{

	// Fields
	public int key; // 0x10
	public ResourceID InResID; // 0x14
	public Action<string, UIAtlas> callBack; // 0x18

	// Methods

	// RVA: 0x448AEC8 Offset: 0x448AEC8 VA: 0x448AEC8
	public void .ctor() { }

	// RVA: 0x448AED0 Offset: 0x448AED0 VA: 0x448AED0
	internal void <GetAtlasSpriteByResourceIDAsync>b__0(uint ticket, bool succeeded, Object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass156_0 // TypeDefIndex: 24626
{

	// Fields
	public UINetworkTexture cdnTex; // 0x10
	public UIUtils.TextureScaleType scaleType; // 0x18
	public Action callback; // 0x20

	// Methods

	// RVA: 0x448B1B0 Offset: 0x448B1B0 VA: 0x448B1B0
	public void .ctor() { }

	// RVA: 0x448B1B8 Offset: 0x448B1B8 VA: 0x448B1B8
	internal void <SetTextureUrl>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass158_0 // TypeDefIndex: 24627
{

	// Fields
	public UISprite sprite; // 0x10
	public UIUtils.SpriteScaleType scaleType; // 0x18
	public bool makePixelPerfect; // 0x1C
	public Action callbackLoaded; // 0x20

	// Methods

	// RVA: 0x448B2CC Offset: 0x448B2CC VA: 0x448B2CC
	public void .ctor() { }

	// RVA: 0x448B2D4 Offset: 0x448B2D4 VA: 0x448B2D4
	internal void <SetSpriteName>b__0(bool downloadSuccess) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass162_0 // TypeDefIndex: 24628
{

	// Fields
	public UISprite sprite; // 0x10
	public UIUtils.SpriteScaleType scaleType; // 0x18
	public bool makePixelPerfect; // 0x1C
	public Action loadedCallback; // 0x20

	// Methods

	// RVA: 0x448B388 Offset: 0x448B388 VA: 0x448B388
	public void .ctor() { }

	// RVA: 0x448B390 Offset: 0x448B390 VA: 0x448B390
	internal void <SetSpriteNameAsync>b__0(string spriteName, UIAtlas atlas) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass177_0 // TypeDefIndex: 24629
{

	// Fields
	public RenderTexture renderTexture; // 0x10
	public bool needRotationResultPic; // 0x18
	public string filePath; // 0x20
	public UIUtils.OnCreatedScreenshot created; // 0x28
	public UIUtils.OnSavedScreenshot saved; // 0x30

	// Methods

	// RVA: 0x448B458 Offset: 0x448B458 VA: 0x448B458
	public void .ctor() { }

	// RVA: 0x448B460 Offset: 0x448B460 VA: 0x448B460
	internal void <SaveScreenshot>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass178_0 // TypeDefIndex: 24630
{

	// Fields
	public Action done; // 0x10

	// Methods

	// RVA: 0x448B7B4 Offset: 0x448B7B4 VA: 0x448B7B4
	public void .ctor() { }

	// RVA: 0x448B7BC Offset: 0x448B7BC VA: 0x448B7BC
	internal void <RenderToRT>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass194_0 // TypeDefIndex: 24631
{

	// Fields
	public bool isIgnoreUI; // 0x10
	public bool needPostEffect; // 0x11

	// Methods

	// RVA: 0x448B7E0 Offset: 0x448B7E0 VA: 0x448B7E0
	public void .ctor() { }

	// RVA: 0x448B7E8 Offset: 0x448B7E8 VA: 0x448B7E8
	internal bool <RenderScreenshot>b__0(Camera camera) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass198_0 // TypeDefIndex: 24632
{

	// Fields
	public uint firstItemId; // 0x10

	// Methods

	// RVA: 0x448B9CC Offset: 0x448B9CC VA: 0x448B9CC
	public void .ctor() { }

	// RVA: 0x448B9D4 Offset: 0x448B9D4 VA: 0x448B9D4
	internal bool <GenerateProbabilityString>b__1(ItemProbabilityInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass200_0 // TypeDefIndex: 24633
{

	// Fields
	public uint firstItemId; // 0x10

	// Methods

	// RVA: 0x448B9F8 Offset: 0x448B9F8 VA: 0x448B9F8
	public void .ctor() { }

	// RVA: 0x448BA00 Offset: 0x448BA00 VA: 0x448BA00
	internal bool <GenerateItemProbability>b__1(ItemProbabilityInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass217_0 // TypeDefIndex: 24634
{

	// Fields
	public UISprite bluePrintIcon; // 0x10
	public bool isNeedSpecialModification; // 0x18

	// Methods

	// RVA: 0x448BA24 Offset: 0x448BA24 VA: 0x448BA24
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass217_1 // TypeDefIndex: 24635
{

	// Fields
	public UISprite sprite; // 0x10
	public UIUtils.<>c__DisplayClass217_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x448BA2C Offset: 0x448BA2C VA: 0x448BA2C
	public void .ctor() { }

	// RVA: 0x448BA34 Offset: 0x448BA34 VA: 0x448BA34
	internal void <AddIncubatorComposeIcon>b__0(bool down_success) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass217_2 // TypeDefIndex: 24636
{

	// Fields
	public UISprite sprite; // 0x10
	public UIUtils.<>c__DisplayClass217_0 CS$<>8__locals2; // 0x18

	// Methods

	// RVA: 0x448BAD0 Offset: 0x448BAD0 VA: 0x448BAD0
	public void .ctor() { }

	// RVA: 0x448BAD8 Offset: 0x448BAD8 VA: 0x448BAD8
	internal void <AddIncubatorComposeIcon>b__1(bool down_success) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass220_0 // TypeDefIndex: 24637
{

	// Fields
	public UISprite boxIcon; // 0x10
	public UISprite sprite; // 0x18
	public Vector3 pos; // 0x20
	public bool isGemOrCoin; // 0x2C

	// Methods

	// RVA: 0x448BB74 Offset: 0x448BB74 VA: 0x448BB74
	public void .ctor() { }

	// RVA: 0x448BB7C Offset: 0x448BB7C VA: 0x448BB7C
	internal void <ChangeIcon>b__0(bool downloadSuccess) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass313_0 // TypeDefIndex: 24638
{

	// Fields
	public UINetworkTexture cdnSlotIcon; // 0x10

	// Methods

	// RVA: 0x448BC34 Offset: 0x448BC34 VA: 0x448BC34
	public void .ctor() { }

	// RVA: 0x448BC3C Offset: 0x448BC3C VA: 0x448BC3C
	internal void <SetUGCMapBg>b__0() { }

	// RVA: 0x448BD20 Offset: 0x448BD20 VA: 0x448BD20
	internal void <SetUGCMapBg>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass314_0 // TypeDefIndex: 24639
{

	// Fields
	public UINetworkTexture cdnSlotIcon; // 0x10

	// Methods

	// RVA: 0x448BE04 Offset: 0x448BE04 VA: 0x448BE04
	public void .ctor() { }

	// RVA: 0x448BE0C Offset: 0x448BE0C VA: 0x448BE0C
	internal void <SetUGCMapBgEditor>b__0() { }

	// RVA: 0x448BEFC Offset: 0x448BEFC VA: 0x448BEFC
	internal void <SetUGCMapBgEditor>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass79_0 // TypeDefIndex: 24640
{

	// Fields
	public Action action; // 0x10

	// Methods

	// RVA: 0x448BFEC Offset: 0x448BFEC VA: 0x448BFEC
	public void .ctor() { }

	// RVA: 0x448BFF4 Offset: 0x448BFF4 VA: 0x448BFF4
	internal void <PlayAnimAndCallFunWhenAnimEnds>b__0() { }
}
