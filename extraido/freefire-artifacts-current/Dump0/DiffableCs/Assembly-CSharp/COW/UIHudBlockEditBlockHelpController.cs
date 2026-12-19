// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudBlockEditBlockHelpController : UIPopupWindowController // TypeDefIndex: 13867
{

	// Fields
	private UIHudBlockEditBlockHelpView m_View; // 0xF0
	private UIClickMask m_ClickMask; // 0xF8
	public Action onClosed; // 0x100
	private int minHeight; // 0x108
	private int maxHeight; // 0x10C
	private int margineDis; // 0x110
	private int rowSpacing; // 0x114
	private int titleIntroLen; // 0x118
	private int paraIntroLen; // 0x11C
	private bool isFirstLine; // 0x120
	private string m_Url; // 0x128
	public bool isOpen; // 0x130
	private List<SerializeBlockFieldDefine> InputField; // 0x138
	private List<SerializeBlockFieldDefine> OutputField; // 0x140
	private string[] ResourcesName; // 0x148
	private int curX; // 0x150
	private int curY; // 0x154
	private int typeBgOffset; // 0x158

	// Methods

	// RVA: 0x6C70550 Offset: 0x6C70550 VA: 0x6C70550
	public static ResourceID GetResourceID() { }

	// RVA: 0x6C705F4 Offset: 0x6C705F4 VA: 0x6C705F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x6C70780 Offset: 0x6C70780 VA: 0x6C70780 Slot: 63
	protected override void OnTweenAnimationFinish() { }

	// RVA: 0x6C708DC Offset: 0x6C708DC VA: 0x6C708DC
	public void SetPos(Vector3 pos) { }

	// RVA: 0x6C709E4 Offset: 0x6C709E4 VA: 0x6C709E4
	public void InitHelp(BlockData blockData) { }

	// RVA: 0x6C719E4 Offset: 0x6C719E4 VA: 0x6C719E4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x6C71360 Offset: 0x6C71360 VA: 0x6C71360
	private void InitUrl(string id) { }

	// RVA: 0x6C715BC Offset: 0x6C715BC VA: 0x6C715BC
	private void Reposition() { }

	// RVA: 0x6C71A80 Offset: 0x6C71A80 VA: 0x6C71A80
	private void ResetPos() { }

	// RVA: 0x6C71654 Offset: 0x6C71654 VA: 0x6C71654
	private void BuildPartingLine(Transform parent) { }

	// RVA: 0x6C717AC Offset: 0x6C717AC VA: 0x6C717AC
	private void BuildParaInfo(SerializeBlockFieldDefine fielddefine, ParaCate cate) { }

	// RVA: 0x6C718CC Offset: 0x6C718CC VA: 0x6C718CC
	private void BuildReturnInfo(DataBlockDefine define) { }

	// RVA: 0x6C71C24 Offset: 0x6C71C24 VA: 0x6C71C24
	private GameObject BuildParaIcon(ParaCate cate, Transform parent) { }

	// RVA: 0x6C71EA4 Offset: 0x6C71EA4 VA: 0x6C71EA4
	private GameObject BuildParaName(string name, Transform parent) { }

	// RVA: 0x6C720F8 Offset: 0x6C720F8 VA: 0x6C720F8
	private void BuildParaType(string typename, Transform parent) { }

	// RVA: 0x6C722F0 Offset: 0x6C722F0 VA: 0x6C722F0
	private void BuildParaIntroContent(string content, Transform parent) { }

	// RVA: 0x6C724E0 Offset: 0x6C724E0 VA: 0x6C724E0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x6C72698 Offset: 0x6C72698 VA: 0x6C72698
	private void <InitUrl>b__21_0() { }

	// RVA: 0x6C72728 Offset: 0x6C72728 VA: 0x6C72728
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x6C72730 Offset: 0x6C72730 VA: 0x6C72730
	public void <>iFixBaseProxy_OnTweenAnimationFinish() { }

	// RVA: 0x6C72738 Offset: 0x6C72738 VA: 0x6C72738
	public void <>iFixBaseProxy_OnUIClose() { }
}
