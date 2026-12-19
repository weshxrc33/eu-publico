// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIPopWindowFrameStyle : MonoBehaviour // TypeDefIndex: 18234
{

	// Fields
	[HideInInspector]
	public UIPopupWindowController parentPopupWindow; // 0x20
	public UIFrameSize frameSize; // 0x28
	public string titleKey; // 0x30
	public bool unuseCloseBtn; // 0x38
	[HideInInspector]
	public UIPopWindowFrameController frameController; // 0x40

	// Methods

	// RVA: 0x26C2434 Offset: 0x26C2434 VA: 0x26C2434
	public void InitStyle(GameObject framePrefab, UIBaseController parentController) { }

	// RVA: 0x26C2568 Offset: 0x26C2568 VA: 0x26C2568
	public static ResourceID GetFrameResourceId(UIFrameSize size) { }

	// RVA: 0x26C294C Offset: 0x26C294C VA: 0x26C294C
	public void UpdateFrameTitleKey(string newKey) { }

	// RVA: 0x26C2A20 Offset: 0x26C2A20 VA: 0x26C2A20
	public void UpdateCloseBtnView(bool isShow) { }

	// RVA: 0x26C2A88 Offset: 0x26C2A88 VA: 0x26C2A88
	public void .ctor() { }
}
