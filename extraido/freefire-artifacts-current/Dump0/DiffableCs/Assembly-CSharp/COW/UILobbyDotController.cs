// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyDotController : UIBaseController // TypeDefIndex: 22536
{

	// Fields
	protected UILobbyDotView m_View; // 0xB0
	public int DotIndex; // 0xB8

	// Methods

	// RVA: 0x3B4E530 Offset: 0x3B4E530 VA: 0x3B4E530
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B4E5DC Offset: 0x3B4E5DC VA: 0x3B4E5DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B4E7C8 Offset: 0x3B4E7C8 VA: 0x3B4E7C8
	public void SetSelected(bool v) { }

	// RVA: 0x3B4E870 Offset: 0x3B4E870 VA: 0x3B4E870
	public void SetWidth(int width) { }

	// RVA: 0x3B4E900 Offset: 0x3B4E900 VA: 0x3B4E900
	public void SetHeight(int height) { }

	// RVA: 0x3B4E990 Offset: 0x3B4E990 VA: 0x3B4E990
	public void SetDepth(int depth) { }

	// RVA: 0x3B4EA28 Offset: 0x3B4EA28 VA: 0x3B4EA28
	public void SetDotSpriteType(UIBasicSprite.Type type) { }

	[IDTag(0)]
	// RVA: 0x3B4EAEC Offset: 0x3B4EAEC VA: 0x3B4EAEC
	public void SetDotSprite(string enable, string disable, bool makePixelPerfect = true) { }

	[IDTag(1)]
	// RVA: 0x3B4EBE8 Offset: 0x3B4EBE8 VA: 0x3B4EBE8
	public void SetDotSprite(UISprite enable, UISprite disable, Vector3 scale) { }

	// RVA: 0x3B4EE0C Offset: 0x3B4EE0C VA: 0x3B4EE0C
	public void SetDotEnableBG(bool isShow) { }

	// RVA: 0x3B4EE80 Offset: 0x3B4EE80 VA: 0x3B4EE80
	public void SetDotColor(Color enableColor, Color disableColor) { }

	// RVA: 0x3B4EF90 Offset: 0x3B4EF90 VA: 0x3B4EF90
	public void .ctor() { }

	// RVA: 0x3B4F018 Offset: 0x3B4F018 VA: 0x3B4F018
	public void <>iFixBaseProxy_OnUIInit() { }
}
