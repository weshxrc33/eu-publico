// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudMatchResultStateMachine // TypeDefIndex: 17797
{

	// Fields
	private Dictionary<int, UIHudMatchResultStateBase> m_States; // 0x10
	private UIHudMatchResultStateBase m_CurrentState; // 0x18
	private MatchStats m_MatchStatsData; // 0x20
	private MatchIncome m_MatchIncomeData; // 0x28
	private bool m_HasShowMVP; // 0x30
	private TeammateStats m_MVPData; // 0x38
	private UIMaleAvatar m_MVPAvatar; // 0x40
	private bool m_IsWin; // 0x48
	private bool m_IsShowInFrontEndScene; // 0x49
	private Camera m_ResultBGCamera; // 0x50
	private Camera m_ResultAvatarCamera; // 0x58
	private Camera m_ResultMVPCamera; // 0x60
	private GameObject m_MVPRoomOB; // 0x68
	private GameObject m_MVPCameraOB; // 0x70
	private UIHudMatchResultStateMachineFinishDelegate fnStateMachineFinish; // 0x78
	private UIHudShowcaseBGRoot m_BgRoot; // 0x80

	// Properties
	private Dictionary<int, UIHudMatchResultStateBase> States { get; }
	public UIHudMatchResultStateBase CurrentState { get; }
	public MatchStats StatsData { get; }
	public MatchIncome IncomeData { get; }
	public bool HasShowMVP { get; set; }
	public TeammateStats MVPData { get; }
	public UIMaleAvatar MVPAvatar { get; }
	public bool IsWin { get; }
	public bool IsShowInFrontEndScene { get; }
	public Camera ResultBGCamera { get; }
	public Camera ResultAvatarCamera { get; }
	public Camera ResultMVPCamera { get; }

	// Methods

	// RVA: 0x244A6A4 Offset: 0x244A6A4 VA: 0x244A6A4
	private Dictionary<int, UIHudMatchResultStateBase> get_States() { }

	// RVA: 0x244A778 Offset: 0x244A778 VA: 0x244A778
	public UIHudMatchResultStateBase get_CurrentState() { }

	// RVA: 0x243DA1C Offset: 0x243DA1C VA: 0x243DA1C
	public MatchStats get_StatsData() { }

	// RVA: 0x243EA78 Offset: 0x243EA78 VA: 0x243EA78
	public MatchIncome get_IncomeData() { }

	// RVA: 0x244A7D8 Offset: 0x244A7D8 VA: 0x244A7D8
	public bool get_HasShowMVP() { }

	// RVA: 0x2446618 Offset: 0x2446618 VA: 0x2446618
	public void set_HasShowMVP(bool value) { }

	// RVA: 0x2446558 Offset: 0x2446558 VA: 0x2446558
	public TeammateStats get_MVPData() { }

	// RVA: 0x24432F8 Offset: 0x24432F8 VA: 0x24432F8
	public UIMaleAvatar get_MVPAvatar() { }

	// RVA: 0x24465B8 Offset: 0x24465B8 VA: 0x24465B8
	public bool get_IsWin() { }

	// RVA: 0x2449BD4 Offset: 0x2449BD4 VA: 0x2449BD4
	public bool get_IsShowInFrontEndScene() { }

	// RVA: 0x24433B8 Offset: 0x24433B8 VA: 0x24433B8
	public Camera get_ResultBGCamera() { }

	// RVA: 0x2443358 Offset: 0x2443358 VA: 0x2443358
	public Camera get_ResultAvatarCamera() { }

	// RVA: 0x244A838 Offset: 0x244A838 VA: 0x244A838
	public Camera get_ResultMVPCamera() { }

	// RVA: 0x244A898 Offset: 0x244A898 VA: 0x244A898
	public void .ctor(MatchStats stats, MatchIncome income) { }

	// RVA: 0x243DCA8 Offset: 0x243DCA8 VA: 0x243DCA8
	public void GoTo(EUIHudMatchResultState state) { }

	// RVA: 0x244B2EC Offset: 0x244B2EC VA: 0x244B2EC
	public void InitData(TeammateStats mvpData, UIMaleAvatar avatar, Camera bgCamera, Camera avatarCamera, bool win, UIHudMatchResultStateMachineFinishDelegate fnFinish, bool isShowInFrontEndScene = false) { }

	// RVA: 0x244B3F4 Offset: 0x244B3F4 VA: 0x244B3F4
	public void InitBgRoot(UIHudShowcaseBGRoot bgRoot) { }

	// RVA: 0x2446B08 Offset: 0x2446B08 VA: 0x2446B08
	public void SetMVPRoomObject(GameObject mvpRoom, GameObject mvpCameraOB) { }

	// RVA: 0x244B5A4 Offset: 0x244B5A4 VA: 0x244B5A4
	public void DestroyMVPRoomObject() { }

	// RVA: 0x2444D1C Offset: 0x2444D1C VA: 0x2444D1C
	public bool CanShowMVP() { }

	// RVA: 0x2449EE0 Offset: 0x2449EE0 VA: 0x2449EE0
	public void EnableResultCamera(bool enable) { }

	// RVA: 0x244A8F8 Offset: 0x244A8F8 VA: 0x244A8F8
	private void InitStates() { }

	// RVA: 0x244B09C Offset: 0x244B09C VA: 0x244B09C
	private void EnterStateMachine() { }

	// RVA: 0x244B1B0 Offset: 0x244B1B0 VA: 0x244B1B0
	private void ExitStateMachine() { }

	// RVA: 0x244B46C Offset: 0x244B46C VA: 0x244B46C
	private void SetHonorChallengeResultBg() { }

	// RVA: 0x244B8B4 Offset: 0x244B8B4 VA: 0x244B8B4
	private void OnHandleStateFinish(int value) { }
}
