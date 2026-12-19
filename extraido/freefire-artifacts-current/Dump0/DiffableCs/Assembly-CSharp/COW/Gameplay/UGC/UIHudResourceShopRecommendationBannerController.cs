// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
[AddComponentMenu("")]
public class UIHudResourceShopRecommendationBannerController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 33521
{

	// Fields
	private UIHudResourceShopRecommendationBannerView m_View; // 0xB0
	private readonly List<UIHudResourceShopRecommendationBannerController.BannerItem> m_CachedItems; // 0xB8
	private int m_CurItemIndex; // 0xC0
	private float m_TimeElapsed; // 0xC4

	// Methods

	// RVA: 0x59AA43C Offset: 0x59AA43C VA: 0x59AA43C
	public static ResourceID GetResourceID() { }

	// RVA: 0x59AA4F0 Offset: 0x59AA4F0 VA: 0x59AA4F0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x59AA734 Offset: 0x59AA734 VA: 0x59AA734
	private void RefreshBanner(List<WorkshopEditorChoiceDesc> dataList) { }

	// RVA: 0x59AB0D0 Offset: 0x59AB0D0 VA: 0x59AB0D0
	private void ClearItems() { }

	// RVA: 0x59AB820 Offset: 0x59AB820 VA: 0x59AB820
	private void OnCenterChild(GameObject centerGo) { }

	// RVA: 0x59AB5BC Offset: 0x59AB5BC VA: 0x59AB5BC
	private void RefreshDot() { }

	// RVA: 0x59AB9D0 Offset: 0x59AB9D0 VA: 0x59AB9D0
	private void Update() { }

	// RVA: 0x59ABC10 Offset: 0x59ABC10 VA: 0x59ABC10 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x59ABD08 Offset: 0x59ABD08 VA: 0x59ABD08 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x59ABDA0 Offset: 0x59ABDA0 VA: 0x59ABDA0 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x59ABE10 Offset: 0x59ABE10 VA: 0x59ABE10
	public void .ctor() { }

	// RVA: 0x59ABEC8 Offset: 0x59ABEC8 VA: 0x59ABEC8
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class BannerItem // TypeDefIndex: 33517
{

	// Fields
	public int Index; // 0x10
	public UIHudResourceShopRecommendationBannerItemController Controller; // 0x18
	public GameObject DotGo; // 0x20
	public UISprite DotSprite; // 0x28

	// Methods

	// RVA: 0x59AB3A0 Offset: 0x59AB3A0 VA: 0x59AB3A0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 33518
{

	// Fields
	public static readonly UIHudResourceShopRecommendationBannerController.<>c <>9; // 0x0
	public static Comparison<WorkshopEditorChoiceDesc> <>9__7_0; // 0x8

	// Methods

	// RVA: 0x59ABED0 Offset: 0x59ABED0 VA: 0x59ABED0
	private static void .cctor() { }

	// RVA: 0x59ABF34 Offset: 0x59ABF34 VA: 0x59ABF34
	public void .ctor() { }

	// RVA: 0x59ABF3C Offset: 0x59ABF3C VA: 0x59ABF3C
	internal int <RefreshBanner>b__7_0(WorkshopEditorChoiceDesc a, WorkshopEditorChoiceDesc b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 33519
{

	// Fields
	public int nextIndex; // 0x10

	// Methods

	// RVA: 0x59ABC08 Offset: 0x59ABC08 VA: 0x59ABC08
	public void .ctor() { }

	// RVA: 0x59ABF68 Offset: 0x59ABF68 VA: 0x59ABF68
	internal bool <Update>b__0(UIHudResourceShopRecommendationBannerController.BannerItem e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 33520
{

	// Fields
	public GameObject centerGo; // 0x10

	// Methods

	// RVA: 0x59AB9C8 Offset: 0x59AB9C8 VA: 0x59AB9C8
	public void .ctor() { }

	// RVA: 0x59ABF8C Offset: 0x59ABF8C VA: 0x59ABF8C
	internal bool <OnCenterChild>b__0(UIHudResourceShopRecommendationBannerController.BannerItem e) { }
}
