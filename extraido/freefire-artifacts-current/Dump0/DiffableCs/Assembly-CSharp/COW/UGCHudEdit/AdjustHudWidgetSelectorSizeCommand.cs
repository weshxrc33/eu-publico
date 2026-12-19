// Dll : Assembly-CSharp.dll
// Namespace: COW.UGCHudEdit
public class AdjustHudWidgetSelectorSizeCommand : RecordCommand // TypeDefIndex: 32266
{

	// Fields
	private UIUGCHudWidgetSelectorController m_Selector; // 0x20
	private UIWidget.Pivot m_PivotType; // 0x28
	private UGCHudWidget m_BindWidget; // 0x30
	private int m_InitWidth; // 0x38
	private int m_InitHeight; // 0x3C
	private Vector3 m_InitPosition; // 0x40
	private int m_CurrentWidth; // 0x4C
	private int m_CurrentHeight; // 0x50
	private Vector3 m_CurrentPosition; // 0x54

	// Methods

	// RVA: 0x55B6C0C Offset: 0x55B6C0C VA: 0x55B6C0C
	public void Set(UIUGCHudWidgetSelectorController selector, UIWidget.Pivot pivotType) { }

	// RVA: 0x55B6D0C Offset: 0x55B6D0C VA: 0x55B6D0C
	public bool CheckCondition(UIWidget.Pivot pointType) { }

	// RVA: 0x55B6D7C Offset: 0x55B6D7C VA: 0x55B6D7C Slot: 17
	public override void Record() { }

	// RVA: 0x55B6E24 Offset: 0x55B6E24 VA: 0x55B6E24 Slot: 14
	public override void Execute() { }

	// RVA: 0x55B7048 Offset: 0x55B7048 VA: 0x55B7048 Slot: 15
	public override void UnExecute() { }

	// RVA: 0x55B7190 Offset: 0x55B7190 VA: 0x55B7190 Slot: 16
	public override void Clear() { }

	// RVA: 0x55B6F6C Offset: 0x55B6F6C VA: 0x55B6F6C
	private void GetSign(UIWidget.Pivot pivot, out int signX, out int signY) { }

	// RVA: 0x55B7288 Offset: 0x55B7288 VA: 0x55B7288
	public void .ctor() { }

	// RVA: 0x55B72F8 Offset: 0x55B72F8 VA: 0x55B72F8
	public void <>iFixBaseProxy_Clear() { }
}
