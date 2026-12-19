// Dll : Assembly-CSharp.dll
// Namespace: 
public class TaskItemCodeLabelBtn : MonoBehaviour // TypeDefIndex: 543
{

	// Fields
	public UILabel NumberLabel; // 0x20
	public GameObject EnableRoot; // 0x28
	public GameObject DisableRoot; // 0x30
	public UIButton Btn; // 0x38
	public GameObject ErrorIcon; // 0x40
	private int CodeNumber; // 0x48
	private Action<int, TaskItemCodeLabelBtn> inputCallBack; // 0x50

	// Methods

	// RVA: 0x3FAE3BC Offset: 0x3FAE3BC VA: 0x3FAE3BC
	public void InitInfo(int code, bool isEnable, Action<int, TaskItemCodeLabelBtn> callBack) { }

	// RVA: 0x3FAE4B4 Offset: 0x3FAE4B4 VA: 0x3FAE4B4
	public void SetErrorState() { }

	// RVA: 0x3FAE508 Offset: 0x3FAE508 VA: 0x3FAE508
	public void OnInput() { }

	// RVA: 0x3FAE52C Offset: 0x3FAE52C VA: 0x3FAE52C
	public void .ctor() { }
}
