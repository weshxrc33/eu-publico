// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UITipsNormalController : UIBaseController // TypeDefIndex: 23581
{

	// Fields
	private UITipsNormalView m_View; // 0xB0
	private Dictionary<uint, UITipsNormalController.TipsNormalData> m_TipsDict; // 0xB8
	private Dictionary<uint, ResourceID> m_TipsResourceDict; // 0xC0

	// Methods

	// RVA: 0x4038CD4 Offset: 0x4038CD4 VA: 0x4038CD4
	public static ResourceID GetResourceID() { }

	// RVA: 0x4038D80 Offset: 0x4038D80 VA: 0x4038D80 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40393D0 Offset: 0x40393D0 VA: 0x40393D0
	private void AddTipsDict(TipsIconType iconType, GameObject obj, ResourceID resourceID) { }

	// RVA: 0x403962C Offset: 0x403962C VA: 0x403962C
	public void InitTip(TipsIconType iconType, ETipsType tipsType = 0) { }

	// RVA: 0x40399D4 Offset: 0x40399D4 VA: 0x40399D4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4039C14 Offset: 0x4039C14 VA: 0x4039C14
	public void SetTipActive(TipsIconType iconType, bool flag) { }

	// RVA: 0x4039DA8 Offset: 0x4039DA8 VA: 0x4039DA8
	public void OnTipsVisibilityChanged() { }

	// RVA: 0x403A1B0 Offset: 0x403A1B0 VA: 0x403A1B0
	public void ChangeNewIconSizeAndPos(int width, int height, Vector3 Trans) { }

	// RVA: 0x403A3D8 Offset: 0x403A3D8 VA: 0x403A3D8
	public void ChangeNewIconPos(Vector3 Trans) { }

	// RVA: 0x403A4A0 Offset: 0x403A4A0 VA: 0x403A4A0
	public void SetNewIconDepth(int depth) { }

	// RVA: 0x403A638 Offset: 0x403A638 VA: 0x403A638
	public void .ctor() { }

	// RVA: 0x403A744 Offset: 0x403A744 VA: 0x403A744
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x403A74C Offset: 0x403A74C VA: 0x403A74C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class TipsNormalData // TypeDefIndex: 23580
{

	// Fields
	public GameObject m_TipsContainer; // 0x10
	public UITipsButton m_TipsButton; // 0x18
	public ETipsType m_TipsType; // 0x20

	// Methods

	// RVA: 0x4039624 Offset: 0x4039624 VA: 0x4039624
	public void .ctor() { }
}
