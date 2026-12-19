// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelRoomPreset : UIBaseModel, IUIModelDataChangeObserver // TypeDefIndex: 26977
{

	// Fields
	public const uint PropID_PresetListChanged = 2;
	public const uint PropID_PresetSaveSuccess = 4;
	public const uint PropID_PresetSaveFail = 8;
	public const uint PropID_PresetDeleteSuccess = 16;
	public const uint PropID_PresetDeleteFail = 32;
	public const uint PropID_PresetDownloadSuccess = 64;
	public const uint PropID_PresetDownloadFail = 128;
	public const uint PropID_FriendUsageUpdated = 256;
	public const uint PropID_RecommendTagsChanged = 512;
	public const int DefaultPresetLimit = 4;
	public const int DefaultPresetNameMaxChars = 8;
	public const int DefaultTagLimit = 3;
	public const int DefaultTagMaxChars = 8;
	public const int DefaultFriendDisplayCount = 20;
	public const string PresetNameEmptyKey = "T_56_D_CUSTOMROOM_CREATE17";
	public const string PresetInUseKey = "T_56_D_CUSTOMROOM_CREATE13";
	private readonly List<RoomPresetRecord> m_CustomPresets; // 0x20
	private readonly List<RoomRecommendTagDesc> m_RecommendTags; // 0x28
	private readonly Dictionary<ulong, RoomPresetRecord> m_CustomPresetMap; // 0x30
	private bool m_IsDownloaded; // 0x38
	private bool m_RefreshAfterDownload; // 0x39
	private readonly Dictionary<ERoom.SwitchFunc, int> m_RoomSwitchValues; // 0x40
	private ulong m_SavedRoomId; // 0x48
	private ulong m_SavedRoomPresetId; // 0x50
	private RoomPresetRecord m_SavedRoomContent; // 0x58
	private readonly Dictionary<uint, RoomPresetFriendUsageInfo> m_FriendUsageMap; // 0x60
	private readonly WaitingResponseHandler m_WaitingHandler; // 0x68
	private readonly RoomPresetEditSession m_EditSession; // 0x70
	private const float PresetRequestTimeout = 20;
	private uint m_RequestGeneration; // 0x78
	private Action m_CancelPresetSave; // 0x80
	private UIModelCheckNameValid m_ModelCheckNameValid; // 0x88
	private Action<bool> m_OnTextChecked; // 0x90

	// Properties
	public bool IsDownloaded { get; }
	public IList<RoomPresetRecord> CustomPresets { get; }
	public IList<RoomRecommendTagDesc> RecommendTags { get; }
	public RoomPresetEditSession EditSession { get; }
	public int PresetLimit { get; }
	public int PresetNameMaxChars { get; }
	public int TagLimit { get; }
	public int TagMaxChars { get; }
	public int FriendDisplayCount { get; }

	// Methods

	// RVA: 0x4CC81A4 Offset: 0x4CC81A4 VA: 0x4CC81A4
	public bool get_IsDownloaded() { }

	// RVA: 0x4CC81FC Offset: 0x4CC81FC VA: 0x4CC81FC
	public IList<RoomPresetRecord> get_CustomPresets() { }

	// RVA: 0x4CC8254 Offset: 0x4CC8254 VA: 0x4CC8254
	public IList<RoomRecommendTagDesc> get_RecommendTags() { }

	// RVA: 0x4CC82AC Offset: 0x4CC82AC VA: 0x4CC82AC
	public RoomPresetEditSession get_EditSession() { }

	// RVA: 0x4CC830C Offset: 0x4CC830C VA: 0x4CC830C
	public int get_PresetLimit() { }

	// RVA: 0x4CC8438 Offset: 0x4CC8438 VA: 0x4CC8438
	public int get_PresetNameMaxChars() { }

	// RVA: 0x4CC8498 Offset: 0x4CC8498 VA: 0x4CC8498
	public int get_TagLimit() { }

	// RVA: 0x4CC84F8 Offset: 0x4CC84F8 VA: 0x4CC84F8
	public int get_TagMaxChars() { }

	// RVA: 0x4CC8558 Offset: 0x4CC8558 VA: 0x4CC8558
	public int get_FriendDisplayCount() { }

	// RVA: 0x4CC836C Offset: 0x4CC836C VA: 0x4CC836C
	private int GetRoomSwitchValue(ERoom.SwitchFunc id, int defaultValue) { }

	// RVA: 0x4CC85B8 Offset: 0x4CC85B8 VA: 0x4CC85B8
	public int GetSettingTypeSortOrder(UIModelCustomRoom.ERoomSettingType type) { }

	// RVA: 0x4CC86A0 Offset: 0x4CC86A0 VA: 0x4CC86A0
	public int CompareSettingTypes(UIModelCustomRoom.ERoomSettingType left, UIModelCustomRoom.ERoomSettingType right) { }

	// RVA: 0x4CC87B8 Offset: 0x4CC87B8 VA: 0x4CC87B8
	public static Color GetTagColor(ERoomPresetTagColor color) { }

	// RVA: 0x4CC8874 Offset: 0x4CC8874 VA: 0x4CC8874
	public int GetCustomPresetCount(uint gameMode) { }

	// RVA: 0x4CC8964 Offset: 0x4CC8964 VA: 0x4CC8964
	public bool IsAtLimit(uint gameMode) { }

	// RVA: 0x4CC8A28 Offset: 0x4CC8A28 VA: 0x4CC8A28 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4CC8A88 Offset: 0x4CC8A88 VA: 0x4CC8A88 Slot: 4
	public override void Init() { }

	// RVA: 0x4CC8B64 Offset: 0x4CC8B64 VA: 0x4CC8B64 Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x4CC8BEC Offset: 0x4CC8BEC VA: 0x4CC8BEC Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4CC8DC4 Offset: 0x4CC8DC4 VA: 0x4CC8DC4
	public void UpdateRecommendTags(IList<RoomRecommendTagDesc> tags) { }

	// RVA: -1 Offset: -1
	private void SendPresetRequest<T>(string cmd, object requestData, Action<HttpErrorCode, object> onFinished, Action onFailure) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79E086C Offset: 0x79E086C VA: 0x79E086C
	|-UIModelRoomPreset.SendPresetRequest<object>
	|
	|-RVA: 0x79E0DCC Offset: 0x79E0DCC VA: 0x79E0DCC
	|-UIModelRoomPreset.SendPresetRequest<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x4CC8EE0 Offset: 0x4CC8EE0 VA: 0x4CC8EE0
	public void RequestDownloadPresets(bool refreshAfterPending = false) { }

	// RVA: 0x4CC9154 Offset: 0x4CC9154 VA: 0x4CC9154
	private void ProcessDownloadResult(CSGetRoomPresetSettingsRes data) { }

	// RVA: 0x4CC9B9C Offset: 0x4CC9B9C VA: 0x4CC9B9C
	private RoomPresetRecord ConvertFromProto(RoomPresetSetting setting) { }

	// RVA: 0x4CCA280 Offset: 0x4CCA280 VA: 0x4CCA280
	public uint FindFreeSlot(uint gameMode) { }

	// RVA: 0x4CCA428 Offset: 0x4CCA428 VA: 0x4CCA428
	public void RequestSavePreset(bool isCreate, RoomPresetEditSession session, Action<RoomPresetRecord> callback) { }

	// RVA: 0x4CCA770 Offset: 0x4CCA770 VA: 0x4CCA770
	private void SavePreset(bool isCreate, RoomPresetEditSession session, Action<RoomPresetRecord> callback) { }

	// RVA: 0x4CCB984 Offset: 0x4CCB984 VA: 0x4CCB984
	private void CheckPresetTextDirtyWord(RoomPresetEditSession submitted, int index, Action<bool> callback) { }

	// RVA: 0x4CCBB74 Offset: 0x4CCBB74 VA: 0x4CCBB74
	public void CheckTextDirtyWord(string content, Action<bool> callback) { }

	// RVA: 0x4CCBC3C Offset: 0x4CCBC3C VA: 0x4CCBC3C Slot: 14
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4CCBE18 Offset: 0x4CCBE18 VA: 0x4CCBE18 Slot: 15
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4CCBE8C Offset: 0x4CCBE8C VA: 0x4CCBE8C
	public bool IsPresetUsedByCurrentRoom(ulong presetId) { }

	// RVA: 0x4CCBF80 Offset: 0x4CCBF80 VA: 0x4CCBF80
	public void RequestDeletePreset(ulong presetId, Action<bool> callback) { }

	// RVA: 0x4CCC390 Offset: 0x4CCC390 VA: 0x4CCC390
	public void MarkRoomPresetSaved(ulong roomId, RoomPresetRecord content, ulong savedPresetId) { }

	// RVA: 0x4CCC438 Offset: 0x4CCC438 VA: 0x4CCC438
	public bool HasSavedRoomPreset(ulong roomId, RoomPresetRecord content) { }

	// RVA: 0x4CCA0F0 Offset: 0x4CCA0F0 VA: 0x4CCA0F0
	public RoomPresetRecord GetPresetById(ulong presetId) { }

	// RVA: 0x4CCC4E8 Offset: 0x4CCC4E8 VA: 0x4CCC4E8
	public RoomPresetFriendUsageInfo GetFriendUsage(uint systemPresetId) { }

	// RVA: 0x4CCAE48 Offset: 0x4CCAE48 VA: 0x4CCAE48
	public string ValidatePresetName(string name, ulong excludePresetId, uint gameMode) { }

	// RVA: 0x4CCB404 Offset: 0x4CCB404 VA: 0x4CCB404
	public string ValidateTags(IList<RoomPresetTag> tags) { }

	// RVA: 0x4CCC628 Offset: 0x4CCC628 VA: 0x4CCC628
	public string GenerateDefaultName(string baseName, uint gameMode) { }

	// RVA: 0x4CCAD8C Offset: 0x4CCAD8C VA: 0x4CCAD8C
	public static string NormalizeText(string text) { }

	// RVA: 0x4CCC5AC Offset: 0x4CCC5AC VA: 0x4CCC5AC
	public static int GetCharacterCount(string text) { }

	// RVA: 0x4CCCC4C Offset: 0x4CCCC4C VA: 0x4CCCC4C
	public void .ctor() { }

	// RVA: 0x4CCCE90 Offset: 0x4CCCE90 VA: 0x4CCCE90
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4CCCE98 Offset: 0x4CCCE98 VA: 0x4CCCE98
	public void <>iFixBaseProxy_OnCleanup() { }

	// RVA: 0x4CCCEA0 Offset: 0x4CCCEA0 VA: 0x4CCCEA0
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26969
{

	// Fields
	public static readonly UIModelRoomPreset.<>c <>9; // 0x0
	public static Comparison<RoomPresetRecord> <>9__64_0; // 0x8

	// Methods

	// RVA: 0x4CCCEA8 Offset: 0x4CCCEA8 VA: 0x4CCCEA8
	private static void .cctor() { }

	// RVA: 0x4CCCF0C Offset: 0x4CCCF0C VA: 0x4CCCF0C
	public void .ctor() { }

	// RVA: 0x4CCCF14 Offset: 0x4CCCF14 VA: 0x4CCCF14
	internal int <ProcessDownloadResult>b__64_0(RoomPresetRecord left, RoomPresetRecord right) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass62_0<T> // TypeDefIndex: 26970
{

	// Fields
	public bool completed; // 0x0
	public uint timeoutId; // 0x0
	public uint generation; // 0x0
	public UIModelRoomPreset <>4__this; // 0x0
	public Action<HttpErrorCode, object> onFinished; // 0x0
	public string cmd; // 0x0
	public Action onFailure; // 0x0
	public HttpRequest request; // 0x0
	public Action<HttpErrorCode, object> finish; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B37F9C Offset: 0x7B37F9C VA: 0x7B37F9C
	|-UIModelRoomPreset.<>c__DisplayClass62_0<object>..ctor
	|
	|-RVA: 0x7B38410 Offset: 0x7B38410 VA: 0x7B38410
	|-UIModelRoomPreset.<>c__DisplayClass62_0<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void <SendPresetRequest>b__0(HttpErrorCode errorCode, object response) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B37FA4 Offset: 0x7B37FA4 VA: 0x7B37FA4
	|-UIModelRoomPreset.<>c__DisplayClass62_0<object>.<SendPresetRequest>b__0
	|
	|-RVA: 0x7B38418 Offset: 0x7B38418 VA: 0x7B38418
	|-UIModelRoomPreset.<>c__DisplayClass62_0<__Il2CppFullySharedGenericType>.<SendPresetRequest>b__0
	*/

	// RVA: -1 Offset: -1
	internal void <SendPresetRequest>b__1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B3819C Offset: 0x7B3819C VA: 0x7B3819C
	|-UIModelRoomPreset.<>c__DisplayClass62_0<object>.<SendPresetRequest>b__1
	|
	|-RVA: 0x7B38610 Offset: 0x7B38610 VA: 0x7B38610
	|-UIModelRoomPreset.<>c__DisplayClass62_0<__Il2CppFullySharedGenericType>.<SendPresetRequest>b__1
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass63_0 // TypeDefIndex: 26971
{

	// Fields
	public UIModelRoomPreset <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4CC914C Offset: 0x4CC914C VA: 0x4CC914C
	public void .ctor() { }

	// RVA: 0x4CCCF6C Offset: 0x4CCCF6C VA: 0x4CCCF6C
	internal void <RequestDownloadPresets>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4CCD0E4 Offset: 0x4CCD0E4 VA: 0x4CCD0E4
	internal void <RequestDownloadPresets>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass67_0 // TypeDefIndex: 26972
{

	// Fields
	public bool completed; // 0x10
	public UIModelRoomPreset <>4__this; // 0x18
	public string cmd; // 0x20
	public Action<RoomPresetRecord> callback; // 0x28
	public Action<RoomPresetRecord> finish; // 0x30

	// Methods

	// RVA: 0x4CCA768 Offset: 0x4CCA768 VA: 0x4CCA768
	public void .ctor() { }

	// RVA: 0x4CCD19C Offset: 0x4CCD19C VA: 0x4CCD19C
	internal void <RequestSavePreset>b__0(RoomPresetRecord saved) { }

	// RVA: 0x4CCD224 Offset: 0x4CCD224 VA: 0x4CCD224
	internal void <RequestSavePreset>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass68_0 // TypeDefIndex: 26973
{

	// Fields
	public Action<RoomPresetRecord> callback; // 0x10
	public RoomPresetEditSession submitted; // 0x18
	public UIModelRoomPreset <>4__this; // 0x20
	public Action <>9__2; // 0x28

	// Methods

	// RVA: 0x4CCAD84 Offset: 0x4CCAD84 VA: 0x4CCAD84
	public void .ctor() { }

	// RVA: 0x4CCD24C Offset: 0x4CCD24C VA: 0x4CCD24C
	internal void <SavePreset>b__0(bool valid) { }

	// RVA: 0x4CCD830 Offset: 0x4CCD830 VA: 0x4CCD830
	internal void <SavePreset>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass68_1 // TypeDefIndex: 26974
{

	// Fields
	public RoomPresetSetting setting; // 0x10
	public UIModelRoomPreset.<>c__DisplayClass68_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x4CCD828 Offset: 0x4CCD828 VA: 0x4CCD828
	public void .ctor() { }

	// RVA: 0x4CCD858 Offset: 0x4CCD858 VA: 0x4CCD858
	internal void <SavePreset>b__1(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass69_0 // TypeDefIndex: 26975
{

	// Fields
	public UIModelRoomPreset <>4__this; // 0x10
	public RoomPresetEditSession submitted; // 0x18
	public int index; // 0x20
	public Action<bool> callback; // 0x28

	// Methods

	// RVA: 0x4CCBB6C Offset: 0x4CCBB6C VA: 0x4CCBB6C
	public void .ctor() { }

	// RVA: 0x4CCDDB4 Offset: 0x4CCDDB4 VA: 0x4CCDDB4
	internal void <CheckPresetTextDirtyWord>b__0(bool valid) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass74_0 // TypeDefIndex: 26976
{

	// Fields
	public UIModelRoomPreset <>4__this; // 0x10
	public string cmd; // 0x18
	public Action<bool> callback; // 0x20
	public ulong presetId; // 0x28

	// Methods

	// RVA: 0x4CCC388 Offset: 0x4CCC388 VA: 0x4CCC388
	public void .ctor() { }

	// RVA: 0x4CCDE08 Offset: 0x4CCDE08 VA: 0x4CCDE08
	internal void <RequestDeletePreset>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4CCDFEC Offset: 0x4CCDFEC VA: 0x4CCDFEC
	internal void <RequestDeletePreset>b__1() { }
}
