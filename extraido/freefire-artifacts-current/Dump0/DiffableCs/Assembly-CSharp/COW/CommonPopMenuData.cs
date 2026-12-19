// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CommonPopMenuData // TypeDefIndex: 20188
{

	// Fields
	public string Text; // 0x10
	public string NewResIcon; // 0x18
	public string SpecialResIcon; // 0x20
	public ResourceID ResIcon; // 0x28
	public Action<object> Callback; // 0x30
	public Action<object> SecondCallback; // 0x38
	public object Ext; // 0x40
	public bool Enabled; // 0x48
	public UINavigationUtil.UINavigationPageType State; // 0x4C
	public bool IsWishList; // 0x50
	public InteractionPopUtil.UIInteractionPoptype PopType; // 0x58

	// Methods

	// RVA: 0x2FAE8D4 Offset: 0x2FAE8D4 VA: 0x2FAE8D4
	public void .ctor(string text = "", Action<object> callback, object ext, bool enable = true, Action<object> secondCallback, UINavigationUtil.UINavigationPageType state = 0) { }
}
