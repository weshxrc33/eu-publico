// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICSPeakTournamentTaskRewardItemController : UIBaseController // TypeDefIndex: 17257
{

	// Fields
	private UICSPeakTournamentTaskRewardItemView m_View; // 0xB0
	private UIStandardItemMiniController m_RewardItemCtrl; // 0xB8
	private CSPeakTaskRewardData m_CurData; // 0xC0
	public bool IsSelected; // 0xC8
	private UICSPeakTournamentRankIconController m_RankIconCtrl; // 0xD0
	private GameObject m_AvatarFrameEffect; // 0xD8

	// Properties
	public CSPeakTaskRewardData CurData { get; }

	// Methods

	// RVA: 0x218B150 Offset: 0x218B150 VA: 0x218B150
	public CSPeakTaskRewardData get_CurData() { }

	// RVA: 0x218B4FC Offset: 0x218B4FC VA: 0x218B4FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x218B5B0 Offset: 0x218B5B0 VA: 0x218B5B0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x218B7E4 Offset: 0x218B7E4 VA: 0x218B7E4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x218B848 Offset: 0x218B848 VA: 0x218B848
	private void OnItemButtonClick() { }

	// RVA: 0x2189F10 Offset: 0x2189F10 VA: 0x2189F10
	public void SetViewData(CSPeakTaskRewardData taskRewardData) { }

	// RVA: 0x218AE10 Offset: 0x218AE10 VA: 0x218AE10
	public void UnSelectItem() { }

	// RVA: 0x218A85C Offset: 0x218A85C VA: 0x218A85C
	public void SelectItem() { }

	// RVA: 0x218B92C Offset: 0x218B92C VA: 0x218B92C
	public void .ctor() { }

	// RVA: 0x218B9B4 Offset: 0x218B9B4 VA: 0x218B9B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x218B9BC Offset: 0x218B9BC VA: 0x218B9BC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
