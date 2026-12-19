// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class PetAnimComponent : PetAnimComponentBase // TypeDefIndex: 36609
{

	// Fields
	public GameObject RenderObject; // 0x70
	public Transform ShowHideEffectPoint; // 0x78
	public AnimationClip AppearAnim; // 0x80
	public AnimationClip DisappearAnim; // 0x88
	public float ShowHideDelay; // 0x90
	private Action LDKBKMKPBJB; // 0x98

	// Methods

	// RVA: 0x694B644 Offset: 0x694B644 VA: 0x694B644
	public void ChangeAnimCtrlAndModel(GameObject CDHOHPLEAOL, bool JKICCNIMKMJ) { }

	// RVA: 0x694C660 Offset: 0x694C660 VA: 0x694C660 Slot: 6
	protected override void IPCJHGMGPLF(bool ILHIGADHFDM, out bool BDAFLOKOEEG, out bool CDEAODPNDKA) { }

	// RVA: 0x694AC38 Offset: 0x694AC38 VA: 0x694AC38
	public void UpdateAnim(JNKPELKGKIG BHGFJPDDIAD, byte JBHEOGJJMGB) { }

	// RVA: 0x69483A0 Offset: 0x69483A0 VA: 0x69483A0
	public void ForceUpdateAnim() { }

	// RVA: 0x694C8B4 Offset: 0x694C8B4 VA: 0x694C8B4
	private void GKAOKKPEEPE(JNKPELKGKIG BHGFJPDDIAD, byte JBHEOGJJMGB, bool MIEDBCEDIEL) { }

	// RVA: 0x694CCFC Offset: 0x694CCFC VA: 0x694CCFC Slot: 8
	protected override void KMJKKNLMECH() { }

	// RVA: 0x694CE14 Offset: 0x694CE14 VA: 0x694CE14 Slot: 9
	protected override void JCNBHBCALGL(ResourceID MGLNGCPFCNP) { }

	// RVA: 0x694CD9C Offset: 0x694CD9C VA: 0x694CD9C
	private void ALPLLBAJKKI() { }

	// RVA: 0x694CE90 Offset: 0x694CE90 VA: 0x694CE90
	public void ClearShowHideCallback() { }

	// RVA: 0x694C968 Offset: 0x694C968 VA: 0x694C968
	private void MNDPNBCDHKE() { }

	// RVA: 0x694CC10 Offset: 0x694CC10 VA: 0x694CC10
	public void PlayDefaultIdle() { }

	// RVA: 0x69485C4 Offset: 0x69485C4 VA: 0x69485C4
	public void PlayShowAnim(Action PKDILIFGKIM) { }

	// RVA: 0x694B9F0 Offset: 0x694B9F0 VA: 0x694B9F0
	public void PlayHideAnim(Action PKDILIFGKIM) { }

	// RVA: 0x694CFBC Offset: 0x694CFBC VA: 0x694CFBC
	private void NNJPNJIAIOD(AnimationClip GHEGOIDHCGI, ResourceID MIGLAKFDFPP, Action PKDILIFGKIM, float DBGIMPBACGM) { }

	// RVA: 0x6948650 Offset: 0x6948650 VA: 0x6948650
	public void OnShowHideImmediately(bool EFOAPKBHKGO) { }

	[IteratorStateMachine]
	// RVA: 0x694D5CC Offset: 0x694D5CC VA: 0x694D5CC
	private IEnumerator JAHDOPPIBBE(float DBGIMPBACGM) { }

	// RVA: 0x694D6B8 Offset: 0x694D6B8 VA: 0x694D6B8
	public void .ctor() { }

	// RVA: 0x694D7A8 Offset: 0x694D7A8 VA: 0x694D7A8
	public void <>iFixBaseProxy_IPCJHGMGPLF(bool P0, out bool P1, out bool P2) { }

	// RVA: 0x694D8A8 Offset: 0x694D8A8 VA: 0x694D8A8
	public void <>iFixBaseProxy_KMJKKNLMECH() { }

	// RVA: 0x694D960 Offset: 0x694D960 VA: 0x694D960
	public void <>iFixBaseProxy_JCNBHBCALGL(ResourceID P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class JPJFLNMBNAM : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 36608
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public float DBGIMPBACGM; // 0x20
	public PetAnimComponent GNOIJAKDDPN; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x694D68C Offset: 0x694D68C VA: 0x694D68C
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x694DA18 Offset: 0x694DA18 VA: 0x694DA18 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x694DA1C Offset: 0x694DA1C VA: 0x694DA1C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x694DAE0 Offset: 0x694DAE0 VA: 0x694DAE0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x694DAE8 Offset: 0x694DAE8 VA: 0x694DAE8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x694DB28 Offset: 0x694DB28 VA: 0x694DB28 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
