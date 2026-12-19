// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanActivenessProgressBarItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 20030
{

	// Fields
	private UIClanActivenessProgressBarItemView m_View; // 0xB0
	private uint m_LeftNodeValue; // 0xB8
	private uint m_RightNodeValue; // 0xBC
	private uint m_MyActivenessValue; // 0xC0
	private ClientClanActivenessAwardDesc m_Desc; // 0xC8
	private UIStandardItemMiniController m_AwardCtrl; // 0xD0
	private AwardDesc m_AwardDesc; // 0xD8
	private UIModelClan m_ModelClan; // 0xE0
	private UIProgressBar m_ProgressBar; // 0xE8
	private UILabel m_ProgressLabel; // 0xF0
	private UIButton m_ProgressAwardBtn; // 0xF8
	private GameObject m_RewardGetEffect; // 0x100
	private GameObject m_Thumb; // 0x108
	private GameObject m_ActiveThumb; // 0x110

	// Methods

	// RVA: 0x2EC7BC0 Offset: 0x2EC7BC0 VA: 0x2EC7BC0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2EC7C6C Offset: 0x2EC7C6C VA: 0x2EC7C6C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2EC7E7C Offset: 0x2EC7E7C VA: 0x2EC7E7C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2EC0248 Offset: 0x2EC0248 VA: 0x2EC0248
	public void SetViewData(ClientClanActivenessAwardDesc desc, uint leftValue) { }

	// RVA: 0x2EBF9C8 Offset: 0x2EBF9C8 VA: 0x2EBF9C8
	public void RefreshData() { }

	// RVA: 0x2EC7FE0 Offset: 0x2EC7FE0 VA: 0x2EC7FE0
	private void RefreshProgressBar() { }

	// RVA: 0x2EC87DC Offset: 0x2EC87DC VA: 0x2EC87DC
	private void InstantThumbVfx() { }

	// RVA: 0x2EC8108 Offset: 0x2EC8108 VA: 0x2EC8108
	private void SetProgressAward() { }

	// RVA: 0x2EC8448 Offset: 0x2EC8448 VA: 0x2EC8448
	private void RefreshProgressAwardInfo() { }

	// RVA: 0x2EC8394 Offset: 0x2EC8394 VA: 0x2EC8394
	private void UpdateMyActiveness() { }

	// RVA: 0x2EC8AC8 Offset: 0x2EC8AC8 VA: 0x2EC8AC8
	private void OnAwardClicked() { }

	// RVA: 0x2EC8E7C Offset: 0x2EC8E7C VA: 0x2EC8E7C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2EC8F08 Offset: 0x2EC8F08 VA: 0x2EC8F08 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2EC8FD8 Offset: 0x2EC8FD8 VA: 0x2EC8FD8
	public void .ctor() { }

	// RVA: 0x2EC9060 Offset: 0x2EC9060 VA: 0x2EC9060
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2EC9068 Offset: 0x2EC9068 VA: 0x2EC9068
	public void <>iFixBaseProxy_OnUIDestory() { }
}
