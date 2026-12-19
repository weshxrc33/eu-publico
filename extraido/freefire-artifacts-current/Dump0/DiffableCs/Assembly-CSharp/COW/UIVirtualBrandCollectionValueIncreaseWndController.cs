// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIVirtualBrandCollectionValueIncreaseWndController : UIBaseController // TypeDefIndex: 23990
{

	// Fields
	private UIVirtualBrandCollectionValueIncreaseWndView m_View; // 0xB0
	private UIModelVirtualBrand m_Model; // 0xB8
	private uint m_BrandID; // 0xC0
	private Dictionary<uint, uint> m_BrandToIncreaseValue; // 0xC8

	// Methods

	// RVA: 0x421C764 Offset: 0x421C764 VA: 0x421C764
	public static ResourceID GetResourceID() { }

	// RVA: 0x421C810 Offset: 0x421C810 VA: 0x421C810 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x421CA9C Offset: 0x421CA9C VA: 0x421CA9C
	public bool SetViewData(HashSet<uint> itemIDs, bool updateAfterRead) { }

	// RVA: 0x421CB30 Offset: 0x421CB30 VA: 0x421CB30
	private void ProcessValueIncrease(HashSet<uint> itemIDs, bool resetBeforeCalcul = true) { }

	// RVA: 0x421CD58 Offset: 0x421CD58 VA: 0x421CD58
	private uint FindMaxIncreaseBrand() { }

	// RVA: 0x421CEA4 Offset: 0x421CEA4 VA: 0x421CEA4
	private bool SetBrand(uint brandID, bool updateAfterRead) { }

	// RVA: 0x421D138 Offset: 0x421D138 VA: 0x421D138
	private void OnBtnClick() { }

	// RVA: 0x421D22C Offset: 0x421D22C VA: 0x421D22C
	public void .ctor() { }

	// RVA: 0x421D2E4 Offset: 0x421D2E4 VA: 0x421D2E4
	public void <>iFixBaseProxy_OnUIInit() { }
}
