// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanActiveController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 20024
{

	// Fields
	private UIClanActiveView m_View; // 0xB0
	private UIModelClan m_ModelClan; // 0xB8
	private UIModelMall m_ModelMall; // 0xC0
	private List<UIClanActivenessProgressBarItemController> m_ProgressBarList; // 0xC8
	private Dictionary<uint, UIClanActiveWayItemController> m_DicActiveWays; // 0xD0
	public static uint MAX_ACTIVE_WAYNUM; // 0x0
	private const int CLAN_MALL_GUIDE_DEPTH = 19;
	private int m_CurrentWeekNum; // 0xD8

	// Methods

	// RVA: 0x2EBE904 Offset: 0x2EBE904 VA: 0x2EBE904
	public static ResourceID GetResourceID() { }

	// RVA: 0x2EBE9B0 Offset: 0x2EBE9B0 VA: 0x2EBE9B0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2EBF5BC Offset: 0x2EBF5BC VA: 0x2EBF5BC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2EBF620 Offset: 0x2EBF620 VA: 0x2EBF620 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2EBFAB8 Offset: 0x2EBFAB8 VA: 0x2EBFAB8
	private void OnExchangeMallBtnClick() { }

	// RVA: 0x2EBFC04 Offset: 0x2EBFC04 VA: 0x2EBFC04
	private void OnActiveProgressRuleClick() { }

	// RVA: 0x2EBFEBC Offset: 0x2EBFEBC VA: 0x2EBFEBC
	public void ShowClanMallGuide() { }

	// RVA: 0x2EBED6C Offset: 0x2EBED6C VA: 0x2EBED6C
	private void InitLeftCdn() { }

	// RVA: 0x2EBEEC8 Offset: 0x2EBEEC8 VA: 0x2EBEEC8
	private void InitProgressBar() { }

	// RVA: 0x2EBF35C Offset: 0x2EBF35C VA: 0x2EBF35C
	private void InitActiveWay() { }

	// RVA: 0x2EC0544 Offset: 0x2EC0544 VA: 0x2EC0544
	private void RefreshActiveLabel() { }

	// RVA: 0x2EC05EC Offset: 0x2EC05EC VA: 0x2EC05EC
	private void RefreshTimeLabel() { }

	// RVA: 0x2EC06D0 Offset: 0x2EC06D0 VA: 0x2EC06D0 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2EC078C Offset: 0x2EC078C VA: 0x2EC078C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2EC0898 Offset: 0x2EC0898 VA: 0x2EC0898
	public void .ctor() { }

	// RVA: 0x2EC09A4 Offset: 0x2EC09A4 VA: 0x2EC09A4
	private static void .cctor() { }

	// RVA: 0x2EC09F4 Offset: 0x2EC09F4 VA: 0x2EC09F4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2EC09FC Offset: 0x2EC09FC VA: 0x2EC09FC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2EC0A04 Offset: 0x2EC0A04 VA: 0x2EC0A04
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
