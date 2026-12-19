// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UserButtonArea // TypeDefIndex: 38815
{

	// Fields
	private Vector2 m_Position; // 0x10
	private Vector2 m_Size; // 0x18
	private EInputButtonType m_ButtonType; // 0x20
	private bool m_Enable; // 0x24

	// Methods

	// RVA: 0x7163C1C Offset: 0x7163C1C VA: 0x7163C1C
	public void .ctor(int key, Vector2 pos, Vector2 size, EInputButtonType buttonType, bool isEnable = true) { }

	// RVA: 0x7163C88 Offset: 0x7163C88 VA: 0x7163C88
	public void Update(Vector2 pos, Vector2 size, EInputButtonType buttonType, bool isEnable) { }

	// RVA: 0x7163494 Offset: 0x7163494 VA: 0x7163494
	public bool InButtonRange(Vector2 point) { }

	// RVA: 0x7163C9C Offset: 0x7163C9C VA: 0x7163C9C
	public void Enable(bool v) { }

	// RVA: 0x7163CA4 Offset: 0x7163CA4 VA: 0x7163CA4
	public bool IsEnable() { }
}
