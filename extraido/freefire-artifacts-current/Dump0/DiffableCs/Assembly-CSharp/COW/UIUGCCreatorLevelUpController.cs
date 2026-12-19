// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCCreatorLevelUpController : UIPopupWindowController // TypeDefIndex: 23680
{

	// Fields
	private UIUGCCreatorLevelUpView m_View; // 0xF0
	private readonly List<UIUGCCreatorLevelProfileAbilityItemController> m_CacheItemList; // 0xF8
	private UIModelCraftlandProfile m_ModelCraftlandProfile; // 0x100
	private WorkShopCreatorLevel m_WorkShopCreatorLevel; // 0x108
	private uint m_CurrentLevel; // 0x110
	private UIUGCCreatorLevelIconController m_CreatorLevelIconCtrl; // 0x118

	// Methods

	// RVA: 0x408947C Offset: 0x408947C VA: 0x408947C
	public static ResourceID GetResourceID() { }

	// RVA: 0x4089530 Offset: 0x4089530 VA: 0x4089530 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4089870 Offset: 0x4089870 VA: 0x4089870 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x4089A60 Offset: 0x4089A60 VA: 0x4089A60 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4089AC4 Offset: 0x4089AC4 VA: 0x4089AC4
	private void OnConfirmBtnClick() { }

	// RVA: 0x4089B28 Offset: 0x4089B28 VA: 0x4089B28
	private void OnGotoBtnClick() { }

	// RVA: 0x4089D90 Offset: 0x4089D90 VA: 0x4089D90
	private void OnProcessAnimEvt(string data) { }

	// RVA: 0x4089F54 Offset: 0x4089F54 VA: 0x4089F54
	public void SetData(WorkShopCreatorLevel workShopCreatorLevel, uint lastPopupLevel) { }

	// RVA: 0x408A538 Offset: 0x408A538 VA: 0x408A538
	private void RefreshGrid(uint lastPopupLevel) { }

	// RVA: 0x408ABE4 Offset: 0x408ABE4 VA: 0x408ABE4
	private int ComparePrivilegeWeight(WorkshopCreatorPrivilegeWarp a, WorkshopCreatorPrivilegeWarp b) { }

	// RVA: 0x408ACBC Offset: 0x408ACBC VA: 0x408ACBC
	public void .ctor() { }

	// RVA: 0x408AD48 Offset: 0x408AD48 VA: 0x408AD48
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x408AD50 Offset: 0x408AD50 VA: 0x408AD50
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x408AD58 Offset: 0x408AD58 VA: 0x408AD58
	public void <>iFixBaseProxy_OnUIDestory() { }
}
