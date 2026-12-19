// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIEcoSettingShopItemController : UIBaseController // TypeDefIndex: 20409
{

	// Fields
	private UIEcoSettingShopItemView m_View; // 0xB0
	private UIEcoSettingShopItemController.EShopOp m_Op; // 0xB8
	private BGNDAHADKLB m_ShopEditor; // 0xC0
	private LJNNIHGPGPA m_BindData; // 0xC8

	// Methods

	// RVA: 0x3078370 Offset: 0x3078370 VA: 0x3078370
	public static ResourceID GetResourceID() { }

	// RVA: 0x307841C Offset: 0x307841C VA: 0x307841C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3078758 Offset: 0x3078758 VA: 0x3078758
	public void SetViewData(BGNDAHADKLB editor, LJNNIHGPGPA data, UIEcoSettingShopItemController.EShopOp op, int width) { }

	// RVA: 0x30788CC Offset: 0x30788CC VA: 0x30788CC
	private void OnEditBtnClick() { }

	// RVA: 0x3078C58 Offset: 0x3078C58 VA: 0x3078C58
	private void OnDelBtnClick() { }

	// RVA: 0x3078F1C Offset: 0x3078F1C VA: 0x3078F1C
	private void OnCopyBtnClick() { }

	// RVA: 0x3078F78 Offset: 0x3078F78 VA: 0x3078F78
	private void OnAddBtnClick() { }

	// RVA: 0x307917C Offset: 0x307917C VA: 0x307917C
	public bool IsTargetShopItem(string shopID) { }

	// RVA: 0x3079228 Offset: 0x3079228 VA: 0x3079228
	public UIWidget GetBindWidget() { }

	// RVA: 0x3079290 Offset: 0x3079290 VA: 0x3079290
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3079318 Offset: 0x3079318 VA: 0x3079318
	private void <OnDelBtnClick>b__9_0() { }

	// RVA: 0x3079344 Offset: 0x3079344 VA: 0x3079344
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EShopOp // TypeDefIndex: 20407
{

	// Fields
	public int value__; // 0x0
	public const UIEcoSettingShopItemController.EShopOp EShopOpAdd = 0;
	public const UIEcoSettingShopItemController.EShopOp EShopOpExisted = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20408
{

	// Fields
	public static readonly UIEcoSettingShopItemController.<>c <>9; // 0x0
	public static Action <>9__8_0; // 0x8

	// Methods

	// RVA: 0x307934C Offset: 0x307934C VA: 0x307934C
	private static void .cctor() { }

	// RVA: 0x30793B0 Offset: 0x30793B0 VA: 0x30793B0
	public void .ctor() { }

	// RVA: 0x30793B8 Offset: 0x30793B8 VA: 0x30793B8
	internal void <OnEditBtnClick>b__8_0() { }
}
