// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChannelItemController : UIEasyListItemController, ITipsDelegate // TypeDefIndex: 19965
{

	// Fields
	private UIChannelItemView m_View; // 0xC8
	private ChatChannelInfo m_Info; // 0xD0
	private ETipsType m_TipsType; // 0xD8
	private bool isSelect; // 0xDC
	public static Color32 UnseletColor; // 0x0
	public static Color32 SelectColor; // 0x4
	private static Dictionary<uint, string> m_StrKeyDic; // 0x8
	private static Dictionary<uint, string> m_DictChannelTypeToLog; // 0x10

	// Methods

	// RVA: 0x2E7B228 Offset: 0x2E7B228 VA: 0x2E7B228 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E7B478 Offset: 0x2E7B478 VA: 0x2E7B478 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2E7B520 Offset: 0x2E7B520 VA: 0x2E7B520
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E7B5CC Offset: 0x2E7B5CC VA: 0x2E7B5CC Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2E7B878 Offset: 0x2E7B878 VA: 0x2E7B878
	public void RefreshUnreadTips() { }

	// RVA: 0x2E7B9A4 Offset: 0x2E7B9A4 VA: 0x2E7B9A4 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x2E7BCF8 Offset: 0x2E7BCF8 VA: 0x2E7BCF8 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x2E7BE20 Offset: 0x2E7BE20 VA: 0x2E7BE20 Slot: 64
	private void COW.ITipsDelegate.OnTipsDataChange(ETipsType type, int num) { }

	// RVA: 0x2E7BE9C Offset: 0x2E7BE9C VA: 0x2E7BE9C
	public void .ctor() { }

	// RVA: 0x2E7BEA4 Offset: 0x2E7BEA4 VA: 0x2E7BEA4
	private static void .cctor() { }

	// RVA: 0x2E7C2B0 Offset: 0x2E7C2B0 VA: 0x2E7C2B0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E7C2B8 Offset: 0x2E7C2B8 VA: 0x2E7C2B8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2E7C2C0 Offset: 0x2E7C2C0 VA: 0x2E7C2C0
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x2E7C2C8 Offset: 0x2E7C2C8 VA: 0x2E7C2C8
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
