// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class CameraModePhotoTemplateCamera : FollowCamera // TypeDefIndex: 34288
{

	// Fields
	private AvatarManager KMGNMHOCCKJ; // 0x1A0
	private EPPlayerInfo LHPKDCKADKB; // 0x1A8
	private bool NKNFPDEBBBG; // 0x1B0
	private Vector3 KBAAJGEHOHD; // 0x1B4
	private float EKFDFOPJHLI; // 0x1C0
	private float HFFNBHAEBDN; // 0x1C4
	private Vector3 NKKAMGJJGJC; // 0x1C8
	private float IPKMPMDIDDO; // 0x1D4
	private CameraTemplateData GPDIIJNBEML; // 0x1D8

	// Methods

	// RVA: 0x5E08688 Offset: 0x5E08688 VA: 0x5E08688 Slot: 7
	public override void OnCameraChanged() { }

	// RVA: 0x5E086F4 Offset: 0x5E086F4 VA: 0x5E086F4 Slot: 8
	public override void OnCameraUnLoaded() { }

	[IDTag(1)]
	// RVA: 0x5E08AF8 Offset: 0x5E08AF8 VA: 0x5E08AF8
	public void SetTemplateParam(CameraTemplateData ONNPAJDBKAE) { }

	[IDTag(0)]
	// RVA: 0x5E08BB0 Offset: 0x5E08BB0 VA: 0x5E08BB0
	public void SetTemplateParam(Vector3 POAFLFGBCIE, float IGIIPOPMDNF, float ANFOLGHKDLL, float DIBNGFLNGMM, bool DOAMHLILEEO, bool JCLIPAIBGPC, uint MPAEFIMLOGD) { }

	// RVA: 0x5E08870 Offset: 0x5E08870 VA: 0x5E08870
	private void FHGHABIBPHO() { }

	// RVA: 0x5E09680 Offset: 0x5E09680 VA: 0x5E09680
	public bool IsInFreezePhotoTemplate() { }

	// RVA: 0x5E09E18 Offset: 0x5E09E18 VA: 0x5E09E18 Slot: 19
	protected override float LCJICMLCLHL(Player EBJFCDMDKEM) { }

	// RVA: 0x5E09F14 Offset: 0x5E09F14 VA: 0x5E09F14 Slot: 20
	protected override float BGDNHMLEMFE(Player EBJFCDMDKEM, Vector3 FAPKNIHHJEK, Vector3 BBPIPPENHKJ) { }

	// RVA: 0x5E09FD0 Offset: 0x5E09FD0 VA: 0x5E09FD0 Slot: 21
	protected override float EGHHIJCDEFL(Player EBJFCDMDKEM) { }

	// RVA: 0x5E092C8 Offset: 0x5E092C8 VA: 0x5E092C8
	private Vector3 OLDANENMDPN() { }

	// RVA: 0x5E0A038 Offset: 0x5E0A038 VA: 0x5E0A038 Slot: 4
	protected override void CJNDODJLACC() { }

	// RVA: 0x5E0979C Offset: 0x5E0979C VA: 0x5E0979C
	private void PJENDHLOGCM(bool EFOAPKBHKGO) { }

	[IteratorStateMachine]
	// RVA: 0x5E0A4B4 Offset: 0x5E0A4B4 VA: 0x5E0A4B4
	protected IEnumerator OLEPEFCIJFP(AvatarManager.GPLKFKCPKLO IBAANHGFAFH) { }

	// RVA: 0x5E089F0 Offset: 0x5E089F0 VA: 0x5E089F0
	public void DestroyFreezeTemplateAvatar() { }

	// RVA: 0x5E0A5AC Offset: 0x5E0A5AC VA: 0x5E0A5AC
	public void .ctor() { }

	// RVA: 0x5E0A634 Offset: 0x5E0A634 VA: 0x5E0A634
	public void <>iFixBaseProxy_OnCameraChanged() { }

	// RVA: 0x5E0A63C Offset: 0x5E0A63C VA: 0x5E0A63C
	public void <>iFixBaseProxy_OnCameraUnLoaded() { }

	// RVA: 0x5E0A690 Offset: 0x5E0A690 VA: 0x5E0A690
	public float <>iFixBaseProxy_LCJICMLCLHL(Player P0) { }

	// RVA: 0x5E0A698 Offset: 0x5E0A698 VA: 0x5E0A698
	public float <>iFixBaseProxy_BGDNHMLEMFE(Player P0, Vector3 P1, Vector3 P2) { }

	// RVA: 0x5E0A6A0 Offset: 0x5E0A6A0 VA: 0x5E0A6A0
	public float <>iFixBaseProxy_EGHHIJCDEFL(Player P0) { }

	// RVA: 0x5E0A6A8 Offset: 0x5E0A6A8 VA: 0x5E0A6A8
	public void <>iFixBaseProxy_CJNDODJLACC() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class IFHFFKOMGMB : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 34287
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public CameraModePhotoTemplateCamera GNOIJAKDDPN; // 0x20
	public AvatarManager.GPLKFKCPKLO IBAANHGFAFH; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5E0A580 Offset: 0x5E0A580 VA: 0x5E0A580
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x5E0A6B0 Offset: 0x5E0A6B0 VA: 0x5E0A6B0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5E0A6B4 Offset: 0x5E0A6B4 VA: 0x5E0A6B4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5E0A9A0 Offset: 0x5E0A9A0 VA: 0x5E0A9A0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5E0A9A8 Offset: 0x5E0A9A8 VA: 0x5E0A9A8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5E0A9E8 Offset: 0x5E0A9E8 VA: 0x5E0A9E8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
