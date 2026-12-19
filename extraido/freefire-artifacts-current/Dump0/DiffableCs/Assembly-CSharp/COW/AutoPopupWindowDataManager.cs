// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AutoPopupWindowDataManager : SingletonModule<AutoPopupWindowDataManager> // TypeDefIndex: 24678
{

	// Fields
	private int strategy; // 0x14
	private List<AutoPopupWindowCtrlData> m_Data; // 0x18

	// Properties
	private string AutoPopupWindowStrategy { get; }

	// Methods

	// RVA: 0x44A4DE4 Offset: 0x44A4DE4 VA: 0x44A4DE4
	private string get_AutoPopupWindowStrategy() { }

	// RVA: 0x44A4ED8 Offset: 0x44A4ED8 VA: 0x44A4ED8 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x44A4F88 Offset: 0x44A4F88 VA: 0x44A4F88 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x44A51C0 Offset: 0x44A51C0 VA: 0x44A51C0
	public int LevelLimit(AutoPopupWindowID windowID) { }

	// RVA: 0x44A53C4 Offset: 0x44A53C4 VA: 0x44A53C4
	public int RegDayLimit(AutoPopupWindowID windowID) { }

	// RVA: 0x44A5588 Offset: 0x44A5588 VA: 0x44A5588
	public void .ctor() { }
}
