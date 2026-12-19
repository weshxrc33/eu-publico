// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITreasureBoxOpenWndontroller : UIPopupWindowController // TypeDefIndex: 23635
{

	// Fields
	public Action<uint, uint> OpenAction; // 0xF0
	private UITreasureBoxOpenWndView m_View; // 0xF8
	private Item m_Item; // 0x100
	private int maxOpenCnt; // 0x108
	private UIStandardItemMAXBController m_ItemCtrl; // 0x110
	private uint m_SelectCnt; // 0x118
	private bool m_IsSliderChange; // 0x11C

	// Properties
	private uint SelectCnt { get; set; }

	// Methods

	// RVA: 0x40695AC Offset: 0x40695AC VA: 0x40695AC
	private void set_SelectCnt(uint value) { }

	// RVA: 0x4069954 Offset: 0x4069954 VA: 0x4069954
	private uint get_SelectCnt() { }

	// RVA: 0x40699AC Offset: 0x40699AC VA: 0x40699AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x4069A58 Offset: 0x4069A58 VA: 0x4069A58 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4069E10 Offset: 0x4069E10 VA: 0x4069E10
	public void RefreshView(uint itemID, bool maxCount = false) { }

	// RVA: 0x406A0EC Offset: 0x406A0EC VA: 0x406A0EC
	private void OnOpenBtnClick() { }

	// RVA: 0x406A28C Offset: 0x406A28C VA: 0x406A28C
	private void OnPlusBtnClick() { }

	// RVA: 0x406A3DC Offset: 0x406A3DC VA: 0x406A3DC
	private void OnMinsBtnClick() { }

	// RVA: 0x406A51C Offset: 0x406A51C VA: 0x406A51C
	private void OnSliderValueChange() { }

	// RVA: 0x4069628 Offset: 0x4069628 VA: 0x4069628
	private void OnSelectCntChange() { }

	// RVA: 0x406A70C Offset: 0x406A70C VA: 0x406A70C
	public void .ctor() { }

	// RVA: 0x406A714 Offset: 0x406A714 VA: 0x406A714
	public void <>iFixBaseProxy_OnUIInit() { }
}
