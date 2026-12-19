// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PopMenuData // TypeDefIndex: 22980
{

	// Fields
	public string Text; // 0x10
	public Action<object> Callback; // 0x18
	public object Data; // 0x20
	public bool Selected; // 0x28
	public bool CanSelect; // 0x29
	public ResourceID spriteRes; // 0x2C
	public string spritename; // 0x30
	public string SelectTip; // 0x38
	public EEventTag TagType; // 0x40
	public List<PopMenuData> SubMenuData; // 0x48
	public bool IsDownLoadIconActive; // 0x50
	public bool IsBadgeIcon; // 0x51
	public bool IsShowTypeIcon; // 0x52
	public int TitleLeftAnchor; // 0x54
	public Color TypeIconColor; // 0x58
	public bool IsRoleIcon; // 0x68

	// Methods

	// RVA: 0x3D5DFFC Offset: 0x3D5DFFC VA: 0x3D5DFFC
	public void .ctor() { }
}
