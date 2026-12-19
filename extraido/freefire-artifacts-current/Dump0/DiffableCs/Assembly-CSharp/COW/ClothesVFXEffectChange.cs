// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ClothesVFXEffectChange : MonoBehaviour // TypeDefIndex: 11203
{

	// Fields
	public GameObject residentEffect; // 0x20
	public GameObject triggerEffect; // 0x28
	private VFXCreateHelper m_Helper; // 0x30
	public Animator vfxEffectAnimator; // 0x38
	private UIMaleAvatar m_Avatar; // 0x40
	private uint clothId; // 0x48
	private List<GameObject> m_TriggerEffect; // 0x50
	private List<GameObject> m_ResidentEffect; // 0x58
	public Animator skeletonEffectAnimator; // 0x60
	private bool m_InEditorMode; // 0x68
	private float m_LobbySkeletonStateInterval; // 0x6C
	private const string TRIGGER_PLAY_TRIGGER_EFFECT = "PlayTriggerEffect";
	private const string TRIGGER_PLAY_IDLE_EFFECT = "PlayIdleEffect";
	private const string STATE_SPECIAL = "Special";
	private const string STATE_IDLE = "Idle";
	private const string STATE_SPECIAL_1 = "Special_1";
	private const string STATE_IDLE_1 = "Idle_1";
	private const string TRIGGER_PLAY_SPECIAL = "PlaySpecial";
	private const string TRIGGER_PLAY_IDLE = "PlayIdle";
	private const string TRIGGER_PLAY_SPECIAL_1 = "PlaySpecial1";
	private const string TRIGGER_PLAY_IDLE_1 = "PlayIdle1";
	private const string TRIGGER_DEFAULT = "Default";
	private const string PARAM_FRONT_GAME = "FrontGame";
	private static readonly int s_FrontGameParamHash; // 0x0
	private static readonly string[] s_MultiStateTriggerNames; // 0x8
	private static readonly int[] s_MultiStateTriggerHashes; // 0x10
	private uint[] m_LobbySkeletonSpecialTriggerIDs; // 0x70
	private uint[] m_LobbySkeletonSpecial1TriggerIDs; // 0x78
	private Dictionary<uint, List<GameObject>> m_LobbySkeletonTriggerEffectMap; // 0x80
	private bool m_LobbyAvatar; // 0x88
	private Dictionary<uint, List<GameObject>> m_PrivilegeSkeletonTriggerEffectObjects; // 0x90
	private uint[] m_PrivilegeSkeletonSpecialStateIDs; // 0x98
	private uint[] m_PrivilegeSkeletonSpecial1StateIDs; // 0xA0
	private bool m_IsPrivilegeSkeletonPreview; // 0xA8
	private bool m_PrivilegeSkeletonKeepResidentVisible; // 0xA9
	private bool m_PrivilegeSkeletonUseSecondaryState; // 0xAA
	private static readonly string[] s_LobbySkeletonStateNames; // 0x18
	private uint m_LobbySkeletonStateDelayCallID; // 0xAC
	private Action m_LobbySkeletonStateTimeUpAction; // 0xB0
	private int m_LobbySkeletonStateIndex; // 0xB8
	private bool m_LobbySkeletonStateLoopRunning; // 0xBC
	private const string PRIVILEGE_SKELETON_DEFAULT_STATE = "Default";
	private const int PRIVILEGE_SKELETON_DEFAULT_LAYER = 0;
	private string m_PrivilegeSkeletonCurrentStateName; // 0xC0
	private UIMaleAvatar m_CachedParentAvatar; // 0xC8
	private uint m_CachedSkeletonEffectDataClothId; // 0xD0
	private bool m_CachedSkeletonEffectDataReady; // 0xD4
	private bool m_CachedSkeletonEffectDataHasMultiState; // 0xD5
	private float m_CachedSkeletonEffectDataMultiStateTransTime; // 0xD8
	private uint[] m_CachedSkeletonEffectDataTriggerIDs; // 0xE0
	private uint[] m_CachedSkeletonEffectDataMultiStateTriggerIDs; // 0xE8
	private bool m_HasLastLobbySkeletonActiveTriggerIDs; // 0xF0
	private uint[] m_LastLobbySkeletonActiveTriggerIDs; // 0xF8
	private bool m_HasLastPrivilegeSkeletonActiveStateIDs; // 0x100
	private uint[] m_LastPrivilegeSkeletonActiveStateIDs; // 0x108

	// Methods

	// RVA: 0x42DCA10 Offset: 0x42DCA10 VA: 0x42DCA10
	private void Awake() { }

	// RVA: 0x42DCAD4 Offset: 0x42DCAD4 VA: 0x42DCAD4
	private void OnEnable() { }

	// RVA: 0x42DCC68 Offset: 0x42DCC68 VA: 0x42DCC68
	private void ResetMultiStateRuntimeStateOnEnable() { }

	// RVA: 0x42DD000 Offset: 0x42DD000 VA: 0x42DD000
	private bool ShouldResetMultiStateRuntimeStateOnEnable() { }

	// RVA: 0x42DD5C4 Offset: 0x42DD5C4 VA: 0x42DD5C4
	public void RefreshMultiStateRuntimeStateOnVisible() { }

	// RVA: 0x42DD648 Offset: 0x42DD648 VA: 0x42DD648
	public void ResetMultiStateRuntimeStateBeforeInvisible() { }

	// RVA: 0x42DD6A0 Offset: 0x42DD6A0 VA: 0x42DD6A0
	private void OnDisable() { }

	// RVA: 0x42DD814 Offset: 0x42DD814 VA: 0x42DD814
	private void OnDestroy() { }

	// RVA: 0x42DCF6C Offset: 0x42DCF6C VA: 0x42DCF6C
	private void TryStartLobbySkeletonStateLoop() { }

	// RVA: 0x42DD6F8 Offset: 0x42DD6F8 VA: 0x42DD6F8
	private void StopLobbySkeletonStateLoop() { }

	// RVA: 0x42DE008 Offset: 0x42DE008 VA: 0x42DE008
	public bool GetInEditorMode() { }

	// RVA: 0x42DCE4C Offset: 0x42DCE4C VA: 0x42DCE4C
	private void RefreshFrontGameAnimatorParam(bool frontGame) { }

	// RVA: 0x42DE060 Offset: 0x42DE060 VA: 0x42DE060
	public void PlayTriggerEffectInEditor() { }

	// RVA: 0x42DE0CC Offset: 0x42DE0CC VA: 0x42DE0CC
	public void PlayTriggerEffect(bool changeEffectOnly = false, bool forcePlay = false, bool useSecondaryState = false) { }

	// RVA: 0x42DE6EC Offset: 0x42DE6EC VA: 0x42DE6EC
	public void PlayResidentEffect(bool changeEffectOnly = false, bool useSecondaryState = false, bool isMultiStateSkeletonCloth = false) { }

	// RVA: 0x42DEAE4 Offset: 0x42DEAE4 VA: 0x42DEAE4
	private bool ShouldPlayIngameMultiStateResidentDirectly() { }

	// RVA: 0x42DEB5C Offset: 0x42DEB5C VA: 0x42DEB5C
	public void SetClothId(uint id) { }

	[IDTag(1)]
	// RVA: 0x42DF548 Offset: 0x42DF548 VA: 0x42DF548
	public void SetEffectForPrivilegePreview(List<GameObject> triggerObjs) { }

	[IDTag(0)]
	// RVA: 0x42DF5C4 Offset: 0x42DF5C4 VA: 0x42DF5C4
	public void SetEffectForPrivilegePreview(Dictionary<uint, List<GameObject>> privilegeTriggerEffectObjects, uint[] specialStateIDs, uint[] special1StateIDs, bool useSecondaryState) { }

	// RVA: 0x42E013C Offset: 0x42E013C VA: 0x42E013C
	private void SetResidentEffectActive(bool show) { }

	// RVA: 0x42E03FC Offset: 0x42E03FC VA: 0x42E03FC
	private void SetTriggerEffectActive(bool show) { }

	// RVA: 0x42E05F0 Offset: 0x42E05F0 VA: 0x42E05F0
	public bool IsLobbySkeletonStateLoopRunning() { }

	// RVA: 0x42DD86C Offset: 0x42DD86C VA: 0x42DD86C
	private bool ShouldUseLobbySkeletonStateLoop() { }

	// RVA: 0x42E0648 Offset: 0x42E0648 VA: 0x42E0648
	private void ScheduleNextLobbySkeletonState() { }

	// RVA: 0x42E0744 Offset: 0x42E0744 VA: 0x42E0744
	private void OnLobbySkeletonStateTimeUp() { }

	// RVA: 0x42DD998 Offset: 0x42DD998 VA: 0x42DD998
	private void PlayLobbySkeletonState() { }

	// RVA: 0x42DE4DC Offset: 0x42DE4DC VA: 0x42DE4DC
	private bool TrySetMultiStateTrigger(string stateName) { }

	// RVA: 0x42E09FC Offset: 0x42E09FC VA: 0x42E09FC
	private int GetMultiStateTriggerIndex(string triggerName) { }

	// RVA: 0x42E084C Offset: 0x42E084C VA: 0x42E084C
	private string GetMultiStateTriggerName(string stateName) { }

	// RVA: 0x42DD0DC Offset: 0x42DD0DC VA: 0x42DD0DC
	private void ResetMultiStateTriggers() { }

	// RVA: 0x42DE420 Offset: 0x42DE420 VA: 0x42DE420
	private bool ShouldUseMultiStateTriggerSwitch() { }

	// RVA: 0x42E0B2C Offset: 0x42E0B2C VA: 0x42E0B2C
	public void OnMultiStateSkeletonStateEnter(string stateName) { }

	// RVA: 0x42DD244 Offset: 0x42DD244 VA: 0x42DD244
	private void ApplySkeletonEffectByState(string stateName) { }

	// RVA: 0x42E0C04 Offset: 0x42E0C04 VA: 0x42E0C04
	private void ApplyTriggerSkeletonEffectByState(string stateName) { }

	// RVA: 0x42E0FA8 Offset: 0x42E0FA8 VA: 0x42E0FA8
	private void ApplyResidentSkeletonEffectByState(string stateName) { }

	// RVA: 0x42E12F4 Offset: 0x42E12F4 VA: 0x42E12F4
	private void ApplyLobbySkeletonTriggerEffectByState(string stateName) { }

	// RVA: 0x42DF29C Offset: 0x42DF29C VA: 0x42DF29C
	private void BuildLobbySkeletonTriggerEffectMap(uint id, List<EffectObject> effectObjects) { }

	// RVA: 0x42E1468 Offset: 0x42E1468 VA: 0x42E1468
	private void AddTriggerIDsToMap(uint[] triggerIDs) { }

	// RVA: 0x42E15E0 Offset: 0x42E15E0 VA: 0x42E15E0
	private void AddEffectObjectToList(List<GameObject> list, EffectObject effectObject) { }

	// RVA: 0x42DDAB8 Offset: 0x42DDAB8 VA: 0x42DDAB8
	private void SetLobbySkeletonTriggerEffectsActive(uint[] activeTriggerIDs) { }

	// RVA: 0x42E1A1C Offset: 0x42E1A1C VA: 0x42E1A1C
	private bool ContainsTriggerID(uint[] triggerIDs, uint triggerID) { }

	// RVA: 0x42DF070 Offset: 0x42DF070 VA: 0x42DF070
	private void ResetPrivilegeSkeletonPreviewData() { }

	// RVA: 0x42DF6D8 Offset: 0x42DF6D8 VA: 0x42DF6D8
	private List<GameObject> BuildPrivilegeSkeletonTriggerEffectList(Dictionary<uint, List<GameObject>> privilegeTriggerEffectObjects) { }

	// RVA: 0x42E13F8 Offset: 0x42E13F8 VA: 0x42E13F8
	private uint[] GetActivePrivilegeSkeletonStateIDs() { }

	// RVA: 0x42DFBF0 Offset: 0x42DFBF0 VA: 0x42DFBF0
	private void SetPrivilegeSkeletonTriggerEffectsActive(uint[] activeStateIDs) { }

	// RVA: 0x42DE374 Offset: 0x42DE374 VA: 0x42DE374
	private string GetPrivilegeSkeletonTriggerStateName() { }

	// RVA: 0x42DE950 Offset: 0x42DE950 VA: 0x42DE950
	private string GetPrivilegeSkeletonIdleStateName() { }

	// RVA: 0x42E1208 Offset: 0x42E1208 VA: 0x42E1208
	private uint[] GetPrivilegeSkeletonStateIDsByStateName(string stateName) { }

	// RVA: 0x42E1ACC Offset: 0x42E1ACC VA: 0x42E1ACC
	public void SetPrivilegeSkeletonKeepResidentVisible(bool keepVisible) { }

	// RVA: 0x42E1B2C Offset: 0x42E1B2C VA: 0x42E1B2C
	public void PlayPrivilegeSkeletonDefaultState() { }

	// RVA: 0x42DD3B8 Offset: 0x42DD3B8 VA: 0x42DD3B8
	private bool IsMultiStatePrivilegeSkeletonPreview() { }

	// RVA: 0x42DE65C Offset: 0x42DE65C VA: 0x42DE65C
	private void SetPrivilegeSkeletonCurrentStateName(string stateName) { }

	// RVA: 0x42DE9FC Offset: 0x42DE9FC VA: 0x42DE9FC
	private bool ShouldSkipResidentCrossFadeFromDefault() { }

	// RVA: 0x42DD43C Offset: 0x42DD43C VA: 0x42DD43C
	private bool EnsureSkeletonEffectDataCache(uint id) { }

	// RVA: 0x42DF148 Offset: 0x42DF148 VA: 0x42DF148
	private UIMaleAvatar GetParentAvatar() { }

	// RVA: 0x42E02FC Offset: 0x42E02FC VA: 0x42E02FC
	private static void SetGameObjectActiveIfNeeded(GameObject obj, bool show) { }

	// RVA: 0x42E194C Offset: 0x42E194C VA: 0x42E194C
	private static bool AreTriggerIDSetsEqual(uint[] left, uint[] right) { }

	// RVA: 0x42E1CE0 Offset: 0x42E1CE0 VA: 0x42E1CE0
	public void .ctor() { }

	// RVA: 0x42E1D4C Offset: 0x42E1D4C VA: 0x42E1D4C
	private static void .cctor() { }
}
