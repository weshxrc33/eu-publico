// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIModelVoice : UIBaseModel // TypeDefIndex: 27444
{

	// Fields
	public const uint PropID_VoiceChangerSettingChanged = 1;
	private HashSet<ulong> m_MuteQuickChatVoicePlayerList; // 0x20
	private float m_MutedTimeStamp; // 0x28
	private uint m_MutedRemainMatch; // 0x2C
	private bool m_HasStartUploadContinuousAudio; // 0x30
	private Dictionary<ulong, ulong> m_ReportedPlayerTimeDict; // 0x38
	public const uint PropID_LocalUserBeVoiceMuted = 2;
	private HashSet<ulong> m_ReportSucPlayers; // 0x40
	private Dictionary<int, VoiceChangerSettingData> m_VoiceChangerSettingDataDic; // 0x48

	// Properties
	private Dictionary<int, VoiceChangerSettingData> VoiceChangerSettingDataDic { get; }
	public Dictionary<ulong, ulong> ReportedPlayerTimeDict { get; }

	// Methods

	// RVA: 0x4DFA4AC Offset: 0x4DFA4AC VA: 0x4DFA4AC
	private Dictionary<int, VoiceChangerSettingData> get_VoiceChangerSettingDataDic() { }

	// RVA: 0x4DFA7B8 Offset: 0x4DFA7B8 VA: 0x4DFA7B8
	public Dictionary<ulong, ulong> get_ReportedPlayerTimeDict() { }

	// RVA: 0x4DFA818 Offset: 0x4DFA818 VA: 0x4DFA818 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4DFA878 Offset: 0x4DFA878 VA: 0x4DFA878
	public bool IsMuted() { }

	// RVA: 0x4DFA950 Offset: 0x4DFA950 VA: 0x4DFA950
	public void InitAfterLogin(POAALEBDLMC loginRes) { }

	// RVA: 0x4DFACCC Offset: 0x4DFACCC VA: 0x4DFACCC Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x4DFAD3C Offset: 0x4DFAD3C VA: 0x4DFAD3C
	public void RequestVodkaAccessToken(Action<string> onFinished) { }

	// RVA: 0x4DFA9C8 Offset: 0x4DFA9C8 VA: 0x4DFA9C8
	public void SetMutedTime(long timeToLive) { }

	// RVA: 0x4DFAF60 Offset: 0x4DFAF60 VA: 0x4DFAF60
	public string CalMutedTime() { }

	// RVA: 0x4DFB058 Offset: 0x4DFB058 VA: 0x4DFB058
	public bool TryReportVoice(ulong userID) { }

	// RVA: 0x4DFBBA8 Offset: 0x4DFBBA8 VA: 0x4DFBBA8
	public void TryStartUploadContinuousAudio() { }

	// RVA: 0x4DFC158 Offset: 0x4DFC158 VA: 0x4DFC158
	public void TryStopUploadContinuousAudio() { }

	// RVA: 0x4DFB94C Offset: 0x4DFB94C VA: 0x4DFB94C
	private void PopReportWnd() { }

	// RVA: 0x4DFC218 Offset: 0x4DFC218 VA: 0x4DFC218
	public void BeMutedTweenTips() { }

	// RVA: 0x4DFC360 Offset: 0x4DFC360 VA: 0x4DFC360
	public string GetBeMutedTipStr() { }

	// RVA: 0x4DFC714 Offset: 0x4DFC714 VA: 0x4DFC714
	public void OnBeReportedPunish(AccountMicMuteTCP info) { }

	// RVA: 0x4DFCA6C Offset: 0x4DFCA6C VA: 0x4DFCA6C
	public void AddMuteQuickChatVoicePlayer(ulong aid) { }

	// RVA: 0x4DFCB14 Offset: 0x4DFCB14 VA: 0x4DFCB14
	public void RemoveMuteQuickChatVoicePlayer(ulong aid) { }

	// RVA: 0x4DFCBBC Offset: 0x4DFCBBC VA: 0x4DFCBBC
	public bool IsMuteQuickChatVoicePlayer(ulong aid) { }

	// RVA: 0x4DFCC5C Offset: 0x4DFCC5C VA: 0x4DFCC5C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4DFCD48 Offset: 0x4DFCD48 VA: 0x4DFCD48
	public void SetReportSuccessPlayer(ulong playerID) { }

	// RVA: 0x4DFCE2C Offset: 0x4DFCE2C VA: 0x4DFCE2C
	public bool HasReportPlayer(ulong playerID) { }

	// RVA: 0x4DFCECC Offset: 0x4DFCECC VA: 0x4DFCECC
	public void ClearReportSuccessPlayer() { }

	// RVA: 0x4DFCF54 Offset: 0x4DFCF54 VA: 0x4DFCF54
	public bool IsVoiceChangerSwitchOpen() { }

	// RVA: 0x4DFCFA8 Offset: 0x4DFCFA8 VA: 0x4DFCFA8
	public VoiceChangerSettingData GetVoiceChangerSetting(int id) { }

	// RVA: 0x4DFD068 Offset: 0x4DFD068 VA: 0x4DFD068
	public List<VoiceChangerSettingData> GetAllVaildVoiceChangerSetting() { }

	// RVA: 0x4DFD42C Offset: 0x4DFD42C VA: 0x4DFD42C
	public void .ctor() { }

	// RVA: 0x4DFD530 Offset: 0x4DFD530 VA: 0x4DFD530
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x4DFD538 Offset: 0x4DFD538 VA: 0x4DFD538
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27442
{

	// Fields
	public static readonly UIModelVoice.<>c <>9; // 0x0
	public static Comparison<VoiceChangerSettingData> <>9__36_0; // 0x8

	// Methods

	// RVA: 0x4DFD540 Offset: 0x4DFD540 VA: 0x4DFD540
	private static void .cctor() { }

	// RVA: 0x4DFD5A4 Offset: 0x4DFD5A4 VA: 0x4DFD5A4
	public void .ctor() { }

	// RVA: 0x4DFD5AC Offset: 0x4DFD5AC VA: 0x4DFD5AC
	internal int <GetAllVaildVoiceChangerSetting>b__36_0(VoiceChangerSettingData a, VoiceChangerSettingData b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 27443
{

	// Fields
	public Action<string> onFinished; // 0x10

	// Methods

	// RVA: 0x4DFAF58 Offset: 0x4DFAF58 VA: 0x4DFAF58
	public void .ctor() { }

	// RVA: 0x4DFD5D8 Offset: 0x4DFD5D8 VA: 0x4DFD5D8
	internal void <RequestVodkaAccessToken>b__0(HttpErrorCode errorCode, object result) { }
}
