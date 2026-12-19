// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudHippoCrisiMainWeaponController : UIHudHippoCrisisEquipmentBaseController // TypeDefIndex: 21465
{

	// Fields
	private UIHudHippoCrisiMainWeaponView m_View; // 0x150
	private JLKLCBKGBAO m_WeaponConfigData; // 0x158
	private Dictionary<int, Transform> AttachmentPosDic; // 0x160
	private Dictionary<int, UIHudHippoCrisisWeaponSlotItemController> AttachmentCtrlDic; // 0x168
	private UIModelHippoCrisis m_ModelHippoCrisis; // 0x170
	private EDragReleaseResponseAreaType m_AreaType; // 0x178
	private CHJDJHMPOJG m_ItemData; // 0x180

	// Methods

	// RVA: 0x35AC87C Offset: 0x35AC87C VA: 0x35AC87C
	public static ResourceID GetResourceID() { }

	// RVA: 0x35AC928 Offset: 0x35AC928 VA: 0x35AC928 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x35ACDBC Offset: 0x35ACDBC VA: 0x35ACDBC Slot: 63
	public override void SetData(EHippoCrisisEquipmentSlot slot, IHippoCrisisBackPackItemUIData data, EDragReleaseResponseAreaType areaType) { }

	// RVA: 0x35ADB24 Offset: 0x35ADB24 VA: 0x35ADB24
	private void RefreshAmmoLabel() { }

	// RVA: 0x35AD1F8 Offset: 0x35AD1F8 VA: 0x35AD1F8
	public void CreateSlotItemCtrls() { }

	// RVA: 0x35AD94C Offset: 0x35AD94C VA: 0x35AD94C
	public void RefreshUI() { }

	// RVA: 0x35AE350 Offset: 0x35AE350 VA: 0x35AE350
	public UIWidget GetDragWidget() { }

	// RVA: 0x35AE3B8 Offset: 0x35AE3B8 VA: 0x35AE3B8
	public void RefreshAttachBreathVFX(IHippoCrisisBackPackItemUIData dragData, bool v) { }

	// RVA: 0x35AE6A0 Offset: 0x35AE6A0 VA: 0x35AE6A0
	public void .ctor() { }

	// RVA: 0x35AE72C Offset: 0x35AE72C VA: 0x35AE72C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x35AE734 Offset: 0x35AE734 VA: 0x35AE734
	public void <>iFixBaseProxy_SetData(EHippoCrisisEquipmentSlot P0, IHippoCrisisBackPackItemUIData P1, EDragReleaseResponseAreaType P2) { }
}
