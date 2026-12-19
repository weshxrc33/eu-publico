// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudLobbyLWPlayerStateController : UIHudNameBaseController // TypeDefIndex: 17435
{

	// Fields
	private const uint VISIBILITY_STATE_CAMERA_MODE = 268435456;
	private UIHudLobbyLWPlayerStateView m_View; // 0x108
	private HMGPJFPFGNN m_BindPlayerID; // 0x110
	private Player m_BindPlayer; // 0x128
	private UIHudLobbyLWStreakIconController m_StreakIconCtrl; // 0x130
	private ELobbyLWPlayerHudState m_CurrentState; // 0x138
	private AudioPlaybackParams_Unity m_PlayParam; // 0x140
	private uint m_LastStreak; // 0x148
	private const int HP_REFRESH_INTERVAL = 5;

	// Methods

	// RVA: 0x2256844 Offset: 0x2256844 VA: 0x2256844
	public static ResourceID GetResourceID() { }

	// RVA: 0x22568F8 Offset: 0x22568F8 VA: 0x22568F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2256AD8 Offset: 0x2256AD8 VA: 0x2256AD8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2256B98 Offset: 0x2256B98 VA: 0x2256B98 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x2256DC8 Offset: 0x2256DC8 VA: 0x2256DC8 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x2256E28 Offset: 0x2256E28 VA: 0x2256E28 Slot: 57
	protected override bool NeedAutoScaleByDistance() { }

	// RVA: 0x2256E84 Offset: 0x2256E84 VA: 0x2256E84 Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x2256EE0 Offset: 0x2256EE0 VA: 0x2256EE0 Slot: 66
	protected override void LateUpdate() { }

	// RVA: 0x22570D0 Offset: 0x22570D0 VA: 0x22570D0
	private void TryResolveBind() { }

	// RVA: 0x2257534 Offset: 0x2257534 VA: 0x2257534
	public void BindPlayer(HMGPJFPFGNN playerID) { }

	// RVA: 0x22576DC Offset: 0x22576DC VA: 0x22576DC
	public void UnbindPlayer() { }

	// RVA: 0x225736C Offset: 0x225736C VA: 0x225736C
	public void RefreshAll() { }

	// RVA: 0x22579BC Offset: 0x22579BC VA: 0x22579BC
	public void RefreshTeamBg() { }

	// RVA: 0x2257C5C Offset: 0x2257C5C VA: 0x2257C5C
	private uint GetWinStreak() { }

	// RVA: 0x22578B0 Offset: 0x22578B0 VA: 0x22578B0
	private void RefreshStateBySubGame() { }

	// RVA: 0x22577BC Offset: 0x22577BC VA: 0x22577BC
	public void RefreshPlayerName() { }

	// RVA: 0x2257230 Offset: 0x2257230 VA: 0x2257230
	public void RefreshHP() { }

	// RVA: 0x2258020 Offset: 0x2258020 VA: 0x2258020
	public void RefreshStreak(uint streak) { }

	// RVA: 0x2257E80 Offset: 0x2257E80 VA: 0x2257E80
	public void SetState(ELobbyLWPlayerHudState state) { }

	// RVA: 0x2258598 Offset: 0x2258598 VA: 0x2258598
	public ELobbyLWPlayerHudState GetState() { }

	// RVA: 0x22573DC Offset: 0x22573DC VA: 0x22573DC
	private void OnCameraModeVisibilityStateChanged() { }

	// RVA: 0x22585F8 Offset: 0x22585F8 VA: 0x22585F8
	public void .ctor() { }

	// RVA: 0x2258674 Offset: 0x2258674 VA: 0x2258674
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x225867C Offset: 0x225867C VA: 0x225867C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2258684 Offset: 0x2258684 VA: 0x2258684
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x225868C Offset: 0x225868C VA: 0x225868C
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x2258694 Offset: 0x2258694 VA: 0x2258694
	public bool <>iFixBaseProxy_NeedAutoScaleByDistance() { }

	// RVA: 0x225869C Offset: 0x225869C VA: 0x225869C
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }

	// RVA: 0x22586A4 Offset: 0x22586A4 VA: 0x22586A4
	public void <>iFixBaseProxy_LateUpdate() { }
}
