// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudBanknoteShopItemController : UIBaseController // TypeDefIndex: 21127
{

	// Fields
	private UIHudInGameShopItemViewExt m_View; // 0xB0
	private bool m_Selected; // 0xB8
	public int m_Index; // 0xBC
	private Action<int> m_CallBack; // 0xC0

	// Methods

	// RVA: 0x34014C8 Offset: 0x34014C8 VA: 0x34014C8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3401574 Offset: 0x3401574 VA: 0x3401574 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34017B8 Offset: 0x34017B8 VA: 0x34017B8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x340181C Offset: 0x340181C VA: 0x340181C
	private void Update() { }

	// RVA: 0x3401890 Offset: 0x3401890 VA: 0x3401890
	public void SetUIData(uint itemID, int index, Action<int> callBack) { }

	// RVA: 0x34019C4 Offset: 0x34019C4 VA: 0x34019C4
	private void OnItemBtnClick() { }

	// RVA: 0x3401A6C Offset: 0x3401A6C VA: 0x3401A6C
	public void SetSelected(bool v) { }

	// RVA: 0x3401B0C Offset: 0x3401B0C VA: 0x3401B0C
	public void UpdateUnLockState(bool isUnLock) { }

	// RVA: 0x3401BE4 Offset: 0x3401BE4 VA: 0x3401BE4
	public void .ctor() { }

	// RVA: 0x3401C6C Offset: 0x3401C6C VA: 0x3401C6C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3401C74 Offset: 0x3401C74 VA: 0x3401C74
	public void <>iFixBaseProxy_OnUIDestory() { }
}
