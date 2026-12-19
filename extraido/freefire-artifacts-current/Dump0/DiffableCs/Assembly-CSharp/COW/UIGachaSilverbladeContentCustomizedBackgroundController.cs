// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaSilverbladeContentCustomizedBackgroundController : UIGachaContentCustomizedBackgroundBaseController // TypeDefIndex: 20756
{

	// Fields
	private UIGachaContentCustomizedBackgroundBaseController.BackgroundVFX m_EnterVFX; // 0xF8
	private UIGachaContentCustomizedBackgroundBaseController.BackgroundVFX m_SceneVFX; // 0x100
	private const double ENTER_VFX_LENGTH = 1.47;
	private SilverbladeIdlePresentationController m_IdlePresentation; // 0x108
	private SilverbladeIdlePresentationController.DisplayState m_IdleDisplayState; // 0x110
	private bool m_NeedResetEntryState; // 0x114
	private bool m_IsPlayingEnter; // 0x115
	private bool m_IsPlaybackBlocked; // 0x116
	private bool m_IsSceneInvalid; // 0x117
	private SilverbladeLayeredMusicPlayer m_LayeredMusicPlayer; // 0x118

	// Properties
	public UIGachaContentCustomizedBackgroundBaseController.BackgroundVFX EnterVFX { get; }
	public UIGachaContentCustomizedBackgroundBaseController.BackgroundVFX LoopVFX { get; }

	// Methods

	// RVA: 0x3242010 Offset: 0x3242010 VA: 0x3242010
	public UIGachaContentCustomizedBackgroundBaseController.BackgroundVFX get_EnterVFX() { }

	// RVA: 0x3242068 Offset: 0x3242068 VA: 0x3242068
	public UIGachaContentCustomizedBackgroundBaseController.BackgroundVFX get_LoopVFX() { }

	// RVA: 0x32420C0 Offset: 0x32420C0 VA: 0x32420C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3242174 Offset: 0x3242174 VA: 0x3242174 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3242404 Offset: 0x3242404 VA: 0x3242404 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3242578 Offset: 0x3242578 VA: 0x3242578 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x32426C4 Offset: 0x32426C4 VA: 0x32426C4 Slot: 58
	public override void SetViewData(uint gachaID = 0) { }

	// RVA: 0x3242A90 Offset: 0x3242A90 VA: 0x3242A90 Slot: 62
	public override void ShowVFX(EGachaCustomizedBackgroundVFXType type, int index = 0, bool forceRefresh = false) { }

	// RVA: 0x3242E18 Offset: 0x3242E18 VA: 0x3242E18
	public void SetIdlePlaybackBlocked(bool blocked) { }

	// RVA: 0x3242FBC Offset: 0x3242FBC VA: 0x3242FBC Slot: 59
	protected override void OnMaskBtnClick() { }

	// RVA: 0x3243104 Offset: 0x3243104 VA: 0x3243104 Slot: 60
	protected override void OnVFXShow() { }

	// RVA: 0x324370C Offset: 0x324370C VA: 0x324370C Slot: 61
	protected override void OnVFXHide() { }

	// RVA: 0x3243284 Offset: 0x3243284 VA: 0x3243284
	private bool InitIdlePresentation() { }

	// RVA: 0x32434F8 Offset: 0x32434F8 VA: 0x32434F8
	private void DiscardInvalidScene() { }

	// RVA: 0x3242E94 Offset: 0x3242E94 VA: 0x3242E94
	private void RefreshIdlePlayback() { }

	// RVA: 0x324248C Offset: 0x324248C VA: 0x324248C
	private void PauseIdlePresentation() { }

	// RVA: 0x3242C20 Offset: 0x3242C20 VA: 0x3242C20
	private void HideScene() { }

	// RVA: 0x3242610 Offset: 0x3242610 VA: 0x3242610
	private void ReleaseScene() { }

	// RVA: 0x3243578 Offset: 0x3243578 VA: 0x3243578
	private void PlayLayeredMusic() { }

	// RVA: 0x32421E4 Offset: 0x32421E4 VA: 0x32421E4
	private void StopLayeredMusic(bool restoreBGM) { }

	// RVA: 0x3243780 Offset: 0x3243780 VA: 0x3243780
	private void ConfigureSceneCameraLayering(GameObject sceneGO) { }

	// RVA: 0x3243C7C Offset: 0x3243C7C VA: 0x3243C7C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3243C84 Offset: 0x3243C84 VA: 0x3243C84
	private void <SetViewData>b__18_0() { }

	// RVA: 0x3243C8C Offset: 0x3243C8C VA: 0x3243C8C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3243C94 Offset: 0x3243C94 VA: 0x3243C94
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3243C9C Offset: 0x3243C9C VA: 0x3243C9C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x3243CA4 Offset: 0x3243CA4 VA: 0x3243CA4
	public void <>iFixBaseProxy_ShowVFX(EGachaCustomizedBackgroundVFXType P0, int P1, bool P2) { }
}
