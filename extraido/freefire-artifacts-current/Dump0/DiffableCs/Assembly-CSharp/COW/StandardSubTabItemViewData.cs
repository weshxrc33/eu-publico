// Dll : Assembly-CSharp.dll
// Namespace: COW
public class StandardSubTabItemViewData // TypeDefIndex: 19236
{

	// Fields
	public string tabName; // 0x10
	public ETipsType tipType; // 0x18
	public EEventTag eventTag; // 0x1C
	public Action onClick; // 0x20
	public object extraPara; // 0x28
	public bool hasRedPoint; // 0x30
	public bool useNewRedPoint; // 0x31
	public Action onTipChange; // 0x38
	public Func<bool, bool> canClick; // 0x40
	public Func<bool> canShow; // 0x48

	// Methods

	// RVA: 0x2B000D8 Offset: 0x2B000D8 VA: 0x2B000D8
	public void .ctor(string tabName, ETipsType tipType = 0, EEventTag eventTag = 0, Func<bool, bool> canClick, Func<bool> canShow) { }
}
