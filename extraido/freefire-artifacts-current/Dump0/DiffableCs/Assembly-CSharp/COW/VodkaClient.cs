// Dll : Assembly-CSharp.dll
// Namespace: COW
public class VodkaClient // TypeDefIndex: 14347
{

	// Fields
	public static VodkaClient Shared; // 0x0
	private IChannelEventListener _channelEventListener; // 0x10
	private readonly AudioVolumeCallbackState _audioVolumeCallbacks; // 0x18
	private Action<JoinChannelResult> _joinChannelCallback; // 0x20
	private Action<BaseResult> _configCallback; // 0x28
	private Action<string> _leaveChannelCallback; // 0x30
	private Action<MuteUserResult> _muteOtherCallback; // 0x38
	private Action<PcmDumpUploadStatus, string> _pcmDumpUploadCallback; // 0x40

	// Methods

	// RVA: 0x15AF260 Offset: 0x15AF260 VA: 0x15AF260
	private void .ctor() { }

	// RVA: 0x15AF2D4 Offset: 0x15AF2D4 VA: 0x15AF2D4
	private static extern void _configure(string accountId, string appKey, string appSecret, string httpServer, string region, int serverId, int graphicQuality, string accessToken) { }

	// RVA: 0x15AF3B4 Offset: 0x15AF3B4 VA: 0x15AF3B4
	private static extern void _joinChannel(string channelId, bool isMicClosed, bool isMcu, int channelEnvType) { }

	// RVA: 0x15AF3FC Offset: 0x15AF3FC VA: 0x15AF3FC
	private static extern void _leaveChannel() { }

	// RVA: 0x15AF400 Offset: 0x15AF400 VA: 0x15AF400
	private static extern void _speakerControl(bool on) { }

	// RVA: 0x15AF404 Offset: 0x15AF404 VA: 0x15AF404
	private static extern void _micControl(bool on) { }

	// RVA: 0x15AF408 Offset: 0x15AF408 VA: 0x15AF408
	private static extern void _muteOther(bool mute, string[] userIds, int count) { }

	// RVA: 0x15AF4C8 Offset: 0x15AF4C8 VA: 0x15AF4C8
	private static extern void _report(string userId) { }

	// RVA: 0x15AF4F0 Offset: 0x15AF4F0 VA: 0x15AF4F0
	private static extern void _setReportInfo(string language) { }

	// RVA: 0x15AF518 Offset: 0x15AF518 VA: 0x15AF518
	private static extern void _startUploadContinuousAudio(int audioSliceDuration, string fixedReportUser, string language, string customData) { }

	// RVA: 0x15AF590 Offset: 0x15AF590 VA: 0x15AF590
	private static extern void _stopUploadContinuousAudio() { }

	// RVA: 0x15AF594 Offset: 0x15AF594 VA: 0x15AF594
	private static extern void _setPlayVolume(float volume) { }

	// RVA: 0x15AF598 Offset: 0x15AF598 VA: 0x15AF598
	private static extern void _setUserVolume(string userId, float volume) { }

	// RVA: 0x15AF5D0 Offset: 0x15AF5D0 VA: 0x15AF5D0
	private static extern void _addSelfAudioVolumeCallback(int callbackCooldownMs, int threshold, bool notifyAboveThreshold) { }

	// RVA: 0x15AF5D4 Offset: 0x15AF5D4 VA: 0x15AF5D4
	private static extern void _addOtherAudioVolumeCallback(string accountId, int callbackCooldownMs, int threshold, bool notifyAboveThreshold) { }

	// RVA: 0x15AF61C Offset: 0x15AF61C VA: 0x15AF61C
	private static extern void _removeSelfAudioVolumeCallback() { }

	// RVA: 0x15AF620 Offset: 0x15AF620 VA: 0x15AF620
	private static extern void _removeOtherAudioVolumeCallback(string accountId) { }

	// RVA: 0x15AF648 Offset: 0x15AF648 VA: 0x15AF648
	private static extern void _setVoiceReceivers(bool isAll, string[] userIds, int count) { }

	// RVA: 0x15AF708 Offset: 0x15AF708 VA: 0x15AF708
	private static extern int _pauseChannel() { }

	// RVA: 0x15AF70C Offset: 0x15AF70C VA: 0x15AF70C
	private static extern int _resumeChannel() { }

	// RVA: 0x15AF710 Offset: 0x15AF710 VA: 0x15AF710
	private static extern bool _isMicrophoneEnabled() { }

	// RVA: 0x15AF72C Offset: 0x15AF72C VA: 0x15AF72C
	private static extern bool _isSpeakerphoneOn() { }

	// RVA: 0x15AF748 Offset: 0x15AF748 VA: 0x15AF748
	private static extern void _setExternalReferenceCancellation(bool enabled) { }

	// RVA: 0x15AF74C Offset: 0x15AF74C VA: 0x15AF74C
	private static extern void _feedExternalPlaybackPCM(IntPtr pcmBytes, int byteLength, int channels) { }

	// RVA: 0x15AF750 Offset: 0x15AF750 VA: 0x15AF750
	private static extern bool _isPcmDumpEnabled() { }

	// RVA: 0x15AF76C Offset: 0x15AF76C VA: 0x15AF76C
	private static extern bool _isPcmDumpFilesExist() { }

	// RVA: 0x15AF788 Offset: 0x15AF788 VA: 0x15AF788
	private static extern bool _deletePcmDumpFiles() { }

	// RVA: 0x15AF7A4 Offset: 0x15AF7A4 VA: 0x15AF7A4
	private static extern bool _uploadPcmDumpFiles() { }

	// RVA: 0x15AF7C0 Offset: 0x15AF7C0 VA: 0x15AF7C0
	private static extern bool _cancelPcmDumpUploadFiles() { }

	[Obsolete("Use Configure(appKey, accountId, config, completion) and set config.accessToken instead.")]
	[IDTag(1)]
	// RVA: 0x159D1D4 Offset: 0x159D1D4 VA: 0x159D1D4
	public void Configure(string appKey, string secretKey, string accountId, VodkaConfig config, Action<BaseResult> completion) { }

	[IDTag(0)]
	// RVA: 0x159D644 Offset: 0x159D644 VA: 0x159D644
	public void Configure(string appKey, string accountId, VodkaConfig config, Action<BaseResult> completion) { }

	// RVA: 0x15AF7DC Offset: 0x15AF7DC VA: 0x15AF7DC
	private void ConfigureInternal(string appKey, string secretKey, string accountId, VodkaConfig config, Action<BaseResult> completion) { }

	// RVA: 0x159E980 Offset: 0x159E980 VA: 0x159E980
	public VodkaErrorCode Uninit() { }

	[IDTag(1)]
	// RVA: 0x159DF24 Offset: 0x159DF24 VA: 0x159DF24
	public void JoinChannel(string channelId, Action<JoinChannelResult> completion, ChannelEnvType channelEnvType) { }

	[IDTag(0)]
	// RVA: 0x15AF978 Offset: 0x15AF978 VA: 0x15AF978
	public void JoinChannel(string channelId, Action<JoinChannelResult> completion, bool isMicClosed = true, bool isMcu = true, ChannelEnvType channelEnvType = 0) { }

	// RVA: 0x159E178 Offset: 0x159E178 VA: 0x159E178
	public void LeaveChannel(Action<string> completion) { }

	// RVA: 0x159D00C Offset: 0x159D00C VA: 0x159D00C
	public void SetChannelEventListener(IChannelEventListener listener) { }

	[IDTag(1)]
	// RVA: 0x15AFA8C Offset: 0x15AFA8C VA: 0x15AFA8C
	public void MuteOther(bool mute, List<string> userIds) { }

	[IDTag(0)]
	// RVA: 0x159F114 Offset: 0x159F114 VA: 0x159F114
	public void MuteOther(bool mute, List<string> userIds, Action<MuteUserResult> completion) { }

	// RVA: 0x159F4D0 Offset: 0x159F4D0 VA: 0x159F4D0
	public void Report(string userId) { }

	// RVA: 0x159F2E8 Offset: 0x159F2E8 VA: 0x159F2E8
	public void SetReportInfo(string language) { }

	// RVA: 0x15AFB0C Offset: 0x15AFB0C VA: 0x15AFB0C
	private static bool TryNormalizeLanguage(string apiName, ref string language) { }

	// RVA: 0x159C3E8 Offset: 0x159C3E8 VA: 0x159C3E8
	public void MicControl(bool enable) { }

	// RVA: 0x159C724 Offset: 0x159C724 VA: 0x159C724
	public void SpeakerControl(bool enable) { }

	// RVA: 0x159E4A4 Offset: 0x159E4A4 VA: 0x159E4A4
	public void SetPlayVolume(float volume) { }

	// RVA: 0x15A212C Offset: 0x15A212C VA: 0x15A212C
	public void OnPcm16Frame(in Pcm16Frame frame) { }

	// RVA: 0x159FBA0 Offset: 0x159FBA0 VA: 0x159FBA0
	public void SetUserVolume(string userId, float volume) { }

	// RVA: 0x15A09C0 Offset: 0x15A09C0 VA: 0x15A09C0
	public void AddSelfAudioVolumeCallback(Action<AudioVolumeInfo> callback, int callbackCooldownMs, float levelFullRange, float level, AudioVolumeThresholdDirection direction) { }

	// RVA: 0x15AFC80 Offset: 0x15AFC80 VA: 0x15AFC80
	public void AddOtherAudioVolumeCallback(string accountId, Action<AudioVolumeInfo> callback, int callbackCooldownMs, float levelFullRange, float level, AudioVolumeThresholdDirection direction) { }

	// RVA: 0x15A9188 Offset: 0x15A9188 VA: 0x15A9188
	public void RemoveSelfAudioVolumeCallback() { }

	// RVA: 0x15B0050 Offset: 0x15B0050 VA: 0x15B0050
	public void RemoveOtherAudioVolumeCallback(string accountId) { }

	// RVA: 0x159FDD0 Offset: 0x159FDD0 VA: 0x159FDD0
	public void SetVoiceReceivers(bool isAll, List<string> userIds) { }

	// RVA: 0x15B01DC Offset: 0x15B01DC VA: 0x15B01DC
	public void SetReleaseMicWhenMute(bool enabled) { }

	// RVA: 0x159E774 Offset: 0x159E774 VA: 0x159E774
	public VodkaErrorCode PauseChannel() { }

	// RVA: 0x159E80C Offset: 0x159E80C VA: 0x159E80C
	public VodkaErrorCode ResumeChannel() { }

	// RVA: 0x159F6B0 Offset: 0x159F6B0 VA: 0x159F6B0
	public VodkaErrorCode StartUploadContinuousAudio(int audioSliceDuration, string fixedReportUser, string language, string customData) { }

	// RVA: 0x159F9BC Offset: 0x159F9BC VA: 0x159F9BC
	public VodkaErrorCode StopUploadContinuousAudio() { }

	// RVA: 0x15B0238 Offset: 0x15B0238 VA: 0x15B0238
	public bool IsMicrophoneEnabled() { }

	// RVA: 0x15B02E8 Offset: 0x15B02E8 VA: 0x15B02E8
	public bool IsSpeakerphoneOn() { }

	// RVA: 0x15B0398 Offset: 0x15B0398 VA: 0x15B0398
	public bool IsPcmDumpEnabled() { }

	[IDTag(1)]
	// RVA: 0x15B0448 Offset: 0x15B0448 VA: 0x15B0448
	public bool UploadPcmDumpFiles() { }

	// RVA: 0x15A1FA8 Offset: 0x15A1FA8 VA: 0x15A1FA8
	public bool IsPcmDumpFilesExist() { }

	// RVA: 0x15A1D68 Offset: 0x15A1D68 VA: 0x15A1D68
	public bool DeletePcmDumpFiles() { }

	[IDTag(0)]
	// RVA: 0x15A00A8 Offset: 0x15A00A8 VA: 0x15A00A8
	public bool UploadPcmDumpFiles(Action<PcmDumpUploadStatus, string> callback) { }

	// RVA: 0x15A0208 Offset: 0x15A0208 VA: 0x15A0208
	public bool CancelPcmDumpUploadFiles() { }

	// RVA: 0x15B04F8 Offset: 0x15B04F8 VA: 0x15B04F8
	internal void OnConfigCallbackListener(string msg) { }

	// RVA: 0x15B05BC Offset: 0x15B05BC VA: 0x15B05BC
	internal void OnJoinChannelCallback(string msg) { }

	// RVA: 0x15B0680 Offset: 0x15B0680 VA: 0x15B0680
	internal void OnMuteUserResult(string msg) { }

	// RVA: 0x15B07AC Offset: 0x15B07AC VA: 0x15B07AC
	internal void OnMemberEvent(string msg) { }

	// RVA: 0x15B08DC Offset: 0x15B08DC VA: 0x15B08DC
	internal void OnChannelError(string msg) { }

	// RVA: 0x15B0A80 Offset: 0x15B0A80 VA: 0x15B0A80
	internal void OnChannelPauseResult(string msg) { }

	// RVA: 0x15B0C88 Offset: 0x15B0C88 VA: 0x15B0C88
	internal void OnChannelResumeResult(string msg) { }

	// RVA: 0x15B0E90 Offset: 0x15B0E90 VA: 0x15B0E90
	internal void OnKickOff(string msg) { }

	// RVA: 0x15B1034 Offset: 0x15B1034 VA: 0x15B1034
	internal void OnStartReconnect() { }

	// RVA: 0x15B114C Offset: 0x15B114C VA: 0x15B114C
	internal void OnReconnectResult(string msg) { }

	// RVA: 0x15B1280 Offset: 0x15B1280 VA: 0x15B1280
	internal void OnSpeakingStateChanged(bool isSpeaking) { }

	// RVA: 0x15B1390 Offset: 0x15B1390 VA: 0x15B1390
	internal void OnReportAudioSuccess(string reportedId) { }

	// RVA: 0x15B14A0 Offset: 0x15B14A0 VA: 0x15B14A0
	internal void OnSelfAudioVolume(string msg) { }

	// RVA: 0x15B1624 Offset: 0x15B1624 VA: 0x15B1624
	internal void OnOtherAudioVolume(string msg) { }

	// RVA: 0x15B179C Offset: 0x15B179C VA: 0x15B179C
	public void OnLeaveChannel(string msg) { }

	// RVA: 0x15B1828 Offset: 0x15B1828 VA: 0x15B1828
	internal void OnPcmDumpUploadStatus(string msg) { }

	// RVA: 0x15B1B14 Offset: 0x15B1B14 VA: 0x15B1B14
	private static PcmDumpUploadStatus ParsePcmDumpUploadStatus(string status) { }

	// RVA: 0x15B1A5C Offset: 0x15B1A5C VA: 0x15B1A5C
	private void NotifyPcmDumpUploadStatus(PcmDumpUploadStatus status, string message) { }

	// RVA: 0x15B1C54 Offset: 0x15B1C54 VA: 0x15B1C54
	private static void .cctor() { }
}
