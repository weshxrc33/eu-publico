// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINewbiePresetRecommendWindowController : UIPopupWindowController // TypeDefIndex: 22809
{

	// Fields
	private const int DEFAULT_ITEM_COUNT = 3;
	private UINewbiePresetRecommendWindowView m_View; // 0xF0
	private List<UINewbieRecPresetItemController> m_PresetItemList; // 0xF8
	private UIModelLoadout m_ModelLoadout; // 0x100
	private List<NewbiePreset> m_DisplayPresetDataList; // 0x108

	// Methods

	// RVA: 0x3C6F680 Offset: 0x3C6F680 VA: 0x3C6F680
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C6F734 Offset: 0x3C6F734 VA: 0x3C6F734 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C6FF88 Offset: 0x3C6FF88 VA: 0x3C6FF88 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3C7036C Offset: 0x3C7036C VA: 0x3C7036C
	private uint GetCurrentPlayerLevel() { }

	// RVA: 0x3C6FA1C Offset: 0x3C6FA1C VA: 0x3C6FA1C
	private void InitPresetItemList() { }

	// RVA: 0x3C6FFFC Offset: 0x3C6FFFC VA: 0x3C6FFFC
	private void ClearPresetItemList() { }

	// RVA: 0x3C7091C Offset: 0x3C7091C VA: 0x3C7091C
	private void OnCloseBtnClick() { }

	// RVA: 0x3C70980 Offset: 0x3C70980 VA: 0x3C70980
	private void OnConfirmPlanApplied() { }

	// RVA: 0x3C70A2C Offset: 0x3C70A2C VA: 0x3C70A2C
	private void PlayNewbiePresetEquipEffect(int targetPlanIndex) { }

	// RVA: 0x3C70204 Offset: 0x3C70204 VA: 0x3C70204
	private void PlayTrailEffectToEntrance() { }

	// RVA: 0x3C70BB0 Offset: 0x3C70BB0 VA: 0x3C70BB0
	public void .ctor() { }

	// RVA: 0x3C70C3C Offset: 0x3C70C3C VA: 0x3C70C3C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C70C44 Offset: 0x3C70C44 VA: 0x3C70C44
	public void <>iFixBaseProxy_OnUIDestory() { }
}
