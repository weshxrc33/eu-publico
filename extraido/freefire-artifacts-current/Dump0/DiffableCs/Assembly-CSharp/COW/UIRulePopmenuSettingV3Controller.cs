// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIRulePopmenuSettingV3Controller : UIBaseController // TypeDefIndex: 18578
{

	// Fields
	private UIRulePopmenuSettingV3View m_View; // 0xB0
	public CPopMenuData Data; // 0xB8
	public UIModeEditGeneralComponentHelper GeneralHelper; // 0xC0
	private UIPopMenuSmallControler m_PopMenu; // 0xC8
	private List<PopMenuData> m_PopMenuList; // 0xD0
	private string m_CurrentSelection; // 0xD8
	private Action m_ValueChangeCallback; // 0xE0
	private FieldInfo m_FieldInfo; // 0xE8

	// Methods

	// RVA: 0x280FB50 Offset: 0x280FB50 VA: 0x280FB50
	public static ResourceID GetResourceID() { }

	// RVA: 0x280FBFC Offset: 0x280FBFC VA: 0x280FBFC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x280FE30 Offset: 0x280FE30 VA: 0x280FE30 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x280FE94 Offset: 0x280FE94 VA: 0x280FE94 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x280FEF8 Offset: 0x280FEF8 VA: 0x280FEF8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x28100AC Offset: 0x28100AC VA: 0x28100AC
	protected void OnEnable() { }

	// RVA: 0x281058C Offset: 0x281058C VA: 0x281058C
	public void SetViewData(CPopMenuData data, float width, int index, UIModeEditGeneralComponentHelper parentGeneralHelper) { }

	// RVA: 0x2810CA0 Offset: 0x2810CA0 VA: 0x2810CA0
	private void GeneratePopList() { }

	// RVA: 0x2810F90 Offset: 0x2810F90 VA: 0x2810F90 Slot: 56
	protected virtual void SelectItemCallback(object data) { }

	// RVA: 0x2810144 Offset: 0x2810144 VA: 0x2810144
	private void SetValue(int newValue) { }

	// RVA: 0x28113AC Offset: 0x28113AC VA: 0x28113AC
	private int GetValueAsIndex() { }

	// RVA: 0x28114A8 Offset: 0x28114A8 VA: 0x28114A8
	private int CheckAndFixIndex(int index) { }

	// RVA: 0x2811560 Offset: 0x2811560 VA: 0x2811560
	public void SetOffset(Vector3 offset) { }

	// RVA: 0x2811628 Offset: 0x2811628 VA: 0x2811628
	public void SetValueChangeCallback(Action callback) { }

	// RVA: 0x2811098 Offset: 0x2811098 VA: 0x2811098
	private void Log() { }

	// RVA: 0x28103F8 Offset: 0x28103F8 VA: 0x28103F8
	protected void OnValueChanged() { }

	// RVA: 0x2811698 Offset: 0x2811698 VA: 0x2811698
	protected void OnValueChangedWithCallback() { }

	// RVA: 0x28101EC Offset: 0x28101EC VA: 0x28101EC
	protected void OnItemsChanged() { }

	// RVA: 0x281171C Offset: 0x281171C VA: 0x281171C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x28117D4 Offset: 0x28117D4 VA: 0x28117D4
	private bool <GetValueAsIndex>b__18_0(CPopMenuData.PopMenuItem item) { }

	// RVA: 0x281183C Offset: 0x281183C VA: 0x281183C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2811844 Offset: 0x2811844 VA: 0x2811844
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x281184C Offset: 0x281184C VA: 0x281184C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2811854 Offset: 0x2811854 VA: 0x2811854
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
