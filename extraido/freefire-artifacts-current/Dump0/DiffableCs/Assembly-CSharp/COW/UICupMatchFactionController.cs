// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICupMatchFactionController : UIPopupWindowController // TypeDefIndex: 16350
{

	// Fields
	public UICupMatchFactionView m_View; // 0xF0
	private UIModelCupMatch m_ModelCupMatch; // 0xF8
	private uint m_CloseDelayCall; // 0x100
	private uint m_CountDownDelayCall; // 0x104
	private int m_CupMatchKey; // 0x108
	private bool m_SetDataReady; // 0x10C

	// Methods

	// RVA: 0x1D56830 Offset: 0x1D56830 VA: 0x1D56830
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D568D4 Offset: 0x1D568D4 VA: 0x1D568D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D56CD0 Offset: 0x1D56CD0 VA: 0x1D56CD0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D56E34 Offset: 0x1D56E34 VA: 0x1D56E34
	public void SetData(int key) { }

	// RVA: 0x1D57154 Offset: 0x1D57154 VA: 0x1D57154
	private void OnEnable() { }

	// RVA: 0x1D57274 Offset: 0x1D57274 VA: 0x1D57274
	private void AnimationEventHandler(string data) { }

	// RVA: 0x1D5760C Offset: 0x1D5760C VA: 0x1D5760C Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x1D57664 Offset: 0x1D57664 VA: 0x1D57664 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x1D576B8 Offset: 0x1D576B8 VA: 0x1D576B8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1D576C0 Offset: 0x1D576C0 VA: 0x1D576C0
	private void <AnimationEventHandler>b__11_0() { }

	// RVA: 0x1D576C8 Offset: 0x1D576C8 VA: 0x1D576C8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D576D0 Offset: 0x1D576D0 VA: 0x1D576D0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1D576D8 Offset: 0x1D576D8 VA: 0x1D576D8
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x1D576E0 Offset: 0x1D576E0 VA: 0x1D576E0
	public bool <>iFixBaseProxy_ClosedByEsc() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 16349
{

	// Fields
	public float delayTime; // 0x10
	public UICupMatchFactionController <>4__this; // 0x18

	// Methods

	// RVA: 0x1D57604 Offset: 0x1D57604 VA: 0x1D57604
	public void .ctor() { }

	// RVA: 0x1D576E8 Offset: 0x1D576E8 VA: 0x1D576E8
	internal void <AnimationEventHandler>b__1() { }
}
