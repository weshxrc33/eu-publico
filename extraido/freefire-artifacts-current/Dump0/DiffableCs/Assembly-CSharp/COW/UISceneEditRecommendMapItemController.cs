// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UISceneEditRecommendMapItemController : UIBaseController // TypeDefIndex: 23394
{

	// Fields
	private SceneEditSlotInfo m_SlotInfo; // 0xB0
	private UISceneEditRecommendMapItemView m_View; // 0xB8
	private UISceneEditRecommendMapItemController.ERecType m_RecType; // 0xC0
	private int m_RecommendedIndex; // 0xC4

	// Methods

	// RVA: 0x3F5B960 Offset: 0x3F5B960 VA: 0x3F5B960
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F5BA0C Offset: 0x3F5BA0C VA: 0x3F5BA0C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F5BC40 Offset: 0x3F5BC40 VA: 0x3F5BC40 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3F5BDCC Offset: 0x3F5BDCC VA: 0x3F5BDCC
	public void SetViewData(SceneEditSlotInfo data, int index = 0) { }

	// RVA: 0x3F5C008 Offset: 0x3F5C008 VA: 0x3F5C008 Slot: 56
	protected virtual void ShowMapIcon() { }

	// RVA: 0x3F5C518 Offset: 0x3F5C518 VA: 0x3F5C518
	private void OnItemBtnClick() { }

	// RVA: 0x3F5C7B4 Offset: 0x3F5C7B4 VA: 0x3F5C7B4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3F5C83C Offset: 0x3F5C83C VA: 0x3F5C83C
	private void <ShowMapIcon>b__9_0() { }

	[CompilerGenerated]
	// RVA: 0x3F5C930 Offset: 0x3F5C930 VA: 0x3F5C930
	private void <ShowMapIcon>b__9_1() { }

	// RVA: 0x3F5CA24 Offset: 0x3F5CA24 VA: 0x3F5CA24
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F5CA2C Offset: 0x3F5CA2C VA: 0x3F5CA2C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ERecType // TypeDefIndex: 23393
{

	// Fields
	public int value__; // 0x0
	public const UISceneEditRecommendMapItemController.ERecType Recommended = 0;
	public const UISceneEditRecommendMapItemController.ERecType ReconmendationPop = 1;
}
