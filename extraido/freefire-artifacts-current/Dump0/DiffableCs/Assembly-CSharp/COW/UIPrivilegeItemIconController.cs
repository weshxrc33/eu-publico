// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPrivilegeItemIconController : MonoBehaviour // TypeDefIndex: 23059
{

	// Fields
	public UIButton m_Btn; // 0x20
	public UISprite m_Icon; // 0x28
	public int m_Index; // 0x30
	public Action<int> m_OnPrivilegeItemClick; // 0x38

	// Methods

	// RVA: 0x3D9BBC8 Offset: 0x3D9BBC8 VA: 0x3D9BBC8
	public void SetIcon(ResourceID iconRes) { }

	// RVA: 0x3D9BC84 Offset: 0x3D9BC84 VA: 0x3D9BC84
	public void SetOnClick(Action<int> onClick, int index) { }

	// RVA: 0x3D9BE08 Offset: 0x3D9BE08 VA: 0x3D9BE08
	private void OnBtnClick() { }

	// RVA: 0x3D9BE80 Offset: 0x3D9BE80 VA: 0x3D9BE80
	public int GetHeight() { }

	// RVA: 0x3D9BF54 Offset: 0x3D9BF54 VA: 0x3D9BF54
	public int GetWidth() { }

	// RVA: 0x3D9C028 Offset: 0x3D9C028 VA: 0x3D9C028
	public void .ctor() { }
}
