// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPrimePrivilegeLevelItemController : UIBaseController // TypeDefIndex: 18300
{

	// Fields
	private UIPrimePrivilegeLevelItemView m_View; // 0xB0
	private UIModelPrime m_ModelPrime; // 0xB8
	private List<uint> m_PrivilegeIds; // 0xC0
	private uint m_Level; // 0xC8
	private List<UIPrimePrivilegeBigItemController> m_PrivilegeBigItemControllers; // 0xD0
	private List<UIPrimePrivilegeSmallItemController> m_PrivilegeSmallItemControllers; // 0xD8
	private int m_HalfExpandWidth; // 0xE0
	private int m_HalfShrinkWidth; // 0xE4
	private bool m_Expand; // 0xE8
	private const int MAX_BG_HEIGHT_TWOTHREE_ITEMS = 336;
	private const int MAX_BG_HEIGHT_FOURITEMS = 400;
	private const int EXPAND_HALF_PROGRESS_WIDTH = 120;
	private const int EXPAND_HALF_PROGRESS_WIDTH_WIDE = 220;

	// Properties
	public int HalfExpandWidth { get; }
	public int HalfShrinkWidth { get; }
	public uint Level { get; }

	// Methods

	// RVA: 0x26FD358 Offset: 0x26FD358 VA: 0x26FD358
	public int get_HalfExpandWidth() { }

	// RVA: 0x26FD3B0 Offset: 0x26FD3B0 VA: 0x26FD3B0
	public int get_HalfShrinkWidth() { }

	// RVA: 0x26FD300 Offset: 0x26FD300 VA: 0x26FD300
	public uint get_Level() { }

	// RVA: 0x2700320 Offset: 0x2700320 VA: 0x2700320
	public static ResourceID GetResourceID() { }

	// RVA: 0x27003CC Offset: 0x27003CC VA: 0x27003CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27005C4 Offset: 0x27005C4 VA: 0x27005C4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x26FBDD8 Offset: 0x26FBDD8 VA: 0x26FBDD8
	public void SetViewData(List<uint> privileges, uint level) { }

	// RVA: 0x26FCDE8 Offset: 0x26FCDE8 VA: 0x26FCDE8
	public void SetViewDataShrink(List<uint> privileges, uint level) { }

	// RVA: 0x26FC250 Offset: 0x26FC250 VA: 0x26FC250
	public void SetViewDataForMaxLevel(List<uint> privileges) { }

	// RVA: 0x2700628 Offset: 0x2700628 VA: 0x2700628
	private void RefreshProgressBar(bool isMax = false) { }

	// RVA: 0x26FC6E8 Offset: 0x26FC6E8 VA: 0x26FC6E8
	public void RefreshSelected(uint privilegeId, uint level) { }

	// RVA: 0x2700F98 Offset: 0x2700F98 VA: 0x2700F98
	public void SetProgressWidth() { }

	// RVA: 0x2701270 Offset: 0x2701270 VA: 0x2701270
	public void .ctor() { }

	// RVA: 0x27013D0 Offset: 0x27013D0 VA: 0x27013D0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x27013D8 Offset: 0x27013D8 VA: 0x27013D8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
