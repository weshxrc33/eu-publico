// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCCreatorLevelIconController : UIBaseController // TypeDefIndex: 23675
{

	// Fields
	private UIUGCCreatorLevelIconView m_View; // 0xB0
	private uint m_CurrentLevel; // 0xB8
	private GameObject m_LoopAniObj; // 0xC0

	// Methods

	// RVA: 0x40823B8 Offset: 0x40823B8 VA: 0x40823B8
	public static ResourceID GetResourceID() { }

	// RVA: 0x408246C Offset: 0x408246C VA: 0x408246C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4082608 Offset: 0x4082608 VA: 0x4082608 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x4082684 Offset: 0x4082684 VA: 0x4082684
	public void SetCreatorLevel(uint level, bool isSmallStyle = false, bool isLoopAnim = false, bool isShowRationAnim = false) { }

	// RVA: 0x4082A94 Offset: 0x4082A94 VA: 0x4082A94
	public void PlayLoopAnim(bool isShowRationAnim = false) { }

	// RVA: 0x4082E34 Offset: 0x4082E34 VA: 0x4082E34
	protected ResourceID GetArchitectIconResourceID(uint level) { }

	// RVA: 0x408307C Offset: 0x408307C VA: 0x408307C
	public void SetSelectedEffect(bool value) { }

	// RVA: 0x4083140 Offset: 0x4083140 VA: 0x4083140 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x40831A4 Offset: 0x40831A4 VA: 0x40831A4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x408322C Offset: 0x408322C VA: 0x408322C
	private void <PlayLoopAnim>b__7_0(uint ticket, bool isSuccess, Object obj) { }

	// RVA: 0x4083398 Offset: 0x4083398 VA: 0x4083398
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x40833A0 Offset: 0x40833A0 VA: 0x40833A0
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x40833A8 Offset: 0x40833A8 VA: 0x40833A8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
