// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChoose1From3ItemController : UIBaseController // TypeDefIndex: 20015
{

	// Fields
	private UIChoose1From3ItemView m_View; // 0xB0
	private Action<OptionalBundleShowData> m_OnClickItem; // 0xB8
	private OptionalBundleShowData m_Data; // 0xC0
	private bool m_HasRecharge; // 0xC8
	private BaseItemInfo m_Info; // 0xD0

	// Methods

	// RVA: 0x2EB6288 Offset: 0x2EB6288 VA: 0x2EB6288
	public static ResourceID GetResourceID() { }

	// RVA: 0x2EB6334 Offset: 0x2EB6334 VA: 0x2EB6334 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2EB5410 Offset: 0x2EB5410 VA: 0x2EB5410
	public void SetData(OptionalBundleShowData data, bool hasRecharge, Action<OptionalBundleShowData> onClickItem) { }

	// RVA: 0x2EB591C Offset: 0x2EB591C VA: 0x2EB591C
	public void ShowSelect(bool value) { }

	// RVA: 0x2EB65D4 Offset: 0x2EB65D4 VA: 0x2EB65D4
	public void OnClickItem() { }

	[IDTag(1)]
	// RVA: 0x2EB6554 Offset: 0x2EB6554 VA: 0x2EB6554
	public void SetQualityBG() { }

	[IDTag(0)]
	// RVA: 0x2EB6654 Offset: 0x2EB6654 VA: 0x2EB6654
	public static void SetQualityBG(int Quality, UISprite QualityBG) { }

	// RVA: 0x2EB67C0 Offset: 0x2EB67C0 VA: 0x2EB67C0
	public void .ctor() { }

	// RVA: 0x2EB6848 Offset: 0x2EB6848 VA: 0x2EB6848
	public void <>iFixBaseProxy_OnUIInit() { }
}
