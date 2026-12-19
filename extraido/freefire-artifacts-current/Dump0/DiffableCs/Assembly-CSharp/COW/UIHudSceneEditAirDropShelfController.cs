// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSceneEditAirDropShelfController : UIBaseController // TypeDefIndex: 21976
{

	// Fields
	private UIHudSceneEditAirDropShelfView m_View; // 0xB0
	private List<UIHudSceneEditAirDropItemController> m_CachedItemCtrls; // 0xB8
	private string m_BindShopID; // 0xC0

	// Methods

	// RVA: 0x38A8190 Offset: 0x38A8190 VA: 0x38A8190
	public static ResourceID GetResourceID() { }

	// RVA: 0x38A823C Offset: 0x38A823C VA: 0x38A823C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38A66D0 Offset: 0x38A66D0 VA: 0x38A66D0
	public void SetShelfData(string shopID, bool initShow) { }

	// RVA: 0x38A841C Offset: 0x38A841C VA: 0x38A841C
	private void RefreshUI() { }

	// RVA: 0x38A87AC Offset: 0x38A87AC VA: 0x38A87AC
	private bool TryGetDropItems(out List<KeyValuePair<int, int>> dropItems) { }

	// RVA: 0x38A8C2C Offset: 0x38A8C2C VA: 0x38A8C2C
	private bool TryConvertToInt(object value, out int result) { }

	// RVA: 0x38A8DC4 Offset: 0x38A8DC4 VA: 0x38A8DC4
	public void .ctor() { }

	// RVA: 0x38A8E7C Offset: 0x38A8E7C VA: 0x38A8E7C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21975
{

	// Fields
	public static readonly UIHudSceneEditAirDropShelfController.<>c <>9; // 0x0
	public static Comparison<KeyValuePair<int, int>> <>9__7_0; // 0x8

	// Methods

	// RVA: 0x38A8E84 Offset: 0x38A8E84 VA: 0x38A8E84
	private static void .cctor() { }

	// RVA: 0x38A8EE8 Offset: 0x38A8EE8 VA: 0x38A8EE8
	public void .ctor() { }

	// RVA: 0x38A8EF0 Offset: 0x38A8EF0 VA: 0x38A8EF0
	internal int <TryGetDropItems>b__7_0(KeyValuePair<int, int> a, KeyValuePair<int, int> b) { }
}
