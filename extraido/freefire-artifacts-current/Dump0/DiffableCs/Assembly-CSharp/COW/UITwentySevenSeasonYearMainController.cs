// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITwentySevenSeasonYearMainController : UISeasonYearMainBaseController // TypeDefIndex: 19027
{

	// Fields
	private UITwentySevenSeasonYearMainView m_View; // 0x100
	private uint m_MainAnimDelayCall; // 0x108
	private uint m_AfterPopAnimDelayCall; // 0x10C
	private uint m_StandIdleAnimDelayCall; // 0x110
	private UIProgressBar[] m_ProgressBars; // 0x118
	[CompilerGenerated]
	private bool <IsMainAnimFinished>k__BackingField; // 0x120
	private UIMaleAvatar m_PlayerAvatar; // 0x128
	private GameObject m_AvatarCamera; // 0x130
	private UIModelAvatar m_ModelAvatar; // 0x138
	private const float ANIM_DELAY_OFFSET = 0.05;
	private const float DEFAULT_ANIM_LENGTH = 1;
	private const float ANIM_LENGTH_THRESHOLD = 1;
	private const int AVATAR_CAMERA_DEPTH = 4;
	private const int PROGRESS_NODE_COUNT = 2;
	private const int DEFAULT_CS_RANK_ID = 20;

	// Properties
	public bool IsMainAnimFinished { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x29FA718 Offset: 0x29FA718 VA: 0x29FA718
	public bool get_IsMainAnimFinished() { }

	[CompilerGenerated]
	// RVA: 0x29FA720 Offset: 0x29FA720 VA: 0x29FA720
	private void set_IsMainAnimFinished(bool value) { }

	// RVA: 0x29FA728 Offset: 0x29FA728 VA: 0x29FA728
	public static ResourceID GetResourceID() { }

	// RVA: 0x29FA7DC Offset: 0x29FA7DC VA: 0x29FA7DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29FAEE0 Offset: 0x29FAEE0 VA: 0x29FAEE0 Slot: 67
	protected override uint GetSeasonYearId() { }

	// RVA: 0x29FAF40 Offset: 0x29FAF40 VA: 0x29FAF40 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x29FB228 Offset: 0x29FB228 VA: 0x29FB228 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x29FB4C8 Offset: 0x29FB4C8 VA: 0x29FB4C8 Slot: 58
	protected override void OnPlayStartAnim(UiSeasonyearPlaystartanimContext ctx) { }

	// RVA: 0x29FB6AC Offset: 0x29FB6AC VA: 0x29FB6AC Slot: 59
	protected override void OnPlaySwitchAnim(uint seasonYearId) { }

	// RVA: 0x29FB8D4 Offset: 0x29FB8D4 VA: 0x29FB8D4 Slot: 61
	protected override void InitProgressDict() { }

	// RVA: 0x29FBBEC Offset: 0x29FBBEC VA: 0x29FBBEC Slot: 63
	protected override void SetHeroicCntAndProgressView() { }

	// RVA: 0x29FC298 Offset: 0x29FC298 VA: 0x29FC298 Slot: 66
	protected override void SetRewardView() { }

	// RVA: 0x29FC6A0 Offset: 0x29FC6A0 VA: 0x29FC6A0 Slot: 60
	protected override void SetPointView() { }

	// RVA: 0x29FC730 Offset: 0x29FC730 VA: 0x29FC730 Slot: 64
	protected override void SetBRHeroicPointsView() { }

	// RVA: 0x29FCDCC Offset: 0x29FCDCC VA: 0x29FCDCC Slot: 65
	protected override void SetCSHeroicPointsView() { }

	// RVA: 0x29FD660 Offset: 0x29FD660 VA: 0x29FD660 Slot: 62
	public override void PlayMainAnim(int animType) { }

	// RVA: 0x29FAE2C Offset: 0x29FAE2C VA: 0x29FAE2C
	private void InitView() { }

	// RVA: 0x29FDA30 Offset: 0x29FDA30 VA: 0x29FDA30
	private void SetCDN() { }

	// RVA: 0x29FD70C Offset: 0x29FD70C VA: 0x29FD70C
	private void PlayPageAnim() { }

	// RVA: 0x29FB0EC Offset: 0x29FB0EC VA: 0x29FB0EC
	private void CancelAnimDelayCalls() { }

	// RVA: 0x29FB2F0 Offset: 0x29FB2F0 VA: 0x29FB2F0
	private void SampleMainPageAnimEnd() { }

	// RVA: 0x29FE6E0 Offset: 0x29FE6E0 VA: 0x29FE6E0
	private void ShowSwitchYearGuide() { }

	// RVA: 0x29FC1C8 Offset: 0x29FC1C8 VA: 0x29FC1C8
	private float GetSegmentFillAmount(uint heroicCnt, uint start, uint end) { }

	// RVA: 0x29FC108 Offset: 0x29FC108 VA: 0x29FC108
	private uint GetFullHeroicCnt() { }

	// RVA: 0x29FB754 Offset: 0x29FB754 VA: 0x29FB754
	public void SetPlayerAvatarVisible(bool visible) { }

	// RVA: 0x29FAAA0 Offset: 0x29FAAA0 VA: 0x29FAAA0
	private void InitAvatarCamera() { }

	// RVA: 0x29FDC6C Offset: 0x29FDC6C VA: 0x29FDC6C
	private void CreatePlayerAvatar() { }

	// RVA: 0x29FE444 Offset: 0x29FE444 VA: 0x29FE444
	private void PlayAvatarEntranceAnim() { }

	// RVA: 0x29FEA50 Offset: 0x29FEA50 VA: 0x29FEA50
	private void SwitchAvatarToIdleAnim() { }

	// RVA: 0x29FE7C0 Offset: 0x29FE7C0 VA: 0x29FE7C0
	private float GetAnimClipLength(ResourceID resId) { }

	// RVA: 0x29FEBEC Offset: 0x29FEBEC VA: 0x29FEBEC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x29FEBF4 Offset: 0x29FEBF4 VA: 0x29FEBF4
	private void <PlayPageAnim>b__34_0() { }

	// RVA: 0x29FECB8 Offset: 0x29FECB8 VA: 0x29FECB8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x29FECC0 Offset: 0x29FECC0 VA: 0x29FECC0
	public uint <>iFixBaseProxy_GetSeasonYearId() { }

	// RVA: 0x29FECC8 Offset: 0x29FECC8 VA: 0x29FECC8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x29FECD0 Offset: 0x29FECD0 VA: 0x29FECD0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x29FECD8 Offset: 0x29FECD8 VA: 0x29FECD8
	public void <>iFixBaseProxy_OnPlayStartAnim(UiSeasonyearPlaystartanimContext P0) { }

	// RVA: 0x29FECE0 Offset: 0x29FECE0 VA: 0x29FECE0
	public void <>iFixBaseProxy_OnPlaySwitchAnim(uint P0) { }

	// RVA: 0x29FECE8 Offset: 0x29FECE8 VA: 0x29FECE8
	public void <>iFixBaseProxy_InitProgressDict() { }

	// RVA: 0x29FECF0 Offset: 0x29FECF0 VA: 0x29FECF0
	public void <>iFixBaseProxy_SetHeroicCntAndProgressView() { }

	// RVA: 0x29FECF8 Offset: 0x29FECF8 VA: 0x29FECF8
	public void <>iFixBaseProxy_SetRewardView() { }

	// RVA: 0x29FED00 Offset: 0x29FED00 VA: 0x29FED00
	public void <>iFixBaseProxy_SetPointView() { }

	// RVA: 0x29FED08 Offset: 0x29FED08 VA: 0x29FED08
	public void <>iFixBaseProxy_SetBRHeroicPointsView() { }

	// RVA: 0x29FED10 Offset: 0x29FED10 VA: 0x29FED10
	public void <>iFixBaseProxy_SetCSHeroicPointsView() { }

	// RVA: 0x29FED18 Offset: 0x29FED18 VA: 0x29FED18
	public void <>iFixBaseProxy_PlayMainAnim(int P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 19026
{

	// Fields
	public UITwentySevenSeasonYearMainController <>4__this; // 0x10
	public int animType; // 0x18

	// Methods

	// RVA: 0x29FB6A4 Offset: 0x29FB6A4 VA: 0x29FB6A4
	public void .ctor() { }

	// RVA: 0x29FED20 Offset: 0x29FED20 VA: 0x29FED20
	internal void <OnPlayStartAnim>b__0() { }
}
