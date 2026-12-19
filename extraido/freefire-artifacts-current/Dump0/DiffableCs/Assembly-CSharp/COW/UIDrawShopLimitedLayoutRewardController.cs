// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDrawShopLimitedLayoutRewardController : UIBaseController // TypeDefIndex: 16528
{

	// Fields
	public List<GameObject> RewardSlots; // 0xB0
	protected UIDrawShopLimitedRewardLayoutOneView m_View; // 0xB8
	private List<UIDrawShopLimitedRewardItemController> m_RewardItems; // 0xC0

	// Methods

	// RVA: 0x1E0895C Offset: 0x1E0895C VA: 0x1E0895C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E08AE4 Offset: 0x1E08AE4 VA: 0x1E08AE4
	private void InitializeRewardItems() { }

	// RVA: 0x1DFEDA8 Offset: 0x1DFEDA8 VA: 0x1DFEDA8
	public void SetupRewardPool(List<DrawShopPoolItemData> poolItems, uint drawShopId) { }

	// RVA: 0x1E09764 Offset: 0x1E09764 VA: 0x1E09764
	private void CreateRewardItems(List<DrawShopPoolItemData> sortedItems, uint drawShopId) { }

	// RVA: 0x1DFF460 Offset: 0x1DFF460 VA: 0x1DFF460
	public void SetItemClickCallback(Action<int> onClickFunc) { }

	// RVA: 0x1E09AF8 Offset: 0x1E09AF8 VA: 0x1E09AF8
	private UIDrawShopLimitedRewardItemController CreateItemByRarity(DrawShopPoolItemData itemData, Transform parent) { }

	// RVA: 0x1E09414 Offset: 0x1E09414 VA: 0x1E09414
	private void ClearRewardItems() { }

	// RVA: 0x1DFED50 Offset: 0x1DFED50 VA: 0x1DFED50
	public List<UIDrawShopLimitedRewardItemController> GetAllRewardItems() { }

	// RVA: 0x1DFE658 Offset: 0x1DFE658 VA: 0x1DFE658
	public static EDrawShopLayoutType SelectLayoutType(List<DrawShopPoolItemData> poolItems) { }

	// RVA: 0x1E09C20 Offset: 0x1E09C20 VA: 0x1E09C20
	public void .ctor() { }

	// RVA: 0x1E09CD8 Offset: 0x1E09CD8 VA: 0x1E09CD8
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16527
{

	// Fields
	public static readonly UIDrawShopLimitedLayoutRewardController.<>c <>9; // 0x0
	public static Comparison<DrawShopPoolItemData> <>9__5_0; // 0x8
	public static Comparison<DrawShopPoolItemData> <>9__5_1; // 0x10

	// Methods

	// RVA: 0x1E09CE0 Offset: 0x1E09CE0 VA: 0x1E09CE0
	private static void .cctor() { }

	// RVA: 0x1E09D44 Offset: 0x1E09D44 VA: 0x1E09D44
	public void .ctor() { }

	// RVA: 0x1E09D4C Offset: 0x1E09D4C VA: 0x1E09D4C
	internal int <SetupRewardPool>b__5_0(DrawShopPoolItemData a, DrawShopPoolItemData b) { }

	// RVA: 0x1E09D78 Offset: 0x1E09D78 VA: 0x1E09D78
	internal int <SetupRewardPool>b__5_1(DrawShopPoolItemData a, DrawShopPoolItemData b) { }
}
