// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRecommendLoadoutWindowRecommenderTabController : UIBaseController // TypeDefIndex: 23230
{

	// Fields
	private UIRecommendLoadoutWindowRecommenderTabView m_View; // 0xB0
	private uint m_TabId; // 0xB8
	private GameObject BGSelected; // 0xC0
	private GameObject BGUnselected; // 0xC8
	private UIRecommendLoadoutWindowRecommenderTabController.TabLevel m_TabLevel; // 0xD0
	private uint m_RecommenderType; // 0xD4
	private UITipsNormalController m_TipsCtrl; // 0xD8

	// Properties
	public uint TabId { get; }

	// Methods

	// RVA: 0x3EA93E0 Offset: 0x3EA93E0 VA: 0x3EA93E0
	public uint get_TabId() { }

	// RVA: 0x3EA902C Offset: 0x3EA902C VA: 0x3EA902C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3EA9438 Offset: 0x3EA9438 VA: 0x3EA9438
	public static ResourceID GetResourceID() { }

	// RVA: 0x3EA94E4 Offset: 0x3EA94E4 VA: 0x3EA94E4
	private void OnClickItem() { }

	// RVA: 0x3EA9600 Offset: 0x3EA9600 VA: 0x3EA9600
	public void SetId(uint id) { }

	// RVA: 0x3EA9668 Offset: 0x3EA9668 VA: 0x3EA9668
	public void SetAsRecommender(uint recommenderType) { }

	// RVA: 0x3EA97E8 Offset: 0x3EA97E8 VA: 0x3EA97E8
	public void SetAsMode() { }

	// RVA: 0x3EA9848 Offset: 0x3EA9848 VA: 0x3EA9848
	public uint GetRecommenderType() { }

	// RVA: 0x3EA98A8 Offset: 0x3EA98A8 VA: 0x3EA98A8
	public void SetTitle(string title) { }

	// RVA: 0x3EA99AC Offset: 0x3EA99AC VA: 0x3EA99AC
	public void SetState(bool state) { }

	// RVA: 0x3EA9A54 Offset: 0x3EA9A54 VA: 0x3EA9A54
	public void SetVBadge(bool state) { }

	// RVA: 0x3EA9AD0 Offset: 0x3EA9AD0 VA: 0x3EA9AD0
	public void SetTabDisplayState(UIRecommendLoadoutWindowRecommenderTabController.ETabDisplayState state) { }

	// RVA: 0x3EA934C Offset: 0x3EA934C VA: 0x3EA934C
	public void .ctor() { }

	// RVA: 0x3EA9CA4 Offset: 0x3EA9CA4 VA: 0x3EA9CA4
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TabLevel // TypeDefIndex: 23228
{

	// Fields
	public int value__; // 0x0
	public const UIRecommendLoadoutWindowRecommenderTabController.TabLevel Mode = 0;
	public const UIRecommendLoadoutWindowRecommenderTabController.TabLevel Recommender = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ETabDisplayState // TypeDefIndex: 23229
{

	// Fields
	public int value__; // 0x0
	public const UIRecommendLoadoutWindowRecommenderTabController.ETabDisplayState Mid = 0;
	public const UIRecommendLoadoutWindowRecommenderTabController.ETabDisplayState Left = 1;
	public const UIRecommendLoadoutWindowRecommenderTabController.ETabDisplayState Right = 2;
}
