// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISeasonYearPopUpController : UIPopupWindowController // TypeDefIndex: 19011
{

	// Fields
	public UISeasonYearPopUpView m_View; // 0xF0
	public uint m_PopAnimDelayCall; // 0xF8
	public ESeasonYearMainAnimType m_MainAnimType; // 0xFC
	protected bool ISChangeYearPop; // 0x100

	// Methods

	// RVA: 0x29D435C Offset: 0x29D435C VA: 0x29D435C
	public static ResourceID GetResourceID() { }

	// RVA: 0x29C7D98 Offset: 0x29C7D98 VA: 0x29C7D98 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29C8084 Offset: 0x29C8084 VA: 0x29C8084 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x29D4408 Offset: 0x29D4408 VA: 0x29D4408 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x29C85D0 Offset: 0x29C85D0 VA: 0x29C85D0 Slot: 78
	public virtual void PlayAnim() { }

	// RVA: 0x29C87DC Offset: 0x29C87DC VA: 0x29C87DC Slot: 79
	public virtual float GetAnimLength() { }

	// RVA: 0x29C890C Offset: 0x29C890C VA: 0x29C890C Slot: 80
	public virtual void SetView(ESeasonYearMainAnimType mainAnimType) { }

	// RVA: 0x29C8528 Offset: 0x29C8528 VA: 0x29C8528
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x29D4464 Offset: 0x29D4464 VA: 0x29D4464
	private void <PlayAnim>b__8_0() { }

	// RVA: 0x29D446C Offset: 0x29D446C VA: 0x29D446C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x29D4474 Offset: 0x29D4474 VA: 0x29D4474
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x29D447C Offset: 0x29D447C VA: 0x29D447C
	public bool <>iFixBaseProxy_ClosedByEsc() { }
}
