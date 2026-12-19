// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISceneEditItemAttributeLevelObjectSelectorController : UIBaseController // TypeDefIndex: 23386
{

	// Fields
	private UISceneEditItemAttributeLevelObjectSelectorView m_View; // 0xB0
	protected Action<string> m_ValueChangeCallback; // 0xB8
	protected string m_CurValue; // 0xC0
	protected string m_TipKey; // 0xC8

	// Properties
	protected virtual string CurValue { get; set; }

	// Methods

	// RVA: 0x3F53040 Offset: 0x3F53040 VA: 0x3F53040
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F530F4 Offset: 0x3F530F4 VA: 0x3F530F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F533DC Offset: 0x3F533DC VA: 0x3F533DC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3F535E0 Offset: 0x3F535E0 VA: 0x3F535E0 Slot: 56
	protected virtual void set_CurValue(string value) { }

	// RVA: 0x3F53678 Offset: 0x3F53678 VA: 0x3F53678 Slot: 57
	protected virtual string get_CurValue() { }

	// RVA: 0x3F536D8 Offset: 0x3F536D8 VA: 0x3F536D8
	public void InitShowData(ItemEditAttributeUIDataLevelObjectSelector data) { }

	// RVA: 0x3F53BA0 Offset: 0x3F53BA0 VA: 0x3F53BA0
	protected void OnClickHintButton() { }

	// RVA: 0x3F53DC4 Offset: 0x3F53DC4 VA: 0x3F53DC4
	public void RegisetrValueChangeCallback(Action<string> callBack) { }

	// RVA: 0x3F53E34 Offset: 0x3F53E34 VA: 0x3F53E34
	private void OnPickBtnClick() { }

	// RVA: 0x3F540DC Offset: 0x3F540DC VA: 0x3F540DC
	private void OnCancel() { }

	// RVA: 0x3F5413C Offset: 0x3F5413C VA: 0x3F5413C
	private void OnGetEntityChange(SceneEditObjectBase obj) { }

	// RVA: 0x3F53448 Offset: 0x3F53448 VA: 0x3F53448
	private void DeregisterFromGetter() { }

	// RVA: 0x3F5387C Offset: 0x3F5387C VA: 0x3F5387C
	private void OnSelectedLevelObjectChanged() { }

	// RVA: 0x3F542AC Offset: 0x3F542AC VA: 0x3F542AC
	private void UpdateLevelObjectSelection(bool isExisted, string nameKey) { }

	// RVA: 0x3F544A8 Offset: 0x3F544A8 VA: 0x3F544A8
	private void OnClearBtnClick() { }

	// RVA: 0x3F5455C Offset: 0x3F5455C VA: 0x3F5455C
	public void .ctor() { }

	// RVA: 0x3F54604 Offset: 0x3F54604 VA: 0x3F54604
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F5460C Offset: 0x3F5460C VA: 0x3F5460C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
