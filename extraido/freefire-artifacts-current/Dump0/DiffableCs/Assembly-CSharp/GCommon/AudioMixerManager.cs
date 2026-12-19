// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class AudioMixerManager : SingletonModule<AudioMixerManager> // TypeDefIndex: 38640
{

	// Fields
	public const int AudioMixerGroup_None = -1;
	public const int AudioMixerGroup_LobbyMusic = 0;
	public const int AudioMixerGroup_Sound = 1;
	public const int AudioMixerGroup_CutScene = 2;
	public const int AudioMixerGroup_ShopShow = 3;
	public const int AudioMixerGroup_ShopShowWithBGM = 4;
	public const int AudioMixerGroup_UI = 5;
	public const int AudioMixerGroup_UI_Motion = 6;
	public const int AudioMixerGroup_UI_Button = 7;
	public const int AudioMixerGroup_UI_Button_Click = 8;
	public const int AudioMixerGroup_UI_Button_ClickAction = 9;
	public const int AudioMixerGroup_UI_Notice = 10;
	public const int AudioMixerGroup_UI_Page = 11;
	public const int AudioMixerGroup_LobbyUserVoice = 12;
	public const int AudioMixerGroup_CharacterVoice = 13;
	public const int AudioMixerGroup_Ingame_CharacterSpecial = 14;
	public const int AudioMixerGroup_Ingame_QucikChat = 15;
	public const int AudioMixerGroup_Parachuting = 16;
	public const int AudioMixerGroup_Parachuting_Flight_Common_Wind = 17;
	public const int AudioMixerGroup_Parachuting_Flight_Engine = 18;
	public const int AudioMixerGroup_Weapon = 19;
	public const int AudioMixerGroup_Weapon_Fire = 20;
	public const int AudioMixerGroup_Weapon_Reload = 21;
	public const int AudioMixerGroup_Ambience = 22;
	public const int AudioMixerGroup_Waiting_Phase_BGM = 23;
	public const int AudioMixerGroup_Waiting_Phase_3P_Player = 24;
	public const int AudioMixerGroup_Waiting_Phase_1P_Player = 25;
	public const int AudioMixerGroup_Waiting_Phase_Open_Door_Wind = 26;
	public const int AudioMixerGroup_Parachuting_Plane_Engine = 27;
	public const int AudioMixerGroup_Lobby_QuickMsg = 28;
	public const int AudioMixerGroup_Player_Action_FootStep_1P = 29;
	public const int AudioMixerGroup_BotAgent_Voice = 30;
	public const int AudioMixerGroup_InGameMusic = 31;
	public const int AudioMixerGroup_Player_Action_FootStep_3P = 32;
	public const int AudioMixerGroup_Emote_Normal_1P = 33;
	public const int AudioMixerGroup_Emote_Normal_3P = 34;
	public const int AudioMixerGroup_Emote_HQ_1P = 35;
	public const int AudioMixerGroup_Emote_HQ_3P = 36;
	public const int AudioMixerGroup_Weapon_Fire_1P = 37;
	public const int AudioMixerGroup_Weapon_Fire_2P = 38;
	public const int AudioMixerGroup_Weapon_Fire_3P = 39;
	public const int AudioMixerSnapshot_Default = 0;
	public const int AudioMixerSnapshot_CutScene = 1;
	public const int AudioMixerSnapshot_ShopShow = 2;
	public const int AudioMixerSnapshot_ShopShowWithBGM = 3;
	public const int AudioMixerSnapshot_GolbalControl_VoCharacters_ReplaceChat = 4;
	public const int AudioMixerSnapshot_Menu01 = 5;
	public const int AudioMixerSnapshot_Menu02 = 6;
	public const int AudioMixerSnapshot_ParachuteConrol_Flight_Slowdown_Normal = 7;
	public const int AudioMixerSnapshot_ParachuteConrol_Flight_Normal = 8;
	public const int AudioMixerSnapshot_ParachuteConrol_Flight_Dive = 9;
	public const int AudioMixerSnapshot_BR_Indoor_Default = 10;
	public const int AudioMixerSnapshot_ParachuteConrol_Flight_With_Plane = 11;
	public const int AudioMixerSnapshot_BR_Waiting_Phase_Normal = 12;
	public const int AudioMixerSnapshot_BR_Waiting_Phase_Open_Door = 13;
	private const int SnapShotCount = 14;
	private static readonly Dictionary<int, string> s_AudioMixerGroupsDict; // 0x0
	private AudioMixer m_Mixer; // 0x18
	private Dictionary<int, AudioMixerGroup> m_Groups; // 0x20
	public AudioMixerGroup AudioMixerGroup_VirtualVoice; // 0x28
	private AudioMixerSnapshot[] m_Snapshots; // 0x30
	private Stack<int> m_BasicSnapshotStack; // 0x38
	private bool m_UseBasicSnapshot; // 0x40
	private EAudioSnapshotPriorityLayer m_CurrentPriorityLayer; // 0x44
	private AudioMixerSnapshot m_CurrentSnapshot; // 0x48
	private int m_NonBasicSnapshotIdx; // 0x50
	private bool m_IsInit; // 0x54
	public const float SnapshotFadeEffectTime = 0.2;
	private readonly Dictionary<AudioResource, AudioMixerManager.RuntimeEffectData> m_EffectData; // 0x58

	// Methods

	// RVA: 0x70FBA14 Offset: 0x70FBA14 VA: 0x70FBA14 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x70FBA74 Offset: 0x70FBA74 VA: 0x70FBA74 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x70FBA78 Offset: 0x70FBA78 VA: 0x70FBA78
	public void DoInit() { }

	// RVA: 0x70FA5F4 Offset: 0x70FA5F4 VA: 0x70FA5F4
	public AudioMixerGroup GetAudioMixerGroup(int groupID) { }

	// RVA: 0x70FC6A8 Offset: 0x70FC6A8 VA: 0x70FC6A8
	public bool IsInGameMixerGroup(int groupID) { }

	// RVA: 0x70FC74C Offset: 0x70FC74C VA: 0x70FC74C
	public bool IsUIMixerGroup(int groupID) { }

	// RVA: 0x70FC75C Offset: 0x70FC75C VA: 0x70FC75C
	public void GetRealBus(EUIAudioSubBusType busType, ref int defaultMixerGroup) { }

	// RVA: 0x70FC768 Offset: 0x70FC768 VA: 0x70FC768
	public void SwitchBusByFaction(SoundInstance_Unity sound, ESoundOwner faction) { }

	// RVA: 0x70FCA04 Offset: 0x70FCA04 VA: 0x70FCA04
	private bool SetSnapshotInternal(int snapshotIdx, float fadeTime = 0.2) { }

	// RVA: 0x70FC5F4 Offset: 0x70FC5F4 VA: 0x70FC5F4
	public void ResetSnapshotStack() { }

	// RVA: 0x70FCCE4 Offset: 0x70FCCE4 VA: 0x70FCCE4
	public void PushBasicSnapshot(int snapshotIdx) { }

	// RVA: 0x70FCE7C Offset: 0x70FCE7C VA: 0x70FCE7C
	public void PopBasicSnapshot() { }

	// RVA: 0x70FCBA8 Offset: 0x70FCBA8 VA: 0x70FCBA8
	public bool SwitchDefault(float fadeTime = 0.2) { }

	// RVA: 0x70FCF20 Offset: 0x70FCF20 VA: 0x70FCF20
	public bool SetSnapshotByPriority(int snapshotIdx, EAudioSnapshotPriorityLayer priorityLayer, float fadeTime = 0.2) { }

	// RVA: 0x70FCF84 Offset: 0x70FCF84 VA: 0x70FCF84
	public bool SwitchCutScene() { }

	// RVA: 0x70FCFE8 Offset: 0x70FCFE8 VA: 0x70FCFE8
	public bool SwitchShopShowNoBGM() { }

	// RVA: 0x70FD050 Offset: 0x70FD050 VA: 0x70FD050
	public bool SwitchShopShowWithBGM() { }

	// RVA: 0x70FD0B8 Offset: 0x70FD0B8 VA: 0x70FD0B8
	public bool SwitchFlightNormal() { }

	// RVA: 0x70FD124 Offset: 0x70FD124 VA: 0x70FD124
	public bool SwitchFlightNormalSlowDown() { }

	// RVA: 0x70FD190 Offset: 0x70FD190 VA: 0x70FD190
	public bool SwitchFlightDive() { }

	// RVA: 0x70FD1FC Offset: 0x70FD1FC VA: 0x70FD1FC
	public bool SwitchFlightWithPlane() { }

	// RVA: 0x70FD268 Offset: 0x70FD268 VA: 0x70FD268
	public bool SwitchBRIndoor() { }

	// RVA: 0x70FD2D4 Offset: 0x70FD2D4 VA: 0x70FD2D4
	public bool SwitchBRWaitingPhaseNormal(float fadeTime = 0.2) { }

	// RVA: 0x70FD334 Offset: 0x70FD334 VA: 0x70FD334
	public bool SwitchBRWaitingPhaseOpenDoor(float fadeTime = 0.2) { }

	// RVA: 0x70FD394 Offset: 0x70FD394 VA: 0x70FD394
	public void SetMixerParameter(string name, float value) { }

	// RVA: 0x70FD4CC Offset: 0x70FD4CC VA: 0x70FD4CC
	public void SetWaitingPhase3PSelfRestrictThres(float thres) { }

	// RVA: 0x70FD730 Offset: 0x70FD730 VA: 0x70FD730
	public void SetWaitingPhaseWindRestrictThres(float thres) { }

	// RVA: 0x70FD9C0 Offset: 0x70FD9C0 VA: 0x70FD9C0
	public void SetEffectPreset(ResourceID effectPresetID, AudioResource audioResource) { }

	// RVA: 0x70FDCD4 Offset: 0x70FDCD4 VA: 0x70FDCD4
	public void RemoveEffectPreset(AudioResource audioResource) { }

	// RVA: 0x70FDE9C Offset: 0x70FDE9C VA: 0x70FDE9C
	public void .ctor() { }

	// RVA: 0x70FDF44 Offset: 0x70FDF44 VA: 0x70FDF44
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RuntimeEffectData // TypeDefIndex: 38639
{

	// Fields
	public readonly ResourceID PresetID; // 0x10
	public readonly AudioSource OriginalSource; // 0x18
	public readonly GameObject PresetPrefab; // 0x20

	// Methods

	// RVA: 0x70FDC7C Offset: 0x70FDC7C VA: 0x70FDC7C
	public void .ctor(ResourceID presetID, GameObject presetPrefab, AudioSource originalSource) { }
}
