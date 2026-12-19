// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class VAndroidImpl // TypeDefIndex: 14322
{

	// Fields
	private static readonly AndroidJavaClass AndroidApis; // 0x0

	// Methods

	// RVA: 0x15A9CA8 Offset: 0x15A9CA8 VA: 0x15A9CA8
	public static void Configure(string appKey, string secretKey, string accountId, VodkaConfig config) { }

	[IDTag(1)]
	// RVA: 0x15AACA8 Offset: 0x15AACA8 VA: 0x15AACA8
	public static void JoinChannel(string channelId) { }

	[IDTag(0)]
	// RVA: 0x15AAD50 Offset: 0x15AAD50 VA: 0x15AAD50
	public static void JoinChannel(string channelId, ChannelEnvType channelEnvType) { }

	// RVA: 0x15AAEF8 Offset: 0x15AAEF8 VA: 0x15AAEF8
	public static void LeaveChannel() { }

	// RVA: 0x15AAFCC Offset: 0x15AAFCC VA: 0x15AAFCC
	public static void MuteOther(bool mute, List<string> userIds) { }

	// RVA: 0x15AB204 Offset: 0x15AB204 VA: 0x15AB204
	public static void Report(string userId) { }

	// RVA: 0x15AB338 Offset: 0x15AB338 VA: 0x15AB338
	public static void SetReportInfo(string language) { }

	// RVA: 0x15AB46C Offset: 0x15AB46C VA: 0x15AB46C
	public static int StartUploadContinuousAudio(int audioSliceDuration, string fixedReportUser, string language, string customData) { }

	// RVA: 0x15AB6E0 Offset: 0x15AB6E0 VA: 0x15AB6E0
	public static int StopUploadContinuousAudio() { }

	// RVA: 0x15AB7C8 Offset: 0x15AB7C8 VA: 0x15AB7C8
	public static int PauseChannel() { }

	// RVA: 0x15AB8B0 Offset: 0x15AB8B0 VA: 0x15AB8B0
	public static int ResumeChannel() { }

	// RVA: 0x15AB998 Offset: 0x15AB998 VA: 0x15AB998
	public static bool IsMicrophoneEnabled() { }

	// RVA: 0x15ABA80 Offset: 0x15ABA80 VA: 0x15ABA80
	public static bool IsSpeakerphoneOn() { }

	// RVA: 0x15ABB68 Offset: 0x15ABB68 VA: 0x15ABB68
	public static void MicControl(bool enable) { }

	// RVA: 0x15ABCD4 Offset: 0x15ABCD4 VA: 0x15ABCD4
	public static void SpeakerControl(bool enable) { }

	// RVA: 0x15ABE40 Offset: 0x15ABE40 VA: 0x15ABE40
	public static void SetPlayVolume(float volume) { }

	// RVA: 0x15ABFB8 Offset: 0x15ABFB8 VA: 0x15ABFB8
	public static void OnPcm16Frame(short[] samples, int sampleCount, int channels, int sampleRate, int streamVersion, long firstSampleFrame, double dspTime) { }

	// RVA: 0x15AC33C Offset: 0x15AC33C VA: 0x15AC33C
	public static void SetUserVolume(string userId, float volume) { }

	// RVA: 0x15AC554 Offset: 0x15AC554 VA: 0x15AC554
	public static void AddSelfAudioVolumeCallback(int callbackCooldownMs, int threshold, bool notifyAboveThreshold) { }

	// RVA: 0x15AC780 Offset: 0x15AC780 VA: 0x15AC780
	public static void AddOtherAudioVolumeCallback(string accountId, int callbackCooldownMs, int threshold, bool notifyAboveThreshold) { }

	// RVA: 0x15AC9E8 Offset: 0x15AC9E8 VA: 0x15AC9E8
	public static void RemoveSelfAudioVolumeCallback() { }

	// RVA: 0x15ACABC Offset: 0x15ACABC VA: 0x15ACABC
	public static void RemoveOtherAudioVolumeCallback(string accountId) { }

	// RVA: 0x15ACBF0 Offset: 0x15ACBF0 VA: 0x15ACBF0
	public static void SetVoiceReceivers(bool isAll, List<string> userIds) { }

	// RVA: 0x15ACE0C Offset: 0x15ACE0C VA: 0x15ACE0C
	public static void SetReleaseMicWhenMute(bool enabled) { }

	// RVA: 0x15ACF78 Offset: 0x15ACF78 VA: 0x15ACF78
	public static bool IsPcmDumpEnabled() { }

	// RVA: 0x15AD060 Offset: 0x15AD060 VA: 0x15AD060
	public static bool IsPcmDumpFilesExist() { }

	// RVA: 0x15AD148 Offset: 0x15AD148 VA: 0x15AD148
	public static bool DeletePcmDumpFiles() { }

	// RVA: 0x15AD230 Offset: 0x15AD230 VA: 0x15AD230
	public static bool UploadPcmDumpFiles() { }

	// RVA: 0x15AD318 Offset: 0x15AD318 VA: 0x15AD318
	public static bool CancelPcmDumpUploadFiles() { }

	// RVA: 0x15AA28C Offset: 0x15AA28C VA: 0x15AA28C
	private static bool ValidateStringParameter(string parameter, string parameterName) { }

	// RVA: 0x15AA388 Offset: 0x15AA388 VA: 0x15AA388
	private static bool ValidateConfig(VodkaConfig config) { }

	// RVA: 0x15AA580 Offset: 0x15AA580 VA: 0x15AA580
	private static AndroidJavaObject CreateVodkaConfigBuilder(string appKey, string secretKey, VodkaConfig config) { }

	// RVA: 0x15AD400 Offset: 0x15AD400 VA: 0x15AD400
	private static void DisposeSafely(AndroidJavaObject javaObject) { }

	// RVA: 0x15AD46C Offset: 0x15AD46C VA: 0x15AD46C
	private static void .cctor() { }
}
