// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIFrontEndPreviewUpgradableCallSignItemController : UIEasyListItemController // TypeDefIndex: 20517
{

	// Fields
	private UIFrontEndPreviewUpgradableCallSignItemView m_View; // 0xC8
	private RankCallsignAwardStageItemData m_StageData; // 0xD0
	private UIStandardItemMiniController m_ItemCtrl; // 0xD8
	private const string RequiredRankNumLoc = "T_56_Y_CALLSIGN_NUM";

	// Properties
	public GameObject FrontGround { get; }
	public Transform PointTopHead { get; }
	public Transform PointTopBody { get; }

	// Methods

	// RVA: 0x30ED0BC Offset: 0x30ED0BC VA: 0x30ED0BC
	public static ResourceID GetResourceID() { }

	// RVA: 0x30EC8AC Offset: 0x30EC8AC VA: 0x30EC8AC
	public GameObject get_FrontGround() { }

	// RVA: 0x30EC844 Offset: 0x30EC844 VA: 0x30EC844
	public Transform get_PointTopHead() { }

	// RVA: 0x30ECC30 Offset: 0x30ECC30 VA: 0x30ECC30
	public Transform get_PointTopBody() { }

	// RVA: 0x30ED170 Offset: 0x30ED170 VA: 0x30ED170 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30ED440 Offset: 0x30ED440 VA: 0x30ED440 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x30ED9B8 Offset: 0x30ED9B8 VA: 0x30ED9B8
	private void RefreshRankIcon(RankCallsignAwardDesc desc) { }

	// RVA: 0x30ED8B0 Offset: 0x30ED8B0 VA: 0x30ED8B0
	private void RefreshProgressBarState(RankCallsignAwardStageItemData stageData) { }

	// RVA: 0x30EDB78 Offset: 0x30EDB78 VA: 0x30EDB78
	private void OnItemButtonClick() { }

	// RVA: 0x30EDCC4 Offset: 0x30EDCC4 VA: 0x30EDCC4
	public void .ctor() { }

	// RVA: 0x30EDCCC Offset: 0x30EDCCC VA: 0x30EDCCC
	public void <>iFixBaseProxy_OnUIInit() { }
}
