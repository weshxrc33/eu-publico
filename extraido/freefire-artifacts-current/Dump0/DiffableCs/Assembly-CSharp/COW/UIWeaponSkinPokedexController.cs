// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWeaponSkinPokedexController : UINavigationController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 23876
{

	// Fields
	private UIWeaponSkinPokedexView m_View; // 0x128
	private UIModelWeaponSkinPokedex m_ModelWeaponSkinPokedex; // 0x130
	private UIPopMenuSmallControler m_WeaponTypeFilterPopMenu; // 0x138
	private UIPopMenuSmallControler m_WeaponModelFilterPopMenu; // 0x140
	private Dictionary<uint, string> m_OwnerStateName; // 0x148
	private CSSharedItemDataManager.StoreQuality m_CurrentQuality; // 0x150
	private CollectionDataManager.ECollectionWeaponType m_CurrentFilterWeaponType; // 0x154
	private uint m_CurrentFilterWeaponModel; // 0x158

	// Methods

	// RVA: 0x41751C0 Offset: 0x41751C0 VA: 0x41751C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x417526C Offset: 0x417526C VA: 0x417526C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x41764A4 Offset: 0x41764A4 VA: 0x41764A4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4176568 Offset: 0x4176568 VA: 0x4176568 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x41766BC Offset: 0x41766BC VA: 0x41766BC Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x417687C Offset: 0x417687C VA: 0x417687C Slot: 77
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x41769AC Offset: 0x41769AC VA: 0x41769AC Slot: 78
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x4176A1C Offset: 0x4176A1C VA: 0x4176A1C Slot: 80
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4176A80 Offset: 0x4176A80 VA: 0x4176A80 Slot: 79
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4176B00 Offset: 0x4176B00 VA: 0x4176B00
	private void PokedexShareBtnOnClick() { }

	// RVA: 0x4176C5C Offset: 0x4176C5C VA: 0x4176C5C
	private void ModelFilterTipsBtnOnClick() { }

	// RVA: 0x4175E84 Offset: 0x4175E84 VA: 0x4175E84
	private void RefreshPokedexQualityMenu() { }

	// RVA: 0x4176D44 Offset: 0x4176D44 VA: 0x4176D44
	private UIWeaponSkinPokedexController.PokedexQualityMenuData InitPokedexQualityMenuData(CSSharedItemDataManager.StoreQuality quality, Color qualityColor, string name = "") { }

	// RVA: 0x4176E9C Offset: 0x4176E9C VA: 0x4176E9C
	private void OnPokedexQualityItemSelected(int quality) { }

	// RVA: 0x4177434 Offset: 0x4177434 VA: 0x4177434
	private void GenerateWeaponTypeFilterData() { }

	// RVA: 0x4177A6C Offset: 0x4177A6C VA: 0x4177A6C
	private void GenerateWeaponModelFilterData() { }

	// RVA: 0x4178094 Offset: 0x4178094 VA: 0x4178094
	private void ConductFilterByWeaponType(object data) { }

	// RVA: 0x4178224 Offset: 0x4178224 VA: 0x4178224
	private void ConductFilterByWeaponId(object data) { }

	// RVA: 0x4176F20 Offset: 0x4176F20 VA: 0x4176F20
	private void RefreshCurrentFilterWeaponType(CollectionDataManager.ECollectionWeaponType selectType) { }

	// RVA: 0x41770CC Offset: 0x41770CC VA: 0x41770CC
	private void RefreshCurrentFilterWeaponModel(uint selectModel) { }

	// RVA: 0x4177298 Offset: 0x4177298 VA: 0x4177298
	private void RefreshPokedexItem() { }

	// RVA: 0x41783A0 Offset: 0x41783A0 VA: 0x41783A0
	private void RefreshPokedexTable(List<WeaponPokedexDesc> permanentList, List<WeaponPokedexDesc> limitedList, List<WeaponPokedexDesc> pastDueList) { }

	// RVA: 0x41785B4 Offset: 0x41785B4 VA: 0x41785B4
	private void AddItemsToPokedexTable(List<WeaponPokedexDesc> list, UIWeaponSkinPokedexController.PokedexItemTemplateType splitLineType = 1) { }

	// RVA: 0x4175CFC Offset: 0x4175CFC VA: 0x4175CFC
	private void InitPokedexItemTemplate() { }

	// RVA: 0x4178BC8 Offset: 0x4178BC8 VA: 0x4178BC8
	private UIWeaponSkinPokedexItemController OpenPokedexItem() { }

	// RVA: 0x4178CBC Offset: 0x4178CBC VA: 0x4178CBC
	private void RefreshEvoGunPokedexDesc(UiRefreshWeaponskinpokedexUitable2DataContext ctx) { }

	// RVA: 0x4178D50 Offset: 0x4178D50 VA: 0x4178D50
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4178E10 Offset: 0x4178E10 VA: 0x4178E10
	private UITable2.IUITable2Item <InitPokedexItemTemplate>b__33_0() { }

	[CompilerGenerated]
	// RVA: 0x4178E14 Offset: 0x4178E14 VA: 0x4178E14
	private UITable2.IUITable2Item <InitPokedexItemTemplate>b__33_1() { }

	[CompilerGenerated]
	// RVA: 0x4178F1C Offset: 0x4178F1C VA: 0x4178F1C
	private UITable2.IUITable2Item <InitPokedexItemTemplate>b__33_2() { }

	// RVA: 0x4179024 Offset: 0x4179024 VA: 0x4179024
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x417902C Offset: 0x417902C VA: 0x417902C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x4179034 Offset: 0x4179034 VA: 0x4179034
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x417903C Offset: 0x417903C VA: 0x417903C
	public void <>iFixBaseProxy_AfterScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PokedexItemTemplateType // TypeDefIndex: 23873
{

	// Fields
	public int value__; // 0x0
	public const UIWeaponSkinPokedexController.PokedexItemTemplateType WeaponSkin = 0;
	public const UIWeaponSkinPokedexController.PokedexItemTemplateType NoSplitLine = 1;
	public const UIWeaponSkinPokedexController.PokedexItemTemplateType LimitedSplitLine = 2;
	public const UIWeaponSkinPokedexController.PokedexItemTemplateType PastDueSplitLine = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PokedexQualityMenuData // TypeDefIndex: 23874
{

	// Fields
	public CSSharedItemDataManager.StoreQuality quality; // 0x10
	public string name; // 0x18
	public int count; // 0x20
	public Color qualityColor; // 0x24

	// Methods

	// RVA: 0x4176E94 Offset: 0x4176E94 VA: 0x4176E94
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23875
{

	// Fields
	public static readonly UIWeaponSkinPokedexController.<>c <>9; // 0x0
	public static Comparison<uint> <>9__24_0; // 0x8
	public static Comparison<PopMenuData> <>9__25_0; // 0x10

	// Methods

	// RVA: 0x4179044 Offset: 0x4179044 VA: 0x4179044
	private static void .cctor() { }

	// RVA: 0x41790A8 Offset: 0x41790A8 VA: 0x41790A8
	public void .ctor() { }

	// RVA: 0x41790B0 Offset: 0x41790B0 VA: 0x41790B0
	internal int <GenerateWeaponTypeFilterData>b__24_0(uint a, uint b) { }

	// RVA: 0x417913C Offset: 0x417913C VA: 0x417913C
	internal int <GenerateWeaponModelFilterData>b__25_0(PopMenuData a, PopMenuData b) { }
}
