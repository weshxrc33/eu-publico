// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudMapThrowerItem : MonoBehaviour // TypeDefIndex: 17390
{

	// Fields
	public UISprite ItemNormalBG; // 0x20
	public UISprite ItemSelectBG; // 0x28
	public UISprite ItemTxtBG; // 0x30
	public float StartAngle1; // 0x38
	public float EndAngle1; // 0x3C
	public float StartAngle2; // 0x40
	public float EndAngle2; // 0x44
	private uint m_ItemId; // 0x48
	private bool m_IsSelect; // 0x4C

	// Methods

	// RVA: 0x22334D4 Offset: 0x22334D4 VA: 0x22334D4
	private void SetGameObjectActive(GameObject go, bool flag) { }

	// RVA: 0x22335DC Offset: 0x22335DC VA: 0x22335DC
	public void SetConfigData(uint itemId) { }

	// RVA: 0x2233744 Offset: 0x2233744 VA: 0x2233744
	public void SetSelectState(bool isSelect) { }

	// RVA: 0x22338D4 Offset: 0x22338D4 VA: 0x22338D4
	public void SendMapThrowerRequest() { }

	// RVA: 0x2233B5C Offset: 0x2233B5C VA: 0x2233B5C
	public void .ctor() { }
}
