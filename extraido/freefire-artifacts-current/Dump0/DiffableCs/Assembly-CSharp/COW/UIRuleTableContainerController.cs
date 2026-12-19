// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIRuleTableContainerController : UIBaseController // TypeDefIndex: 18584
{

	// Fields
	private UIRuleTableContainerView m_View; // 0xB0
	public CTableContainerData Data; // 0xB8
	public Action DimensionsChanged; // 0xC0
	public int OriginalHeight; // 0xC8
	public int SelfPaddingY; // 0xCC
	public bool AutoBgExtension; // 0xD0
	public int CustomBgExtension; // 0xD4
	public bool ShouldRepostion; // 0xD8
	protected UIModeEditGeneralComponentHelper m_GeneralHelper; // 0xE0
	protected List<Transform> m_Components; // 0xE8
	protected float m_Width; // 0xF0
	protected float m_ChildWidth; // 0xF4
	protected float m_ExtendedHeight; // 0xF8

	// Methods

	// RVA: 0x2818C40 Offset: 0x2818C40 VA: 0x2818C40
	public static ResourceID GetResourceID() { }

	// RVA: 0x2816B90 Offset: 0x2816B90 VA: 0x2816B90 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2816DF4 Offset: 0x2816DF4 VA: 0x2816DF4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2816EE4 Offset: 0x2816EE4 VA: 0x2816EE4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2816FA8 Offset: 0x2816FA8 VA: 0x2816FA8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2818CEC Offset: 0x2818CEC VA: 0x2818CEC
	public void ShowTutorial() { }

	// RVA: 0x2818E14 Offset: 0x2818E14 VA: 0x2818E14
	public void OnShowTutorialHandler() { }

	// RVA: 0x28170D8 Offset: 0x28170D8 VA: 0x28170D8
	public void SetViewData(CTableContainerData data, float width, float height, UIModeEditGeneralComponentHelper parentGeneralHelper) { }

	// RVA: 0x28183D0 Offset: 0x28183D0 VA: 0x28183D0 Slot: 56
	protected virtual UIBaseController BuildChildComponent(Transform container, IModeEditComponentData data) { }

	// RVA: 0x2819254 Offset: 0x2819254 VA: 0x2819254
	public void AddDimensionsChanged(Action callback) { }

	// RVA: 0x28199CC Offset: 0x28199CC VA: 0x28199CC
	public void AddEnableChanged(Action callback) { }

	// RVA: 0x2819A4C Offset: 0x2819A4C VA: 0x2819A4C
	protected void Reposition() { }

	// RVA: 0x2818F20 Offset: 0x2818F20 VA: 0x2818F20
	public void RecalculateHeight() { }

	// RVA: 0x2819AB0 Offset: 0x2819AB0 VA: 0x2819AB0
	private void LateUpdate() { }

	// RVA: 0x2818274 Offset: 0x2818274 VA: 0x2818274
	public void .ctor() { }

	// RVA: 0x2819B6C Offset: 0x2819B6C VA: 0x2819B6C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2819B74 Offset: 0x2819B74 VA: 0x2819B74
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2819B7C Offset: 0x2819B7C VA: 0x2819B7C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2819B84 Offset: 0x2819B84 VA: 0x2819B84
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
