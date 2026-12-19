// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
[AddComponentMenu("")]
public class UIHudResourceShopRecommendationItemControllder : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 33523
{

	// Fields
	private const int DisplayCount = 7;
	private UIHudResourceShopRecommendationItemView m_View; // 0xB0
	private ResourceShopRecommendationData m_Data; // 0xB8
	private readonly List<UIHudResourceShopItemController> m_CachedItemControllers; // 0xC0

	// Methods

	// RVA: 0x59AC5BC Offset: 0x59AC5BC VA: 0x59AC5BC
	public static ResourceID GetResourceID() { }

	// RVA: 0x59AC670 Offset: 0x59AC670 VA: 0x59AC670 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x59AC8A4 Offset: 0x59AC8A4 VA: 0x59AC8A4
	private void SetViewData(ResourceShopRecommendationData data) { }

	// RVA: 0x59AC924 Offset: 0x59AC924 VA: 0x59AC924
	private void RefreshTitle() { }

	// RVA: 0x59ACABC Offset: 0x59ACABC VA: 0x59ACABC
	private void RefreshItems() { }

	// RVA: 0x59ACDBC Offset: 0x59ACDBC VA: 0x59ACDBC
	private UIHudResourceShopItemController GetOrCreateItemController(int index) { }

	// RVA: 0x59ACFA8 Offset: 0x59ACFA8 VA: 0x59ACFA8
	private void OnMoreBtnClick() { }

	// RVA: 0x59A59B4 Offset: 0x59A59B4 VA: 0x59A59B4
	public void CheckExposure() { }

	// RVA: 0x59AD190 Offset: 0x59AD190 VA: 0x59AD190 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x59AD288 Offset: 0x59AD288 VA: 0x59AD288 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x59AD320 Offset: 0x59AD320 VA: 0x59AD320 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x59AD444 Offset: 0x59AD444 VA: 0x59AD444
	public void .ctor() { }

	// RVA: 0x59AD4FC Offset: 0x59AD4FC VA: 0x59AD4FC
	public void <>iFixBaseProxy_OnUIInit() { }
}
