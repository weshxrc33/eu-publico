// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINewVaultNormalContainerController : UIBaseController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 22868
{

	// Fields
	private UINewVaultNormalContainerView m_View; // 0xB0
	private Func<Transform, UIEasyListItemController> m_funcOpenItemController; // 0xB8
	private Action<UIEasyListItemController> m_FuncCloseItemController; // 0xC0
	private UIModelGroup m_ModelGroup; // 0xC8

	// Methods

	// RVA: 0x3CFA934 Offset: 0x3CFA934 VA: 0x3CFA934
	public static ResourceID GetResourceID() { }

	// RVA: 0x3CFA9E0 Offset: 0x3CFA9E0 VA: 0x3CFA9E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3CFAEEC Offset: 0x3CFAEEC VA: 0x3CFAEEC
	public void SetViewData(Func<Transform, UIEasyListItemController> func, Action<UIEasyListItemController> closeItemCB) { }

	// RVA: 0x3CFAF80 Offset: 0x3CFAF80 VA: 0x3CFAF80
	public UIEasyList GetEasyList() { }

	// RVA: 0x3CFAFE8 Offset: 0x3CFAFE8 VA: 0x3CFAFE8 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3CFB074 Offset: 0x3CFB074 VA: 0x3CFB074 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3CFB108 Offset: 0x3CFB108 VA: 0x3CFB108
	public void ShowAni() { }

	// RVA: 0x3CFACC8 Offset: 0x3CFACC8 VA: 0x3CFACC8
	private void RefreshSetShareLock() { }

	// RVA: 0x3CFB1A4 Offset: 0x3CFB1A4 VA: 0x3CFB1A4
	private void OnRelseaseLockClick() { }

	// RVA: 0x3CFB268 Offset: 0x3CFB268 VA: 0x3CFB268 Slot: 58
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3CFB35C Offset: 0x3CFB35C VA: 0x3CFB35C Slot: 59
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3CFB3E8 Offset: 0x3CFB3E8 VA: 0x3CFB3E8
	public void SetScrollView(float sizeY) { }

	// RVA: 0x3CFB510 Offset: 0x3CFB510 VA: 0x3CFB510
	public void .ctor() { }

	// RVA: 0x3CFB598 Offset: 0x3CFB598 VA: 0x3CFB598
	public void <>iFixBaseProxy_OnUIInit() { }
}
