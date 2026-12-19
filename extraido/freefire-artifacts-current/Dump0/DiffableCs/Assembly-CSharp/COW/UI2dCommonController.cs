// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UI2dCommonController : UIBaseController // TypeDefIndex: 19708
{

	// Fields
	private UI2dItemView m_View; // 0xB0
	public bool left; // 0xB8

	// Methods

	// RVA: 0x2CFC51C Offset: 0x2CFC51C VA: 0x2CFC51C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2CFC5C8 Offset: 0x2CFC5C8 VA: 0x2CFC5C8
	public void SetAnchorInspector(UIWidget item, GameObject go, int left, int right, int bottom, int top, float leftOri = 0, float rightOri = 1, float bottomOri = 0, float topOri = 1) { }

	// RVA: 0x2CFC868 Offset: 0x2CFC868 VA: 0x2CFC868 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2CFC9FC Offset: 0x2CFC9FC VA: 0x2CFC9FC
	public void SetCommonDepth(int depth) { }

	// RVA: 0x2CFCA78 Offset: 0x2CFCA78 VA: 0x2CFCA78
	public void setUIdata(CSSharedItemData info, EFrontendUIType type) { }

	// RVA: 0x2CFD970 Offset: 0x2CFD970 VA: 0x2CFD970
	private void SetSPSpriteWithInfo(BaseItemInfo itemInfo, UISprite iconSprite, bool isBigIcon = false) { }

	// RVA: 0x2CFD3A8 Offset: 0x2CFD3A8 VA: 0x2CFD3A8
	private void SetSpriteWithInfo(CSSharedItemData itemInfo, UISprite iconSprite, bool isBigIcon = false) { }

	// RVA: 0x2CFDCEC Offset: 0x2CFDCEC VA: 0x2CFDCEC
	private void SetComposeIcon(UISprite iconSprite, UISprite sprite) { }

	// RVA: 0x2CFE1CC Offset: 0x2CFE1CC VA: 0x2CFE1CC
	public void .ctor() { }

	// RVA: 0x2CFE254 Offset: 0x2CFE254 VA: 0x2CFE254
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass8_0 // TypeDefIndex: 19706
{

	// Fields
	public UISprite iconSprite; // 0x10
	public ResourceID resid2; // 0x18
	public UI2dCommonController <>4__this; // 0x20
	public CSSharedItemData itemInfo; // 0x28

	// Methods

	// RVA: 0x2CFE25C Offset: 0x2CFE25C VA: 0x2CFE25C
	public void .ctor() { }

	// RVA: 0x2CFE264 Offset: 0x2CFE264 VA: 0x2CFE264
	internal void <SetSpriteWithInfo>b__1() { }

	// RVA: 0x2CFE518 Offset: 0x2CFE518 VA: 0x2CFE518
	internal void <SetSpriteWithInfo>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass8_1 // TypeDefIndex: 19707
{

	// Fields
	public UISprite sprite; // 0x10
	public UI2dCommonController.<>c__DisplayClass8_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x2CFE510 Offset: 0x2CFE510 VA: 0x2CFE510
	public void .ctor() { }

	// RVA: 0x2CFE608 Offset: 0x2CFE608 VA: 0x2CFE608
	internal void <SetSpriteWithInfo>b__2() { }
}
