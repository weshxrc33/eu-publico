// Dll : Assembly-CSharp.dll
// Namespace: COW
public class KeyActionSettingData : CSVBaseData // TypeDefIndex: 11608
{

	// Fields
	public int ID; // 0x10
	public EKeyActionType KeyActionType; // 0x14
	public string KeyActionName; // 0x18
	public string KeyActionNameKey; // 0x20
	public KeyCode DefaultKeyCode; // 0x28
	public bool EnableModify; // 0x2C
	public bool ShowKeyCodeOnHud; // 0x2D
	public bool UnLockCursor; // 0x2E
	public bool EnableRepeat; // 0x2F

	// Methods

	// RVA: 0x4CA7138 Offset: 0x4CA7138 VA: 0x4CA7138 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4CA7194 Offset: 0x4CA7194 VA: 0x4CA7194 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4CA75C4 Offset: 0x4CA75C4 VA: 0x4CA75C4
	public void .ctor() { }

	// RVA: 0x4CA764C Offset: 0x4CA764C VA: 0x4CA764C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4CA7698 Offset: 0x4CA7698 VA: 0x4CA7698
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
