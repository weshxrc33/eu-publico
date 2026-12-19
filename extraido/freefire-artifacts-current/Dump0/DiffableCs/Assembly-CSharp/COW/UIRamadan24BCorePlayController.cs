// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRamadan24BCorePlayController : UIMilestone_BaseCorePlayController // TypeDefIndex: 15008
{

	// Fields
	private UIRamadan24BCorePlayView m_View; // 0xC0
	private SkeletonAnimation m_KellySpineAnim; // 0xC8
	private readonly float NormalSpeed; // 0xD0
	private readonly float AccSpeed; // 0xD4
	private readonly string Walk; // 0xD8
	private readonly string Run; // 0xE0
	private readonly string Ramadan_Cutscene; // 0xE8
	private readonly string[] TreeAnims; // 0xF0
	private readonly float MinTreeSpineAnimPoint; // 0xF8
	private readonly float MaxTreeSpineAnimPoint; // 0xFC
	private uint m_DelayKey; // 0x100
	private int m_BackgroundIndex; // 0x104
	private GameObject[] m_BackgroundGos; // 0x108
	private Animator m_BgAnimator; // 0x110
	private Animator m_TreeAnimator; // 0x118
	private SkeletonAnimation m_TreeSpineAnim; // 0x120
	private float m_NextAnimPoint; // 0x128
	private bool m_Start; // 0x12C
	private bool m_isFirst; // 0x12D

	// Methods

	// RVA: 0x180ED00 Offset: 0x180ED00 VA: 0x180ED00
	public static ResourceID GetResourceID() { }

	// RVA: 0x180EDAC Offset: 0x180EDAC VA: 0x180EDAC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x180F250 Offset: 0x180F250 VA: 0x180F250 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x180F314 Offset: 0x180F314 VA: 0x180F314 Slot: 58
	public override float PlayFirstInAnim() { }

	// RVA: 0x180F4E8 Offset: 0x180F4E8 VA: 0x180F4E8 Slot: 56
	public override float PlayEnterAnim() { }

	// RVA: 0x180F60C Offset: 0x180F60C VA: 0x180F60C Slot: 57
	public override void InitSetting() { }

	// RVA: 0x180F660 Offset: 0x180F660 VA: 0x180F660 Slot: 59
	public override void InitInfo() { }

	// RVA: 0x180F860 Offset: 0x180F860 VA: 0x180F860 Slot: 60
	public override bool PlayMileageAccAnim(uint mileage, Action callback) { }

	// RVA: 0x180FBE4 Offset: 0x180FBE4 VA: 0x180FBE4 Slot: 61
	public override bool SkipAnim() { }

	// RVA: 0x180FE18 Offset: 0x180FE18 VA: 0x180FE18 Slot: 62
	public override void RefershRegionBackground() { }

	// RVA: 0x180F108 Offset: 0x180F108 VA: 0x180F108
	private void RamdonTreeAnimation() { }

	// RVA: 0x181003C Offset: 0x181003C VA: 0x181003C
	private void Update() { }

	// RVA: 0x18100D8 Offset: 0x18100D8 VA: 0x18100D8
	public void .ctor() { }

	// RVA: 0x18102A8 Offset: 0x18102A8 VA: 0x18102A8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x18102B0 Offset: 0x18102B0 VA: 0x18102B0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 15007
{

	// Fields
	public UIRamadan24BCorePlayController <>4__this; // 0x10
	public Action callback; // 0x18

	// Methods

	// RVA: 0x180FBDC Offset: 0x180FBDC VA: 0x180FBDC
	public void .ctor() { }

	// RVA: 0x18102B8 Offset: 0x18102B8 VA: 0x18102B8
	internal void <PlayMileageAccAnim>b__0() { }
}
