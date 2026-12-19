// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UIHudSceneEditCustomAttributeMainTab : MonoBehaviour // TypeDefIndex: 33503
{

	// Fields
	public UIButton BtnMainTab; // 0x20
	public UILabel LabelMainTab; // 0x28
	public UISprite SpriteCollapsed; // 0x30
	public UITable TableSubTab; // 0x38
	public UISprite SelectedSprite; // 0x40
	public UISprite UnselectedSprite; // 0x48
	public Action<UIHudSceneEditCustomAttributeMainTab> OnClick; // 0x50
	[CompilerGenerated]
	private bool <IsExpand>k__BackingField; // 0x58
	[CompilerGenerated]
	private string <Title>k__BackingField; // 0x60

	// Properties
	public bool IsExpand { get; set; }
	public string Title { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x59A01F4 Offset: 0x59A01F4 VA: 0x59A01F4
	public bool get_IsExpand() { }

	[CompilerGenerated]
	// RVA: 0x59A01FC Offset: 0x59A01FC VA: 0x59A01FC
	private void set_IsExpand(bool value) { }

	[CompilerGenerated]
	// RVA: 0x59A0204 Offset: 0x59A0204 VA: 0x59A0204
	public string get_Title() { }

	[CompilerGenerated]
	// RVA: 0x59A020C Offset: 0x59A020C VA: 0x59A020C
	private void set_Title(string value) { }

	// RVA: 0x599A0C4 Offset: 0x599A0C4 VA: 0x599A0C4
	public void SetViewData(string title, Action<UIHudSceneEditCustomAttributeMainTab> onClick) { }

	// RVA: 0x59A0214 Offset: 0x59A0214 VA: 0x59A0214
	private void OnExpand() { }

	// RVA: 0x5998F24 Offset: 0x5998F24 VA: 0x5998F24
	public void SetExpand(bool isExpand) { }

	// RVA: 0x59A0280 Offset: 0x59A0280 VA: 0x59A0280
	public void .ctor() { }
}
