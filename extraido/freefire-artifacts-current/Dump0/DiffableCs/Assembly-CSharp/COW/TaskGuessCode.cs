// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TaskGuessCode : BaseTask // TypeDefIndex: 32030
{

	// Fields
	public int MaxNumber; // 0x84
	public int CanInputNumberCount; // 0x88
	public TaskItemCodeLabelBtn CodeInputItemTemplate; // 0x90
	public UIGrid CodeInputGrid; // 0x98
	public List<UILabel> ShowCodeResult; // 0xA0
	public GameObject FinalNumberNoInputRoot; // 0xA8
	public UILabel FinalResultLabel; // 0xB0
	public string CodeInputSound; // 0xB8
	private ResourceID m_CodeInputSoundRes; // 0xC0
	private int m_FinalCode; // 0xC4

	// Methods

	// RVA: 0x54BA488 Offset: 0x54BA488 VA: 0x54BA488 Slot: 4
	public override void OnStart() { }

	// RVA: 0x54BAA7C Offset: 0x54BAA7C VA: 0x54BAA7C
	public void OnCodeInput(int code, TaskItemCodeLabelBtn codeBtn) { }

	// RVA: 0x54BACD8 Offset: 0x54BACD8 VA: 0x54BACD8
	public void .ctor() { }

	// RVA: 0x54BADF4 Offset: 0x54BADF4 VA: 0x54BADF4
	public void <>iFixBaseProxy_OnStart() { }
}
