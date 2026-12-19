// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public abstract class UICommonBonusIconController : UIBaseController // TypeDefIndex: 20171
{

	// Fields
	protected UICommonBonusIconView m_View; // 0xB0
	protected readonly StringBuilder m_StringBuilder; // 0xB8

	// Methods

	// RVA: 0x2F7C25C Offset: 0x2F7C25C VA: 0x2F7C25C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F7C408 Offset: 0x2F7C408 VA: 0x2F7C408
	private void AddEventDelegate() { }

	//  Slot: 56
	protected abstract void OnShowTipsBtnClick();

	//  Slot: 57
	protected abstract void RefreshVisibilityInternal();

	// RVA: 0x2F7C508 Offset: 0x2F7C508 VA: 0x2F7C508
	private void SetDepth(int depth) { }

	// RVA: 0x2F7C618 Offset: 0x2F7C618 VA: 0x2F7C618
	private void SetBonusIconColor(string colorStr) { }

	// RVA: 0x2F7C6D0 Offset: 0x2F7C6D0 VA: 0x2F7C6D0
	public void RefreshStatus() { }

	// RVA: 0x2F7C73C Offset: 0x2F7C73C VA: 0x2F7C73C
	public void Init(float scale, int depth, string colorStr) { }

	// RVA: 0x2F7C800 Offset: 0x2F7C800 VA: 0x2F7C800
	protected void .ctor() { }

	// RVA: 0x2F7C8B4 Offset: 0x2F7C8B4 VA: 0x2F7C8B4
	public void <>iFixBaseProxy_OnUIInit() { }
}
