// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDUGC_ChooseCardItemController : UIBaseController // TypeDefIndex: 19565
{

	// Fields
	public Action<UIHUDUGC_ChooseCardItemController> onClickItemHandler; // 0xB0
	private UIHUDUGC_ChooseCardItemView m_View; // 0xB8
	private UIHUDUGC_ChooseCardItemController.ItemData m_Data; // 0xC0
	private int m_Index; // 0xC8

	// Properties
	public int Index { get; }

	// Methods

	// RVA: 0x2C3DED4 Offset: 0x2C3DED4 VA: 0x2C3DED4
	public int get_Index() { }

	// RVA: 0x2C3DF34 Offset: 0x2C3DF34 VA: 0x2C3DF34
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C3DFE0 Offset: 0x2C3DFE0 VA: 0x2C3DFE0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C3B7F4 Offset: 0x2C3B7F4 VA: 0x2C3B7F4
	public void SetViewData(UIHUDUGC_ChooseCardItemController.ItemData data, int index) { }

	// RVA: 0x2C3E214 Offset: 0x2C3E214 VA: 0x2C3E214
	private void OnClickItem() { }

	// RVA: 0x2C3E294 Offset: 0x2C3E294 VA: 0x2C3E294
	public void .ctor() { }

	// RVA: 0x2C3E31C Offset: 0x2C3E31C VA: 0x2C3E31C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ItemData // TypeDefIndex: 19564
{

	// Fields
	public string BGSprite; // 0x10
	public int BGColor; // 0x18
	public string IconSprite; // 0x20
	public string Name; // 0x28
	public string Desc; // 0x30

	// Methods

	// RVA: 0x2C3C5A0 Offset: 0x2C3C5A0 VA: 0x2C3C5A0
	public void .ctor() { }
}
