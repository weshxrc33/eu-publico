// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIFrontEndPreviewUpgradableCallSignController : UIBaseController, IEasyList // TypeDefIndex: 20515
{

	// Fields
	private UIFrontEndPreviewUpgradableCallSignView m_View; // 0xB0
	private bool m_EasyListInited; // 0xB8
	private bool m_IsBannerVariant; // 0xB9
	private GameObject m_SweepLight; // 0xC0
	private const float SweepLightReferenceWidth = 218.2656;
	private static readonly Vector3 SweepLightReferenceCenter; // 0x0
	private const float SweepLightReferenceHeight = 27.2832;
	private const float SweepLightHeight = 4;
	private const string OwnRankHeroicLoc = "T_56_Y_CALLSIGN_MYHEROIC";
	private const string OwnRankMasterLoc = "T_56_Y_CALLSIGN_MYMASTER";

	// Methods

	// RVA: 0x30EB7D8 Offset: 0x30EB7D8 VA: 0x30EB7D8
	public static ResourceID GetResourceID() { }

	// RVA: 0x30EB88C Offset: 0x30EB88C VA: 0x30EB88C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30EBA28 Offset: 0x30EBA28 VA: 0x30EBA28
	public void Refresh(uint itemId) { }

	// RVA: 0x30EC3E0 Offset: 0x30EC3E0 VA: 0x30EC3E0
	public void PlaySweepLight(int rankCnt) { }

	// RVA: 0x30EC91C Offset: 0x30EC91C VA: 0x30EC91C
	private void OnDisable() { }

	// RVA: 0x30EBFA0 Offset: 0x30EBFA0 VA: 0x30EBFA0
	private void DestroySweepLight() { }

	// RVA: 0x30EC97C Offset: 0x30EC97C VA: 0x30EC97C
	public void NotifyStageItemClicked(RankCallsignAwardDesc desc) { }

	// RVA: 0x30EC0B4 Offset: 0x30EC0B4 VA: 0x30EC0B4
	private void RefreshTitle(uint itemId) { }

	// RVA: 0x30EC1A8 Offset: 0x30EC1A8 VA: 0x30EC1A8
	private static RankCallsignAwardDesc FindStageByRankNum(List<RankCallsignAwardDesc> group, uint rankNum) { }

	// RVA: 0x30EC2C8 Offset: 0x30EC2C8 VA: 0x30EC2C8
	private static RankCallsignAwardDesc FindNextStageByRankNum(List<RankCallsignAwardDesc> group, uint rankNum) { }

	// RVA: 0x30ECB04 Offset: 0x30ECB04 VA: 0x30ECB04
	public Transform GetPointTopBody(int rankCnt) { }

	// RVA: 0x30ECCA0 Offset: 0x30ECCA0 VA: 0x30ECCA0
	private static string GetOwnRankLoc(RankCallsignAwardDesc desc) { }

	// RVA: 0x30ECDA0 Offset: 0x30ECDA0 VA: 0x30ECDA0 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x30ECE80 Offset: 0x30ECE80 VA: 0x30ECE80 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x30ECF6C Offset: 0x30ECF6C VA: 0x30ECF6C
	public void .ctor() { }

	// RVA: 0x30ECFF4 Offset: 0x30ECFF4 VA: 0x30ECFF4
	private static void .cctor() { }

	// RVA: 0x30ED04C Offset: 0x30ED04C VA: 0x30ED04C
	public void <>iFixBaseProxy_OnUIInit() { }
}
