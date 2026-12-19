// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITwentySixSeasonYearMainController : UISeasonYearMainBaseController // TypeDefIndex: 19033
{

	// Fields
	private UITwentySixSeasonYearMainView m_View; // 0x100
	private uint m_MainAnimDelayCall; // 0x108
	private uint m_AfterPopAnimDelayCall; // 0x10C
	private uint m_AfterHarkAnimDelayCall; // 0x110
	private uint m_StandIdleAnimDelayCall; // 0x114
	private Animation m_UifxBgAnim; // 0x118
	private UIMaleAvatar m_PlayerAvatar; // 0x120
	private GameObject m_KingChairObj; // 0x128
	private GameObject m_AvatarCamera; // 0x130
	private UIModelAvatar m_ModelAvatar; // 0x138
	private const float CHAIR_DELAY_TIME = 0.05;
	private const float TRANS_MASK_DESTROY_DELAY = 0.4;
	private const float ANIM_DELAY_OFFSET = 0.05;
	private const float DEFAULT_ANIM_LENGTH = 1;
	private const float ANIM_LENGTH_THRESHOLD = 1;
	private const int AVATAR_CAMERA_DEPTH = 4;
	private static readonly Vector3 CAMERA_POSITION; // 0x0
	private static readonly Vector3 AVATAR_POSITION; // 0xC
	private static readonly Vector3 AVATAR_SCALE; // 0x18
	private static readonly Vector3 CHAIR_POSITION; // 0x24
	private static readonly Vector3 CHAIR_ROTATION; // 0x30
	private static readonly Vector3 CHAIR_SCALE; // 0x3C
	private const int PROGRESS_NODE_COUNT = 4;
	private const int DEFAULT_CS_RANK_ID = 20;

	// Methods

	// RVA: 0x2A00694 Offset: 0x2A00694 VA: 0x2A00694
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A00748 Offset: 0x2A00748 VA: 0x2A00748 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A00E80 Offset: 0x2A00E80 VA: 0x2A00E80 Slot: 67
	protected override uint GetSeasonYearId() { }

	// RVA: 0x2A00EE0 Offset: 0x2A00EE0 VA: 0x2A00EE0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2A01230 Offset: 0x2A01230 VA: 0x2A01230 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2A013D8 Offset: 0x2A013D8 VA: 0x2A013D8 Slot: 58
	protected override void OnPlayStartAnim(UiSeasonyearPlaystartanimContext ctx) { }

	// RVA: 0x2A015B0 Offset: 0x2A015B0 VA: 0x2A015B0 Slot: 59
	protected override void OnPlaySwitchAnim(uint seasonYearId) { }

	// RVA: 0x2A017D8 Offset: 0x2A017D8 VA: 0x2A017D8 Slot: 61
	protected override void InitProgressDict() { }

	// RVA: 0x2A00DCC Offset: 0x2A00DCC VA: 0x2A00DCC
	private void InitView() { }

	// RVA: 0x2A01A40 Offset: 0x2A01A40 VA: 0x2A01A40
	private void SetCDN() { }

	// RVA: 0x2A01DE8 Offset: 0x2A01DE8 VA: 0x2A01DE8 Slot: 63
	protected override void SetHeroicCntAndProgressView() { }

	// RVA: 0x2A0214C Offset: 0x2A0214C VA: 0x2A0214C Slot: 66
	protected override void SetRewardView() { }

	// RVA: 0x2A024C8 Offset: 0x2A024C8 VA: 0x2A024C8 Slot: 60
	protected override void SetPointView() { }

	// RVA: 0x2A02558 Offset: 0x2A02558 VA: 0x2A02558 Slot: 64
	protected override void SetBRHeroicPointsView() { }

	// RVA: 0x2A02CD8 Offset: 0x2A02CD8 VA: 0x2A02CD8 Slot: 65
	protected override void SetCSHeroicPointsView() { }

	// RVA: 0x2A035DC Offset: 0x2A035DC VA: 0x2A035DC Slot: 62
	public override void PlayMainAnim(int animType) { }

	// RVA: 0x2A04260 Offset: 0x2A04260 VA: 0x2A04260
	private void PlayPageAndHawkAnim() { }

	// RVA: 0x2A04900 Offset: 0x2A04900 VA: 0x2A04900
	private void DestroyEagleMask() { }

	// RVA: 0x2A04B08 Offset: 0x2A04B08 VA: 0x2A04B08
	private void OnHeroicCntClick() { }

	// RVA: 0x2A04C28 Offset: 0x2A04C28 VA: 0x2A04C28
	private void ShowSwitchYearGuide() { }

	// RVA: 0x2A00A2C Offset: 0x2A00A2C VA: 0x2A00A2C
	private void InitAvatarCamera() { }

	// RVA: 0x2A03698 Offset: 0x2A03698 VA: 0x2A03698
	private void InitChair() { }

	// RVA: 0x2A039D8 Offset: 0x2A039D8 VA: 0x2A039D8
	private void CreatePlayerAvatar() { }

	// RVA: 0x2A01658 Offset: 0x2A01658 VA: 0x2A01658
	public void SetPlayerAvatarVisible(bool visible) { }

	// RVA: 0x2A04D08 Offset: 0x2A04D08 VA: 0x2A04D08
	public void .ctor() { }

	// RVA: 0x2A04D10 Offset: 0x2A04D10 VA: 0x2A04D10
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x2A04D8C Offset: 0x2A04D8C VA: 0x2A04D8C
	private void <PlayPageAndHawkAnim>b__40_0() { }

	[CompilerGenerated]
	// RVA: 0x2A04EE4 Offset: 0x2A04EE4 VA: 0x2A04EE4
	private void <PlayPageAndHawkAnim>b__40_1() { }

	// RVA: 0x2A05084 Offset: 0x2A05084 VA: 0x2A05084
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A0508C Offset: 0x2A0508C VA: 0x2A0508C
	public uint <>iFixBaseProxy_GetSeasonYearId() { }

	// RVA: 0x2A05094 Offset: 0x2A05094 VA: 0x2A05094
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2A0509C Offset: 0x2A0509C VA: 0x2A0509C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2A050A4 Offset: 0x2A050A4 VA: 0x2A050A4
	public void <>iFixBaseProxy_OnPlayStartAnim(UiSeasonyearPlaystartanimContext P0) { }

	// RVA: 0x2A050AC Offset: 0x2A050AC VA: 0x2A050AC
	public void <>iFixBaseProxy_OnPlaySwitchAnim(uint P0) { }

	// RVA: 0x2A050B4 Offset: 0x2A050B4 VA: 0x2A050B4
	public void <>iFixBaseProxy_InitProgressDict() { }

	// RVA: 0x2A050BC Offset: 0x2A050BC VA: 0x2A050BC
	public void <>iFixBaseProxy_SetHeroicCntAndProgressView() { }

	// RVA: 0x2A050C4 Offset: 0x2A050C4 VA: 0x2A050C4
	public void <>iFixBaseProxy_SetRewardView() { }

	// RVA: 0x2A050CC Offset: 0x2A050CC VA: 0x2A050CC
	public void <>iFixBaseProxy_SetPointView() { }

	// RVA: 0x2A050D4 Offset: 0x2A050D4 VA: 0x2A050D4
	public void <>iFixBaseProxy_SetBRHeroicPointsView() { }

	// RVA: 0x2A050DC Offset: 0x2A050DC VA: 0x2A050DC
	public void <>iFixBaseProxy_SetCSHeroicPointsView() { }

	// RVA: 0x2A050E4 Offset: 0x2A050E4 VA: 0x2A050E4
	public void <>iFixBaseProxy_PlayMainAnim(int P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass29_0 // TypeDefIndex: 19032
{

	// Fields
	public UITwentySixSeasonYearMainController <>4__this; // 0x10
	public int animType; // 0x18

	// Methods

	// RVA: 0x2A015A8 Offset: 0x2A015A8 VA: 0x2A015A8
	public void .ctor() { }

	// RVA: 0x2A050EC Offset: 0x2A050EC VA: 0x2A050EC
	internal void <OnPlayStartAnim>b__0() { }
}
