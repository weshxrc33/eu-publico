// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class CSVThreadWork // TypeDefIndex: 39002
{

	// Fields
	public ResourceID resID; // 0x10
	public Type type; // 0x18
	public TextReader csvText; // 0x20
	public bool isDone; // 0x28
	public Action callBack; // 0x30
	public CSVThreadProcessType processType; // 0x38
	public CSVThreadWorkCallback CustomCallBack; // 0x40

	// Methods

	// RVA: 0x71AB278 Offset: 0x71AB278 VA: 0x71AB278
	public void .ctor(CSVThreadProcessType _processType, CSVThreadWorkCallback _CustomCallBack) { }
}
