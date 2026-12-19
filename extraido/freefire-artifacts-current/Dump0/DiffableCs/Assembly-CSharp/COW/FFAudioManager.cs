// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FFAudioManager : SingletonModule<FFAudioManager>, IPausable // TypeDefIndex: 32095
{

	// Fields
	public const int InVaildTicket = -1;
	public const int VolumeIsMuteTicket = -2;
	private const int ForcePositive = -256724173;
	private EAudioEngineType m_DefaultEngineType; // 0x14
	private FFAudioEngine_Unity m_Engine; // 0x18
	private CreateCurveConfig m_AudioBalanceCurve; // 0x20
	private readonly Dictionary<uint, FFAudioManager.EmoteSoundInstance> m_RunningInGameEmoteSounds; // 0x28
	private readonly List<uint> m_RunningLobbyEmoteSounds; // 0x30
	private uint m_CutScenePlayingID; // 0x38
	private bool m_IsSoundMuted; // 0x3C
	private static float m_lastPlayEquipAudioTime; // 0x0
	private const float c_PlayEquipAudioTimeDelay = 0.3;
	private RegionMaskQuery m_MaskData; // 0x40
	private static readonly Dictionary<uint, ResourceID> s_MapIDToRegionID; // 0x8

	// Properties
	public EAudioEngineType DefaultEngineType { get; }
	public CreateCurveConfig AudioBalanceCurve { get; }

	// Methods

	// RVA: 0x5513DA4 Offset: 0x5513DA4 VA: 0x5513DA4
	public EAudioEngineType get_DefaultEngineType() { }

	// RVA: 0x5513E04 Offset: 0x5513E04 VA: 0x5513E04
	public CreateCurveConfig get_AudioBalanceCurve() { }

	// RVA: 0x5513E64 Offset: 0x5513E64 VA: 0x5513E64 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x5514174 Offset: 0x5514174 VA: 0x5514174 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x55144E8 Offset: 0x55144E8 VA: 0x55144E8
	public void RunOneFrame(float gameTime, float deltaTime) { }

	// RVA: 0x5514560 Offset: 0x5514560 VA: 0x5514560
	public void OnGameLoaded() { }

	// RVA: 0x5514950 Offset: 0x5514950 VA: 0x5514950
	public void PlaySoundEffect(ResourceID resourceID, EAudioEngineType engine = 0, int audioMixerGroup = 5, bool skipAudioMixer = false) { }

	// RVA: 0x5514AE8 Offset: 0x5514AE8 VA: 0x5514AE8
	public void StopSoundEffect(int ticket) { }

	// RVA: 0x5514B68 Offset: 0x5514B68 VA: 0x5514B68
	public int PlaySoundEffectTicket(ResourceID resourceID, EAudioEngineType engine = 0, int audioMixerGroup = 5) { }

	// RVA: 0x5514CF8 Offset: 0x5514CF8 VA: 0x5514CF8
	public int PlayCharacterVoice(ResourceID resourceID, Action endCallBack, bool isQuickMsg = true) { }

	// RVA: 0x5514D88 Offset: 0x5514D88 VA: 0x5514D88
	public bool StopCharacterVoice(int ticket) { }

	// RVA: 0x5514DF4 Offset: 0x5514DF4 VA: 0x5514DF4
	public bool IsCharacterVoicePlaying(int ticket) { }

	// RVA: 0x5514E78 Offset: 0x5514E78 VA: 0x5514E78
	public int Start2DLoop(ResourceID resourceID, EAudioEngineType engine = 0) { }

	// RVA: 0x5514EF8 Offset: 0x5514EF8 VA: 0x5514EF8
	public bool End2DLoop(int ticket) { }

	// RVA: 0x5514F64 Offset: 0x5514F64 VA: 0x5514F64
	internal void OnObserverTargetChanged(Player player, bool isNewTarget) { }

	// RVA: 0x55143C8 Offset: 0x55143C8 VA: 0x55143C8
	public void ToggleEmote3PAudible(bool audible) { }

	// RVA: 0x5515288 Offset: 0x5515288 VA: 0x5515288
	private void OnLobbyEmote2DEnd(uint playingID, bool endByCancel, ResourceID resID) { }

	[IDTag(1)]
	// RVA: 0x5515344 Offset: 0x5515344 VA: 0x5515344
	public uint PlayLobbyEmoteSound(ResourceID soundId, GameObject avatar, uint emoteID, bool isLoop) { }

	[IDTag(0)]
	// RVA: 0x55154EC Offset: 0x55154EC VA: 0x55154EC
	public uint PlayLobbyEmoteSound(ResourceID resourceID, GameObject avatar, bool isLoop = false, float volume = 1) { }

	// RVA: 0x55159BC Offset: 0x55159BC VA: 0x55159BC
	private static ESoundOwner ResolveLobbyEmoteOwnerType(GameObject avatar) { }

	// RVA: 0x5515CA4 Offset: 0x5515CA4 VA: 0x5515CA4
	private static bool IsLocalEmoteOwner(Player owner) { }

	[IDTag(0)]
	// RVA: 0x5515D90 Offset: 0x5515D90 VA: 0x5515D90
	internal uint PlayInGameEmoteSound(ResourceID soundID, Player owner, uint emoteID = 0, bool isLoop = false, float seekPercent = 0) { }

	[IDTag(1)]
	// RVA: 0x55160D4 Offset: 0x55160D4 VA: 0x55160D4
	internal uint PlayInGameEmoteSound(ResourceID soundID, Player owner, float volume, bool isLoop = false, float localVolumeScale = 1) { }

	[IDTag(2)]
	// RVA: 0x55165C0 Offset: 0x55165C0 VA: 0x55165C0
	internal uint PlayInGameEmoteSound(ResourceID soundID, GameObject emitter, bool isLoop) { }

	[IDTag(1)]
	// RVA: 0x5515F24 Offset: 0x5515F24 VA: 0x5515F24
	private FFAudioManager.EmoteSoundInstance PlayInGameEmoteSoundInternal(ResourceID soundID, Player owner, uint emoteID = 0, bool isLoop = false, float seekPercent = 0) { }

	[IDTag(0)]
	// RVA: 0x55162CC Offset: 0x55162CC VA: 0x55162CC
	private FFAudioManager.EmoteSoundInstance PlayInGameEmoteSoundInternal(ResourceID resourceID, GameObject emitter, HMGPJFPFGNN ownerID, bool is1P, bool isLoop = false, float volume = 1, float seekPercent = 0) { }

	// RVA: 0x551670C Offset: 0x551670C VA: 0x551670C
	internal void OnJoinCoopEmote(Player player, HMGPJFPFGNN emoteOwnerID, uint emoteID) { }

	// RVA: 0x5516A8C Offset: 0x5516A8C VA: 0x5516A8C
	internal void OnLeaveCoopEmote(Player player, HMGPJFPFGNN emoteOwnerID) { }

	// RVA: 0x5516BAC Offset: 0x5516BAC VA: 0x5516BAC
	internal uint OnJoinFollowEmote(uint emoteID, ResourceID soundID, Player joinedPlayer, HMGPJFPFGNN leaderID, int indexInQueue) { }

	// RVA: 0x55174FC Offset: 0x55174FC VA: 0x55174FC
	internal void SyncFollowEmoteSoundToLeader(uint passengerPlayingID, HMGPJFPFGNN leaderID) { }

	// RVA: 0x5517830 Offset: 0x5517830 VA: 0x5517830
	internal void OnLeaveFollowEmote(Player player, HMGPJFPFGNN leaderID) { }

	// RVA: 0x5516FB4 Offset: 0x5516FB4 VA: 0x5516FB4
	private uint PlayFollowEmoteSound(uint emoteID, ResourceID soundID, Player joinedPlayer, HMGPJFPFGNN leaderID) { }

	// RVA: 0x5515834 Offset: 0x5515834 VA: 0x5515834
	private void ReroutePlayingEmoteSound(uint playingID, bool to1P) { }

	// RVA: 0x5515014 Offset: 0x5515014 VA: 0x5515014
	private void ReroutePlayingEmoteSoundByPlayer(HMGPJFPFGNN playerID, bool to1P) { }

	// RVA: 0x55176BC Offset: 0x55176BC VA: 0x55176BC
	private float GetFollowEmotePlaybackTime(uint playingID) { }

	// RVA: 0x5516844 Offset: 0x5516844 VA: 0x5516844
	private FFAudioManager.EmoteSoundInstance QueryInGameEmoteByPlayer(HMGPJFPFGNN ownerID) { }

	// RVA: 0x5517A78 Offset: 0x5517A78 VA: 0x5517A78
	private FFAudioManager.EmoteSoundInstance QueryInGameFollowEmoteByPlayer(HMGPJFPFGNN ownerID, HMGPJFPFGNN leaderID) { }

	// RVA: 0x551715C Offset: 0x551715C VA: 0x551715C
	private List<uint> QueryInGameFollowEmotesByLeader(HMGPJFPFGNN leaderID) { }

	// RVA: 0x5517E90 Offset: 0x5517E90 VA: 0x5517E90
	public void StopFollowEmoteSounds(HMGPJFPFGNN leaderID) { }

	// RVA: 0x5517D30 Offset: 0x5517D30 VA: 0x5517D30
	public void StopEmoteSound(ref uint playingID) { }

	// RVA: 0x5513EC4 Offset: 0x5513EC4 VA: 0x5513EC4
	public void StopAllEmoteSounds() { }

	// RVA: 0x5518044 Offset: 0x5518044 VA: 0x5518044
	public void PauseInGameEmoteSounds(bool pause) { }

	[IDTag(1)]
	// RVA: 0x551822C Offset: 0x551822C VA: 0x551822C
	public void PlaySoundByAnimAudioBus(ResourceID soundID, EAnimAudioBusType audioBus) { }

	[IDTag(0)]
	// RVA: 0x55182C8 Offset: 0x55182C8 VA: 0x55182C8
	public void PlaySoundByAnimAudioBus(ResourceID soundID, EAnimAudioBusType audioBus, out uint playingID) { }

	// RVA: 0x55185DC Offset: 0x55185DC VA: 0x55185DC
	public bool PlayShopshow(ResourceID resourceID, bool isLoop = false) { }

	// RVA: 0x5518A20 Offset: 0x5518A20 VA: 0x5518A20
	public bool StopShopShow() { }

	// RVA: 0x551865C Offset: 0x551865C VA: 0x551865C
	public bool PlayShopShowWithBGM(ResourceID resourceID, EAudioEngineType engine = 0, bool isLoop = false) { }

	// RVA: 0x5518B74 Offset: 0x5518B74 VA: 0x5518B74
	public bool StopShopShowWithBGM() { }

	// RVA: 0x551855C Offset: 0x551855C VA: 0x551855C
	public bool PlayCutScene(ResourceID resourceID, bool isLoop = false) { }

	[IDTag(1)]
	// RVA: 0x5518BCC Offset: 0x5518BCC VA: 0x5518BCC
	public bool StopCutScene(uint expectedPlayingID) { }

	[IDTag(0)]
	// RVA: 0x5518A78 Offset: 0x5518A78 VA: 0x5518A78
	public bool StopCutScene() { }

	// RVA: 0x55186E4 Offset: 0x55186E4 VA: 0x55186E4
	private bool PlayCutSceneInternal(ResourceID resourceID, int audioMixerGroup, bool isLoop = false) { }

	// RVA: 0x5518C4C Offset: 0x5518C4C VA: 0x5518C4C
	private void OnCutsceneStopped(uint playingID, bool manuallyStopped, ResourceID soundID) { }

	// RVA: 0x5518D28 Offset: 0x5518D28 VA: 0x5518D28 Slot: 12
	public void Pause() { }

	// RVA: 0x55190A4 Offset: 0x55190A4 VA: 0x55190A4 Slot: 13
	public void Resume() { }

	// RVA: 0x5519420 Offset: 0x5519420 VA: 0x5519420
	public void SetSoundEffectOn(bool isOn) { }

	// RVA: 0x5519498 Offset: 0x5519498 VA: 0x5519498
	public void SetSoundVolume(float vol) { }

	// RVA: 0x5519520 Offset: 0x5519520 VA: 0x5519520
	public void SetVoiceVolume(float vol) { }

	// RVA: 0x5519590 Offset: 0x5519590 VA: 0x5519590
	public void SetDefaultEngine(EAudioEngineType engine) { }

	// RVA: 0x5519600 Offset: 0x5519600 VA: 0x5519600
	public void OnMicStateChange() { }

	// RVA: 0x5519654 Offset: 0x5519654 VA: 0x5519654
	public void PlayEquipOneShot(ResourceID soundID) { }

	// RVA: 0x55145DC Offset: 0x55145DC VA: 0x55145DC
	public bool IsRegionMaskEnabledInCurrentMap() { }

	// RVA: 0x55197B0 Offset: 0x55197B0 VA: 0x55197B0
	public FootstepMaterial QueryFootstepMaterial(Vector3 worldPos) { }

	// RVA: 0x551471C Offset: 0x551471C VA: 0x551471C
	private void LoadRegionMask() { }

	// RVA: 0x551987C Offset: 0x551987C VA: 0x551987C
	public void .ctor() { }

	// RVA: 0x5519978 Offset: 0x5519978 VA: 0x5519978
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class EmoteSoundInstance // TypeDefIndex: 32094
{

	// Fields
	public uint PlayingID; // 0x10
	public readonly HMGPJFPFGNN OwnerID; // 0x18
	public HMGPJFPFGNN FollowLeaderID; // 0x30

	// Methods

	// RVA: 0x55166D4 Offset: 0x55166D4 VA: 0x55166D4
	public void .ctor(HMGPJFPFGNN ownerID) { }
}
