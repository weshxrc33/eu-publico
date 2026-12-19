// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIInGameBasePopupController : UIPopupWindowController // TypeDefIndex: 22363
{

	// Fields
	protected List<GameObject> PhaseList; // 0xF0
	protected int Phase; // 0xF8
	protected UIButton MaskBtn; // 0x100
	private uint m_DelayCallID; // 0x108
	private float m_DelayShowTime; // 0x10C

	// Methods

	// RVA: 0x3A6C668 Offset: 0x3A6C668 VA: 0x3A6C668 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3A6C728 Offset: 0x3A6C728 VA: 0x3A6C728
	protected void OnClickMaskBtn() { }

	// RVA: 0x3A6C848 Offset: 0x3A6C848 VA: 0x3A6C848
	protected void DelayShowMask() { }

	// RVA: 0x3A6C9CC Offset: 0x3A6C9CC VA: 0x3A6C9CC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3A6C9DC Offset: 0x3A6C9DC VA: 0x3A6C9DC
	private void <DelayShowMask>b__7_0() { }

	// RVA: 0x3A6CA0C Offset: 0x3A6CA0C VA: 0x3A6CA0C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
