// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UIHudSceneEditCustomAttributeSubTab : MonoBehaviour // TypeDefIndex: 33504
{

	// Fields
	public UIButton BtnSubTab; // 0x20
	public UILabel LabelSubTab; // 0x28
	public UIColor TabColor; // 0x30
	public long Type; // 0x38
	public InspectorCraftlandConfig_Default Config; // 0x40
	public string NameKey; // 0x48
	public Action<UIHudSceneEditCustomAttributeSubTab> OnSelect; // 0x50
	public UIHudSceneEditCustomAttributeMainTab MainTab; // 0x58

	// Methods

	// RVA: 0x599A968 Offset: 0x599A968 VA: 0x599A968
	public void SetViewData(long type, Action<UIHudSceneEditCustomAttributeSubTab> onSelect, UIHudSceneEditCustomAttributeMainTab mainTab, string labelName) { }

	// RVA: 0x599B3D8 Offset: 0x599B3D8 VA: 0x599B3D8
	public void SetSelected(bool selected) { }

	// RVA: 0x59A0288 Offset: 0x59A0288 VA: 0x59A0288
	private void OnSubTabClick() { }

	// RVA: 0x59A0308 Offset: 0x59A0308 VA: 0x59A0308
	public void .ctor() { }
}
