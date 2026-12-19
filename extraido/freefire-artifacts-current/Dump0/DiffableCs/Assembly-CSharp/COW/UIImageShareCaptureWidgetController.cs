// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIImageShareCaptureWidgetController : UIBaseController // TypeDefIndex: 22332
{

	// Fields
	private UIImageShareCaptureWidgetView m_View; // 0xB0
	private UIBRRankIconController m_BRRankIconController; // 0xB8
	private UICSRankIconController m_CSRankIconController; // 0xC0
	private GameObject m_PrimeAvatarFrame; // 0xC8
	private ResourceID m_AvatarFrameRes; // 0xD0
	private UIPrivilegeIconController m_PrivilegeIconController; // 0xD8

	// Methods

	// RVA: 0x3A3E410 Offset: 0x3A3E410 VA: 0x3A3E410
	public static ResourceID GetResourceID() { }

	// RVA: 0x3A3E4BC Offset: 0x3A3E4BC VA: 0x3A3E4BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A3E638 Offset: 0x3A3E638 VA: 0x3A3E638
	private void UpdatePlayerBasicInfo(EShareLadderIconType iconType) { }

	// RVA: 0x3A3EB18 Offset: 0x3A3EB18 VA: 0x3A3EB18
	private void RefreshPrimeAvatarFrame(BaseProfileInfo profile, Transform parent) { }

	// RVA: 0x3A3EFB4 Offset: 0x3A3EFB4 VA: 0x3A3EFB4
	private void RefreshPrimeBadge(Transform parent, bool vertical = false) { }

	// RVA: 0x3A3F9C8 Offset: 0x3A3F9C8 VA: 0x3A3F9C8
	private void SetPrivilegeIcon(uint mainType, uint subType, Transform parent) { }

	[IDTag(1)]
	// RVA: 0x3A3F30C Offset: 0x3A3F30C VA: 0x3A3F30C
	private void UpdateBanner(uint bannerId) { }

	[IDTag(0)]
	// RVA: 0x3A3FD34 Offset: 0x3A3FD34 VA: 0x3A3FD34
	public void UpdateBanner(BannerData bannerdata) { }

	// RVA: 0x3A3FED4 Offset: 0x3A3FED4 VA: 0x3A3FED4
	private void UpdatePlayerBasicInfo_P() { }

	[IDTag(1)]
	// RVA: 0x3A402D0 Offset: 0x3A402D0 VA: 0x3A402D0
	private void UpdateBanner_P(uint bannerId) { }

	[IDTag(0)]
	// RVA: 0x3A403D4 Offset: 0x3A403D4 VA: 0x3A403D4
	public void UpdateBanner_P(BannerData bannerdata) { }

	// RVA: 0x3A40574 Offset: 0x3A40574 VA: 0x3A40574
	public void SetTarget(GameObject target, bool hasTopBar, bool hasLeftBar, bool isLandScape, float logoScale, EShareLadderIconType icontype = 0, EShareFFLogoAnchorPos ffLogoAnchorPos = 1, uint brSeasonId = 0, uint csSeasonId = 0, bool isProfileInfo = false) { }

	// RVA: 0x3A40F2C Offset: 0x3A40F2C VA: 0x3A40F2C
	public void UpdateSpecialLogo(string logoResource, bool isLandSpace, Vector3 adjustPosition, int adjustWidth = 0, int adjustHeight = 0, EShareFFLogoAnchorPos ffLogoAnchorPos = 1) { }

	// RVA: 0x3A411B0 Offset: 0x3A411B0 VA: 0x3A411B0
	public void HideFFLogo() { }

	// RVA: 0x3A40950 Offset: 0x3A40950 VA: 0x3A40950
	private void UpdateFFLogoPos(bool isLeft) { }

	// RVA: 0x3A40A98 Offset: 0x3A40A98 VA: 0x3A40A98
	private void UpdateSeasonInfo(uint brSeasonId = 0, uint csSeasonId = 0) { }

	// RVA: 0x3A412E4 Offset: 0x3A412E4 VA: 0x3A412E4
	public GameObject GetLeftTopBg() { }

	// RVA: 0x3A4134C Offset: 0x3A4134C VA: 0x3A4134C
	public GameObject GetLeftBottomBg() { }

	// RVA: 0x3A3F6EC Offset: 0x3A3F6EC VA: 0x3A3F6EC
	private void SetCSUIwithScore(int rank, int rankpoint, int peakRankPos) { }

	// RVA: 0x3A3F410 Offset: 0x3A3F410 VA: 0x3A3F410
	public void SetBRUIwithScore(int rank, int rankpoint, uint peakRankPos) { }

	// RVA: 0x3A413B4 Offset: 0x3A413B4 VA: 0x3A413B4
	public void SetUIDLabelVisible(bool isVisible) { }

	// RVA: 0x3A4143C Offset: 0x3A4143C VA: 0x3A4143C
	public void .ctor() { }

	// RVA: 0x3A414C4 Offset: 0x3A414C4 VA: 0x3A414C4
	public void <>iFixBaseProxy_OnUIInit() { }
}
