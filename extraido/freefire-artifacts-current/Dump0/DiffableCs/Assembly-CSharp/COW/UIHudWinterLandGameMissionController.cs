// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudWinterLandGameMissionController : UIBaseController, IGameMissionTopEventUI, IGameMissionCountdownUI // TypeDefIndex: 22313
{

	// Fields
	private UIHudWinterLandGameMissionView m_View; // 0xB0
	private UITimeLabelHelper m_TimeLabelHelper; // 0xB8
	private readonly Color ActiveColor; // 0xC0
	private readonly Color DisActiveColor; // 0xD0
	private const string Key_IslandMoveToMid = "T_51_YS_WL_STATE_MOVE_NEW";
	private const string Key_IslandMoveToEnd = "T_51_YS_WL_STATE_MOVE_NEW_2";
	private const string Key_IslandStayingEnd = "T_51_YS_WL_STATE_MOVE_NEW_3";
	private const string Key_IslandDreamTips = "T_51_YS_WL_DREAM_GOOG";
	private const string Key_IslandNightmareTips = "T_51_YS_WL_DREAM_BAD";
	private Nullable<uint> m_IslandState; // 0xE0
	private Nullable<float> m_IslandProgress; // 0xE8
	private float m_UpdateIntervalElapsedTime; // 0xF0

	// Properties
	public bool HasCountdown { get; }

	// Methods

	// RVA: 0x3A2EFF4 Offset: 0x3A2EFF4 VA: 0x3A2EFF4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3A2F0A8 Offset: 0x3A2F0A8 VA: 0x3A2F0A8 Slot: 58
	public bool get_HasCountdown() { }

	// RVA: 0x3A2F194 Offset: 0x3A2F194 VA: 0x3A2F194 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A2F370 Offset: 0x3A2F370 VA: 0x3A2F370 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3A2F618 Offset: 0x3A2F618 VA: 0x3A2F618 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3A2F684 Offset: 0x3A2F684 VA: 0x3A2F684 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3A2F6EC Offset: 0x3A2F6EC VA: 0x3A2F6EC Slot: 57
	public void InitDataOnOpenFromGameMissionUI(object data) { }

	// RVA: 0x3A2F754 Offset: 0x3A2F754 VA: 0x3A2F754 Slot: 56
	public float NeedHeight() { }

	// RVA: 0x3A2F7C8 Offset: 0x3A2F7C8 VA: 0x3A2F7C8
	private void Update() { }

	// RVA: 0x3A2F8B8 Offset: 0x3A2F8B8 VA: 0x3A2F8B8
	private void UpdateByInterval(float deltaTime) { }

	// RVA: 0x3A2F3F8 Offset: 0x3A2F3F8 VA: 0x3A2F3F8
	private void UpdateUIView() { }

	// RVA: 0x3A2FA60 Offset: 0x3A2FA60 VA: 0x3A2FA60
	private float CalIslandProgress(int gameTimeMilliSec, DLNJLHLBPHC islandState, BDDCCHHFOEI islandTimeInfo) { }

	// RVA: 0x3A2FBC4 Offset: 0x3A2FBC4 VA: 0x3A2FBC4
	private void SetIslandProgress(float value) { }

	// RVA: 0x3A2FD0C Offset: 0x3A2FD0C VA: 0x3A2FD0C
	private void SetIslandState(int gameTimeMilliSec, DLNJLHLBPHC islandState, BDDCCHHFOEI islandTimeInfo) { }

	// RVA: 0x3A2F960 Offset: 0x3A2F960 VA: 0x3A2F960
	private void SetTips2ByWinterlandType(GNEMIOCKAOM type) { }

	// RVA: 0x3A30630 Offset: 0x3A30630 VA: 0x3A30630
	public void .ctor() { }

	// RVA: 0x3A306CC Offset: 0x3A306CC VA: 0x3A306CC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3A306D4 Offset: 0x3A306D4 VA: 0x3A306D4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3A306DC Offset: 0x3A306DC VA: 0x3A306DC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x3A306E4 Offset: 0x3A306E4 VA: 0x3A306E4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
