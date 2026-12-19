// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICupMatchChampionController : UIPopupWindowController // TypeDefIndex: 16337
{

	// Fields
	private UICupMatchChampionView m_View; // 0xF0
	private int m_CupMatchKey; // 0xF8
	private uint m_CloseDelayCall; // 0xFC
	private uint m_CountDownDelayCall; // 0x100
	private UIModelCupMatch m_ModelCupMatch; // 0x108

	// Methods

	// RVA: 0x1D44EEC Offset: 0x1D44EEC VA: 0x1D44EEC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D44F90 Offset: 0x1D44F90 VA: 0x1D44F90 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D45380 Offset: 0x1D45380 VA: 0x1D45380 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D454E4 Offset: 0x1D454E4 VA: 0x1D454E4
	public void SetData(int key) { }

	// RVA: 0x1D455A4 Offset: 0x1D455A4 VA: 0x1D455A4
	private void RefreshTeamInfo() { }

	// RVA: 0x1D4574C Offset: 0x1D4574C VA: 0x1D4574C
	private void RefreshCupMatchIcon() { }

	// RVA: 0x1D458BC Offset: 0x1D458BC VA: 0x1D458BC
	private void AnimationEventHandler(string data) { }

	// RVA: 0x1D45C54 Offset: 0x1D45C54 VA: 0x1D45C54 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x1D45CAC Offset: 0x1D45CAC VA: 0x1D45CAC Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x1D45D00 Offset: 0x1D45D00 VA: 0x1D45D00
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1D45D08 Offset: 0x1D45D08 VA: 0x1D45D08
	private void <AnimationEventHandler>b__11_0() { }

	// RVA: 0x1D45D10 Offset: 0x1D45D10 VA: 0x1D45D10
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D45D18 Offset: 0x1D45D18 VA: 0x1D45D18
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1D45D20 Offset: 0x1D45D20 VA: 0x1D45D20
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x1D45D28 Offset: 0x1D45D28 VA: 0x1D45D28
	public bool <>iFixBaseProxy_ClosedByEsc() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 16336
{

	// Fields
	public float delayTime; // 0x10
	public UICupMatchChampionController <>4__this; // 0x18

	// Methods

	// RVA: 0x1D45C4C Offset: 0x1D45C4C VA: 0x1D45C4C
	public void .ctor() { }

	// RVA: 0x1D45D30 Offset: 0x1D45D30 VA: 0x1D45D30
	internal void <AnimationEventHandler>b__1() { }
}
