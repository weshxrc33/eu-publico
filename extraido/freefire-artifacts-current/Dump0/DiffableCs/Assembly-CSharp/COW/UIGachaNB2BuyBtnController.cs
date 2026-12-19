// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaNB2BuyBtnController : UIGachaBuyBtnController // TypeDefIndex: 14666
{

	// Fields
	private UIGachaNB2BuyBtnView m_LegendaryBuyBtnView; // 0x140
	private readonly List<UIGachaNB2BuyBtnPopMenuItemController> m_PopItems; // 0x148

	// Methods

	// RVA: 0x167FB40 Offset: 0x167FB40 VA: 0x167FB40
	public static ResourceID GetResourceID() { }

	// RVA: 0x167FBEC Offset: 0x167FBEC VA: 0x167FBEC Slot: 58
	protected override void InitBuyBtnBaseView() { }

	// RVA: 0x167FC54 Offset: 0x167FC54 VA: 0x167FC54 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x167FDC8 Offset: 0x167FDC8 VA: 0x167FDC8 Slot: 86
	public override void PurchaseSingle(uint chestID, UIModelGacha.GachaDrawType type, bool isRepurchase = false) { }

	// RVA: 0x1680048 Offset: 0x1680048 VA: 0x1680048 Slot: 87
	public override void PurchaseMulti(uint chestID, UIModelGacha.GachaDrawType type, bool isRepurchase = false) { }

	// RVA: 0x168034C Offset: 0x168034C VA: 0x168034C Slot: 80
	protected override void SetOneLimitPercentLabel(uint chestID) { }

	// RVA: 0x16803A8 Offset: 0x16803A8 VA: 0x16803A8 Slot: 68
	protected override void ClearPopItems() { }

	// RVA: 0x168052C Offset: 0x168052C VA: 0x168052C Slot: 69
	protected override void BuildPopItems() { }

	// RVA: 0x1680DBC Offset: 0x1680DBC VA: 0x1680DBC Slot: 71
	protected override void RefreshPopMenuGridBG(int itemCount) { }

	// RVA: 0x1680F64 Offset: 0x1680F64 VA: 0x1680F64
	public void .ctor() { }

	// RVA: 0x1680FF0 Offset: 0x1680FF0 VA: 0x1680FF0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1680FF8 Offset: 0x1680FF8 VA: 0x1680FF8
	public void <>iFixBaseProxy_PurchaseSingle(uint P0, UIModelGacha.GachaDrawType P1, bool P2) { }

	// RVA: 0x1681000 Offset: 0x1681000 VA: 0x1681000
	public void <>iFixBaseProxy_PurchaseMulti(uint P0, UIModelGacha.GachaDrawType P1, bool P2) { }

	// RVA: 0x1681008 Offset: 0x1681008 VA: 0x1681008
	public void <>iFixBaseProxy_SetOneLimitPercentLabel(uint P0) { }

	// RVA: 0x1681010 Offset: 0x1681010 VA: 0x1681010
	public void <>iFixBaseProxy_ClearPopItems() { }

	// RVA: 0x1681018 Offset: 0x1681018 VA: 0x1681018
	public void <>iFixBaseProxy_BuildPopItems() { }

	// RVA: 0x1681020 Offset: 0x1681020 VA: 0x1681020
	public void <>iFixBaseProxy_RefreshPopMenuGridBG(int P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14665
{

	// Fields
	public static readonly UIGachaNB2BuyBtnController.<>c <>9; // 0x0
	public static Comparison<KeyValuePair<int, uint>> <>9__9_0; // 0x8

	// Methods

	// RVA: 0x1681028 Offset: 0x1681028 VA: 0x1681028
	private static void .cctor() { }

	// RVA: 0x168108C Offset: 0x168108C VA: 0x168108C
	public void .ctor() { }

	// RVA: 0x1681094 Offset: 0x1681094 VA: 0x1681094
	internal int <BuildPopItems>b__9_0(KeyValuePair<int, uint> a, KeyValuePair<int, uint> b) { }
}
