// Dll : Assembly-CSharp.dll
// Namespace: 
public class ReplayKitManager : SingletonModule<ReplayKitManager> // TypeDefIndex: 454
{

	// Fields
	private ReplayKitManager.DeviceQuailty mDeviceQuailty; // 0x14
	private ReplayKitManager.MatchResultEM mMatchResult; // 0x18
	private string mStrMatchTarget; // 0x20
	private bool isFuzzyMatching; // 0x28
	private const int MATCH_VERSION = 1;
	private const string REPLAYKIT_MATCH_VERSION_KEY = "REPLAYKIT_MATCH_VERSION_KEY";
	private const string strEnableInGameReplayKitKey = "FF_EnableInGameReplayKit";
	private const string strEnableLobbyReplayKitKey = "FF_EnableLobbyReplayKit";
	private List<ReplayKitVideoInfo> mlistVideoInfos; // 0x30
	private ReplayKitVideoInfo mCurrentVideoInfo; // 0x38
	private ReplaykitMainController replaykitController; // 0x40
	private List<ReplayKitVideoInfo> mlistWaitThumbnails; // 0x48
	private List<ReplayKitVideoInfo> mlistWaitVideoInfos; // 0x50
	private uint delayGetThumbnailKey; // 0x58
	private uint delayGetVideoInfolKey; // 0x5C
	private uint m_RestoreReplaykitCtrlWhenIdleKey; // 0x60
	private bool m_ClearIdleCurrentVideoBeforeRestoreReplaykitCtrl; // 0x64
	private int mRecordDuration; // 0x68
	private bool mIsRecordReplayPreview; // 0x6C
	private ulong m_PendingSavedHighlightMatchId; // 0x70
	public const string REPLAYKIT_STOP = "T_39_ZP_SC_STOP";
	public const string REPLAYKIT_SAVE = "T_39_ZP_SC_SAVE";
	public const string REPLAYKIT_VIDEO_NAME_DEFAULT = "T_39_ZP_SC_NAME";
	public const string REPLAYKIT_VIDEO_NAME_LOBBY = "T_39_ZP_SC_LOBBY";
	public const string REPLAYKIT_VIDEO_DELETE_FAIL = "T_39_ZP_SC_DELETE_FAIL";
	public const string REPLAYKIT_VIDEO_DELETE_SUCCESS = "T_39_ZP_SC_DELETE_SUCCESS";
	public const string REPLAYKIT_THUMBNAIL_FAIL = "T_39_ZP_SC_BITMAP";
	public const string PROFILE_REPLAY_BIG_TAB = "T_50_L_PROFILETABNAME_ALBUM";
	public const string PROFILE_REPLAY_SUB_TAB = "T_39_ZP_SC_SUB_TAB";
	public const string REPLAYKIT_GOTO_VIDEO_LIMIT = "T_39_ZP_SC_LIMIT";
	public const string REPLAYKIT_PREVIEW_FAIL = "T_39_ZP_SC_PREVIEW";
	public const string REPLAYKIT_RECORD_MEMORY_LIMIT = "T_39_ZP_SC_MEMORY";
	public const string REPLAYKIT_SETTING_SWITCH_TITLE = "T_39_ZP_SC_SET_TITLE";
	public const string REPLAYKIT_SETTING_INGAME = "T_39_ZP_SC_SET_INGAME";
	public const string REPLAYKIT_SETTING_LOBBY = "T_39_ZP_SC_SET_LOBBY";
	public const string REPLAYKIT_SETTING_VIDEO_QUALITY = "T_39_ZP_SC_SET_QUALITY";
	public const string REPLAYKIT_SETTING_VIDEO_HIGH = "T_39_ZP_SC_SET_HIGH";
	public const string REPLAYKIT_SETTING_VIDEO_MIDDLE = "T_39_ZP_SC_SET_MIDDLE";
	public const string REPLAYKIT_SETTING_VIDEO_LOW = "T_39_ZP_SC_SET_LOW";
	public const string REPLAYKIT_SETTING_VIDEO_QUALITY2 = "T_39_ZP_SC_SET_QUALITY2";
	public const string REPLAYKIT_TIPS = "T_39_ZP_SC_TIPS";
	public const string REPLAYKIT_SETTING_MICROPHONE = "T_39_ZP_SC_SET_MIC";
	public const string REPLAYKIT_SETTING_MICROPHONE2 = "T_39_ZP_SC_SET_MIC2";
	public const string REPLAYKIT_SETTING_REPLAY = "T_39_ZP_SC_SET_REPLAY";
	public const string REPLAYKIT_SETTING_REPLAY2 = "T_39_ZP_SC_SET_REPLAY2";
	public const string REPLAYKIT_DELETE_TITLE = "T_39_ZP_SC_DEL_TITLE";
	public const string REPLAYKIT_DELETE_CONTENT = "T_39_ZP_SC_DEL_CONTENT";
	public const string REPLAYKIT_SAVEING_TIPS = "T_39_ZP_SC_SAVEING_TIPS";
	public const string REPLAYKIT_VIDEO_NAME_REPLAY = "T_40_ZP_SC_REPLAY";
	public const string REPLAYKIT_VIDEO_NAME_HIGHLIGHT = "T_40_ZP_SC_HIGHLIGHT";
	public const string REPLAYKIT_SETTING_HIGHLIGHTRECORD = "T_49_ZYC_SET_TITLE";
	public const string REPLAYKIT_START = "StartBtn";
	public const string REPLAYKIT_OVER = "OverBtn";
	public const string REPLAYKIT_VIDEO = "VideoBtn";
	private static ReplayKitDelegates.OnRecordingPreviewAvailable m_onRecordingPreviewAvailable; // 0x0
	[CompilerGenerated]
	private static ReplayKitDelegates.InitialiseCallback DidInitialise; // 0x8
	[CompilerGenerated]
	private static ReplayKitDelegates.OnRecordActionCallback DidStartRecordAction; // 0x10
	[CompilerGenerated]
	private static ReplayKitDelegates.OnRecordActionCallback DidRecordAvailableAction; // 0x18
	[CompilerGenerated]
	private static ReplayKitDelegates.OnRecordActionCallback DidStopRecordAction; // 0x20
	[CompilerGenerated]
	private static ReplayKitDelegates.OnRecordActionCallback DidSaveRecordAction; // 0x28
	private static readonly string DATA_PATH; // 0x30
	private static float replaykit_point; // 0x38
	public static ReplayKitManager.RecordStopStateEm SaveState; // 0x3C
	[CompilerGenerated]
	private static bool <sUsesMicrophone>k__BackingField; // 0x40
	private static string strAudioPath; // 0x48
	private static string strRecordTime; // 0x50

	// Properties
	public static bool EnableInGameReplayKit { get; set; }
	public static bool EnableLobbyReplayKit { get; set; }
	public static ReplayKitRecordingState recordingState { get; }
	public static int ReplayKitDuration { get; }
	public static bool sUsesMicrophone { get; set; }

	// Methods

	// RVA: 0x3532D84 Offset: 0x3532D84 VA: 0x3532D84
	public string GetMatchResult() { }

	// RVA: 0x35331E8 Offset: 0x35331E8 VA: 0x35331E8
	public ReplayKitManager.DeviceQuailty GetDeviceMatchQuailty() { }

	// RVA: 0x3533068 Offset: 0x3533068 VA: 0x3533068
	public void AdapterMobile() { }

	// RVA: 0x35335D0 Offset: 0x35335D0 VA: 0x35335D0
	public ReplayKitManager.DeviceQuailty GetAndroidQuality4DeviceName(string strDevice, string cpuName, string gpuName) { }

	// RVA: 0x35331F0 Offset: 0x35331F0 VA: 0x35331F0
	private string GetRealDevice(string strDevice) { }

	// RVA: 0x35340A4 Offset: 0x35340A4 VA: 0x35340A4
	private ReplayKitManager.DeviceQuailty GetAndroidQuality4Memory(string strDevice, string strCpuName, string strGpuName) { }

	// RVA: 0x3533764 Offset: 0x3533764 VA: 0x3533764
	private ReplayKitManager.DeviceQuailty AdapterAndroidDevice(string strDevice, string strCpuName, string strGpuName, List<CPUInfo> cpu_list, List<GPUInfo> gpu_list) { }

	// RVA: 0x3533438 Offset: 0x3533438 VA: 0x3533438
	private ReplayKitManager.DeviceQuailty GetIOSQuality4DeviceName(string strDevice, string strCpuName, string strGpuName) { }

	// RVA: 0x3534658 Offset: 0x3534658 VA: 0x3534658
	private ReplayKitManager.DeviceQuailty GetIOSQuality4Memory(bool bIphone, string strDevice, string strCpuName, string strGpuName) { }

	// RVA: 0x35344B4 Offset: 0x35344B4 VA: 0x35344B4
	public bool ReadIPhoneLevel(string strDevice, out int level_1, out int level_2) { }

	// RVA: 0x3534860 Offset: 0x3534860 VA: 0x3534860
	public static bool IsNumeric(char ch) { }

	// RVA: 0x3534870 Offset: 0x3534870 VA: 0x3534870
	public static string GetNumeric(string serial) { }

	// RVA: 0x3534238 Offset: 0x3534238 VA: 0x3534238
	private void SendReplaykitMatchLog(string device_name, string cpu, string gpu, int match_mode, int match_quality, string match_value) { }

	// RVA: 0x35349E0 Offset: 0x35349E0 VA: 0x35349E0
	public static bool get_EnableInGameReplayKit() { }

	// RVA: 0x3534A60 Offset: 0x3534A60 VA: 0x3534A60
	public static void set_EnableInGameReplayKit(bool value) { }

	// RVA: 0x3534AE4 Offset: 0x3534AE4 VA: 0x3534AE4
	public static bool get_EnableLobbyReplayKit() { }

	// RVA: 0x3534B64 Offset: 0x3534B64 VA: 0x3534B64
	public static void set_EnableLobbyReplayKit(bool value) { }

	// RVA: 0x3534BE8 Offset: 0x3534BE8 VA: 0x3534BE8 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x35356B4 Offset: 0x35356B4 VA: 0x35356B4 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x35357FC Offset: 0x35357FC VA: 0x35357FC
	public List<ReplayKitVideoInfo> GetReplayKitVideos() { }

	// RVA: 0x3534E9C Offset: 0x3534E9C VA: 0x3534E9C
	private void CheckAndCreateDirectory() { }

	// RVA: 0x3535370 Offset: 0x3535370 VA: 0x3535370
	private void ReadReplayVideoInfo() { }

	// RVA: 0x3535FD8 Offset: 0x3535FD8 VA: 0x3535FD8
	private void DeleteFile(string filePath) { }

	// RVA: 0x3536104 Offset: 0x3536104 VA: 0x3536104
	public void OpenRecordUIController() { }

	// RVA: 0x3536D34 Offset: 0x3536D34 VA: 0x3536D34
	public void OnUnInitGame() { }

	// RVA: 0x3536E84 Offset: 0x3536E84 VA: 0x3536E84
	public bool IsExistReplaykitCtrl() { }

	// RVA: 0x3536EF0 Offset: 0x3536EF0 VA: 0x3536EF0
	public bool IsReplaykitCtrlShowHideVisible() { }

	// RVA: 0x3536FB8 Offset: 0x3536FB8 VA: 0x3536FB8
	public bool TryClearIdleCurrentVideo() { }

	// RVA: 0x353723C Offset: 0x353723C VA: 0x353723C
	public void RestoreReplaykitCtrlWhenIdle(bool clearIdleCurrentVideo = false) { }

	// RVA: 0x353757C Offset: 0x353757C VA: 0x353757C
	private void TryRestoreReplaykitCtrlWhenIdle() { }

	// RVA: 0x3537424 Offset: 0x3537424 VA: 0x3537424
	private void RestoreReplaykitCtrlIfIdle() { }

	// RVA: 0x3537690 Offset: 0x3537690 VA: 0x3537690
	private void CancelRestoreReplaykitCtrlWhenIdle() { }

	// RVA: 0x3537828 Offset: 0x3537828 VA: 0x3537828
	public void CloseReplaykitCtrl() { }

	// RVA: 0x3537710 Offset: 0x3537710 VA: 0x3537710
	public void ShowHideReplaykitCtrl(bool show) { }

	// RVA: 0x35378E0 Offset: 0x35378E0 VA: 0x35378E0
	public bool isSupportReplayKit() { }

	// RVA: 0x3536950 Offset: 0x3536950 VA: 0x3536950
	public bool isSupportReplayKit(bool inGame) { }

	// RVA: 0x3537C08 Offset: 0x3537C08 VA: 0x3537C08
	public void ModifyReplayKitEnable(bool result, bool ingame, bool bsend = true) { }

	// RVA: 0x3538274 Offset: 0x3538274 VA: 0x3538274
	public long GetVideoMemory() { }

	// RVA: 0x35383D0 Offset: 0x35383D0 VA: 0x35383D0
	public float GetFreeStorage() { }

	// RVA: 0x3536798 Offset: 0x3536798 VA: 0x3536798
	private bool IsGameVaild(out bool inGame) { }

	// RVA: 0x353843C Offset: 0x353843C VA: 0x353843C
	public bool IsRecordEnabled(bool isSkipSettingCheck = false, bool isSkipGameValidCheck = false) { }

	// RVA: 0x35386A8 Offset: 0x35386A8 VA: 0x35386A8
	public bool StartRecord(bool isSingleHighlight = false, bool isSkipSettingCheck = false, bool isSkipGameValidCheck = false) { }

	// RVA: 0x3539628 Offset: 0x3539628 VA: 0x3539628
	public void StopRecord(ReplayKitManager.RecordStopStateEm result = 2) { }

	// RVA: 0x353983C Offset: 0x353983C VA: 0x353983C
	public void SaveRecord(ulong savedHighlightMatchId = 0) { }

	// RVA: 0x3539E6C Offset: 0x3539E6C VA: 0x3539E6C
	public void EndRecord() { }

	// RVA: 0x3539EE4 Offset: 0x3539EE4 VA: 0x3539EE4
	public void ModifyRecordingVideoPath(string filePath) { }

	// RVA: 0x353A0B0 Offset: 0x353A0B0 VA: 0x353A0B0
	public bool StopingRecordFinish(bool result, string message, out string filePath) { }

	// RVA: 0x353A41C Offset: 0x353A41C VA: 0x353A41C
	public void SaveingRecordFinish(bool result, string filePath) { }

	// RVA: 0x3535ECC Offset: 0x3535ECC VA: 0x3535ECC
	public void DeleteUnSaveVideo(ReplayKitVideoInfo info) { }

	// RVA: 0x3536CDC Offset: 0x3536CDC VA: 0x3536CDC
	public void DeleteCurrentVideo() { }

	// RVA: 0x353AE04 Offset: 0x353AE04 VA: 0x353AE04
	public void DeleteVideo(ReplayKitVideoInfo info, bool isRecordReplayPreview = false) { }

	// RVA: 0x353B00C Offset: 0x353B00C VA: 0x353B00C
	private void OnVideoDeleteCallback(bool result, string message) { }

	// RVA: 0x35356E0 Offset: 0x35356E0 VA: 0x35356E0
	public void ClearWaitCallback() { }

	// RVA: 0x353B3C8 Offset: 0x353B3C8 VA: 0x353B3C8
	public void GetVideoThumbnail(ReplayKitVideoInfo info) { }

	// RVA: 0x353B760 Offset: 0x353B760 VA: 0x353B760
	private void OnThumbnailCallback(string input, string output) { }

	// RVA: 0x353BC54 Offset: 0x353BC54 VA: 0x353BC54
	public void GetVideoInfo(ReplayKitVideoInfo info) { }

	// RVA: 0x353BF04 Offset: 0x353BF04 VA: 0x353BF04
	private void OnVideoInfoCallback(string path, string size, string duration) { }

	// RVA: 0x353C2D4 Offset: 0x353C2D4 VA: 0x353C2D4
	public int SortVideoInfo(ReplayKitVideoInfo left, ReplayKitVideoInfo right) { }

	// RVA: 0x353C2FC Offset: 0x353C2FC VA: 0x353C2FC
	public void SetEnableReplaykitMicrophone(bool result) { }

	// RVA: 0x353C300 Offset: 0x353C300 VA: 0x353C300
	public void CheckVideoPermission(Action<bool> callback) { }

	[CompilerGenerated]
	// RVA: 0x353C414 Offset: 0x353C414 VA: 0x353C414
	public static void add_DidInitialise(ReplayKitDelegates.InitialiseCallback value) { }

	[CompilerGenerated]
	// RVA: 0x353C504 Offset: 0x353C504 VA: 0x353C504
	public static void remove_DidInitialise(ReplayKitDelegates.InitialiseCallback value) { }

	[CompilerGenerated]
	// RVA: 0x353C5F4 Offset: 0x353C5F4 VA: 0x353C5F4
	public static void add_DidStartRecordAction(ReplayKitDelegates.OnRecordActionCallback value) { }

	[CompilerGenerated]
	// RVA: 0x353C6E4 Offset: 0x353C6E4 VA: 0x353C6E4
	public static void remove_DidStartRecordAction(ReplayKitDelegates.OnRecordActionCallback value) { }

	[CompilerGenerated]
	// RVA: 0x353C7D4 Offset: 0x353C7D4 VA: 0x353C7D4
	public static void add_DidRecordAvailableAction(ReplayKitDelegates.OnRecordActionCallback value) { }

	[CompilerGenerated]
	// RVA: 0x353C8C4 Offset: 0x353C8C4 VA: 0x353C8C4
	public static void remove_DidRecordAvailableAction(ReplayKitDelegates.OnRecordActionCallback value) { }

	[CompilerGenerated]
	// RVA: 0x353C9B4 Offset: 0x353C9B4 VA: 0x353C9B4
	public static void add_DidStopRecordAction(ReplayKitDelegates.OnRecordActionCallback value) { }

	[CompilerGenerated]
	// RVA: 0x353CAA4 Offset: 0x353CAA4 VA: 0x353CAA4
	public static void remove_DidStopRecordAction(ReplayKitDelegates.OnRecordActionCallback value) { }

	[CompilerGenerated]
	// RVA: 0x353CB94 Offset: 0x353CB94 VA: 0x353CB94
	public static void add_DidSaveRecordAction(ReplayKitDelegates.OnRecordActionCallback value) { }

	[CompilerGenerated]
	// RVA: 0x353CC84 Offset: 0x353CC84 VA: 0x353CC84
	public static void remove_DidSaveRecordAction(ReplayKitDelegates.OnRecordActionCallback value) { }

	// RVA: 0x3535B84 Offset: 0x3535B84 VA: 0x3535B84
	private static string GetReplaykitDirectory() { }

	// RVA: 0x3535C2C Offset: 0x3535C2C VA: 0x3535C2C
	public static string GetVideoDirectory() { }

	// RVA: 0x3535D0C Offset: 0x3535D0C VA: 0x3535D0C
	private static string GetFileDirectory() { }

	// RVA: 0x3535DEC Offset: 0x3535DEC VA: 0x3535DEC
	private static string GetBitmapDirectory() { }

	// RVA: 0x353CD74 Offset: 0x353CD74 VA: 0x353CD74
	public static string GetPath(string fileName) { }

	// RVA: 0x35390D8 Offset: 0x35390D8 VA: 0x35390D8
	public static string GetVideoPath(string time, string suffix = "", string format = ".mp4") { }

	// RVA: 0x3539220 Offset: 0x3539220 VA: 0x3539220
	public static string GetAudioPath(string time, string suffix = "", string format = ".aac") { }

	// RVA: 0x3536700 Offset: 0x3536700 VA: 0x3536700
	public static ReplayKitRecordingState get_recordingState() { }

	// RVA: 0x353975C Offset: 0x353975C VA: 0x353975C
	public static int get_ReplayKitDuration() { }

	[CompilerGenerated]
	// RVA: 0x353CE48 Offset: 0x353CE48 VA: 0x353CE48
	public static bool get_sUsesMicrophone() { }

	[CompilerGenerated]
	// RVA: 0x353CEC4 Offset: 0x353CEC4 VA: 0x353CEC4
	private static void set_sUsesMicrophone(bool value) { }

	// RVA: 0x353CF50 Offset: 0x353CF50 VA: 0x353CF50
	public static void RegisterMuxerAction(ReplayKitDelegates.OnVideoMuxerActionCallback callback) { }

	// RVA: 0x353CFF8 Offset: 0x353CFF8 VA: 0x353CFF8
	public static void UnregisterMuxerAction(ReplayKitDelegates.OnVideoMuxerActionCallback callback) { }

	// RVA: 0x353D0A0 Offset: 0x353D0A0 VA: 0x353D0A0
	public static void RegisterAudioEncodeAction(ReplayKitDelegates.OnAudioEncodeProgressCallback callback) { }

	// RVA: 0x353D148 Offset: 0x353D148 VA: 0x353D148
	public static void UnregisterAudioEncodeAction(ReplayKitDelegates.OnAudioEncodeProgressCallback callback) { }

	// RVA: 0x3534C50 Offset: 0x3534C50 VA: 0x3534C50
	public static void Initialise() { }

	// RVA: 0x3537B70 Offset: 0x3537B70 VA: 0x3537B70
	public static bool IsRecordingAPIAvailable() { }

	// RVA: 0x3535AA4 Offset: 0x3535AA4 VA: 0x3535AA4
	public static bool IsExistVideo(string filePath) { }

	// RVA: 0x3539368 Offset: 0x3539368 VA: 0x3539368
	public static void PrepareRecording() { }

	// RVA: 0x3539490 Offset: 0x3539490 VA: 0x3539490
	public static void StartRecordingInternal(string time, string video_path, string audio_path) { }

	// RVA: 0x3536AA4 Offset: 0x3536AA4 VA: 0x3536AA4
	public static void StopRecordingInternal(ReplayKitManager.RecordStopStateEm result = 2) { }

	// RVA: 0x3537134 Offset: 0x3537134 VA: 0x3537134
	public static void EndRecordingInternal() { }

	// RVA: 0x353AD5C Offset: 0x353AD5C VA: 0x353AD5C
	public bool Discard(string filePath) { }

	// RVA: 0x3539D84 Offset: 0x3539D84 VA: 0x3539D84
	public static void SavePreviewInternal(string filename, string outputPath) { }

	// RVA: 0x353D1F0 Offset: 0x353D1F0 VA: 0x353D1F0
	public static void SetVideoQuality(VideoQuality quality) { }

	// RVA: 0x353BE54 Offset: 0x353BE54 VA: 0x353BE54
	public static void GetVideoInfo(string filePath, ReplayKitDelegates.OnVideoInfoCallback callback) { }

	// RVA: 0x353AF5C Offset: 0x353AF5C VA: 0x353AF5C
	public static void DiscardVideo(string filePath, ReplayKitDelegates.OnRecordActionCallback callback) { }

	// RVA: 0x353D298 Offset: 0x353D298 VA: 0x353D298
	public static void PreviewVideo(string input, ReplayKitDelegates.OnRecordActionCallback callback) { }

	// RVA: 0x353D348 Offset: 0x353D348 VA: 0x353D348
	public static void PreviewVideoFinish() { }

	// RVA: 0x353B69C Offset: 0x353B69C VA: 0x353B69C
	public static void GetThumbnail(string input, string output, ReplayKitDelegates.OnThumbnailCallback callback) { }

	// RVA: 0x353D3E0 Offset: 0x353D3E0 VA: 0x353D3E0
	public static void WriteAudio(float[] data, int channels) { }

	// RVA: 0x353D490 Offset: 0x353D490 VA: 0x353D490
	public static void WriteRecordoPauseTime(long microsecond) { }

	// RVA: 0x353D538 Offset: 0x353D538 VA: 0x353D538
	public static void SetAudio(string filePath, int sampleRate, int channels) { }

	// RVA: 0x353D5F8 Offset: 0x353D5F8 VA: 0x353D5F8
	private static void OnStartRecordCallback(bool result, string message) { }

	// RVA: 0x353D874 Offset: 0x353D874 VA: 0x353D874
	private static void OnStopRecordCallback(bool result, string message) { }

	// RVA: 0x353D9A8 Offset: 0x353D9A8 VA: 0x353D9A8
	private static void OnRecordAvailableCallback(bool result, string message) { }

	// RVA: 0x353DDD4 Offset: 0x353DDD4 VA: 0x353DDD4
	private static void OnSaveRecordCallback(bool result, string message) { }

	// RVA: 0x3533314 Offset: 0x3533314 VA: 0x3533314
	public static string GetCPUName() { }

	// RVA: 0x35333AC Offset: 0x35333AC VA: 0x35333AC
	public static string GetGPUName() { }

	// RVA: 0x35342EC Offset: 0x35342EC VA: 0x35342EC
	public static string ReplaceGPUName(string gpuName) { }

	// RVA: 0x353DFB0 Offset: 0x353DFB0 VA: 0x353DFB0
	public void BeforeScreenshot() { }

	// RVA: 0x353E06C Offset: 0x353E06C VA: 0x353E06C
	public void AfterScreenshot() { }

	// RVA: 0x353E128 Offset: 0x353E128 VA: 0x353E128
	public void .ctor() { }

	// RVA: 0x353E218 Offset: 0x353E218 VA: 0x353E218
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x353E294 Offset: 0x353E294 VA: 0x353E294
	private void <OnVideoInfoCallback>b__80_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum DeviceQuailty // TypeDefIndex: 448
{

	// Fields
	public int value__; // 0x0
	public const ReplayKitManager.DeviceQuailty None = 0;
	public const ReplayKitManager.DeviceQuailty Super_Low = 1;
	public const ReplayKitManager.DeviceQuailty Low = 2;
	public const ReplayKitManager.DeviceQuailty Simple = 3;
	public const ReplayKitManager.DeviceQuailty Middle = 4;
	public const ReplayKitManager.DeviceQuailty High = 5;
	public const ReplayKitManager.DeviceQuailty Super_High = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum MatchResultEM // TypeDefIndex: 449
{

	// Fields
	public int value__; // 0x0
	public const ReplayKitManager.MatchResultEM None = 0;
	public const ReplayKitManager.MatchResultEM CPU = 1;
	public const ReplayKitManager.MatchResultEM GPU = 2;
	public const ReplayKitManager.MatchResultEM Memory = 3;
	public const ReplayKitManager.MatchResultEM iOS = 4;
	public const ReplayKitManager.MatchResultEM Editor = 5;
	public const ReplayKitManager.MatchResultEM PC = 6;
	public const ReplayKitManager.MatchResultEM Emulator = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum RecordStopStateEm // TypeDefIndex: 450
{

	// Fields
	public int value__; // 0x0
	public const ReplayKitManager.RecordStopStateEm Stop2Delete = 0;
	public const ReplayKitManager.RecordStopStateEm Stoped = 1;
	public const ReplayKitManager.RecordStopStateEm Stop2Save = 2;
	public const ReplayKitManager.RecordStopStateEm StopInReplayRecord = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 451
{

	// Fields
	public static readonly ReplayKitManager.<>c <>9; // 0x0
	public static ReplayKitDelegates.OnRecordActionCallback <>9__159_0; // 0x8

	// Methods

	// RVA: 0x353E410 Offset: 0x353E410 VA: 0x353E410
	private static void .cctor() { }

	// RVA: 0x353E474 Offset: 0x353E474 VA: 0x353E474
	public void .ctor() { }

	// RVA: 0x353E47C Offset: 0x353E47C VA: 0x353E47C
	internal void <Initialise>b__159_0(bool result, string message) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass78_0 // TypeDefIndex: 452
{

	// Fields
	public ReplayKitManager <>4__this; // 0x10
	public string output; // 0x18

	// Methods

	// RVA: 0x353BC4C Offset: 0x353BC4C VA: 0x353BC4C
	public void .ctor() { }

	// RVA: 0x353E634 Offset: 0x353E634 VA: 0x353E634
	internal void <OnThumbnailCallback>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass83_0 // TypeDefIndex: 453
{

	// Fields
	public Action<bool> callback; // 0x10

	// Methods

	// RVA: 0x353C40C Offset: 0x353C40C VA: 0x353C40C
	public void .ctor() { }

	// RVA: 0x353E8BC Offset: 0x353E8BC VA: 0x353E8BC
	internal void <CheckVideoPermission>b__0(MediaMgr.MediaType media, MediaMgr.MediaAccessType access, MediaMgr.MediaAuthStatus status, string error) { }
}
