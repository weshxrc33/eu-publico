// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class InWaterCarController : RCC_CarControllerV3, IAGFFDHGHBP // TypeDefIndex: 37919
{

	// Fields
	public Transform VehicleBody; // 0x298
	public Animation AnimCompnent; // 0x2A0
	public string InWaterSoundClip; // 0x2A8
	private bool GNKMAAOCCPB; // 0x2B0
	private Vector3 NJOOPOKCOBK; // 0x2B4
	private CarInWaterParam NIAEJLJIINF; // 0x2C0
	[Header("Lean Params")]
	public float MaxVerticalLean; // 0x2C8
	public float MaxHorizontalLean; // 0x2CC
	public float VerticalLeanScale; // 0x2D0
	public float HorizontalLeanScale; // 0x2D4
	public float VerticalLeanSlow; // 0x2D8
	public float HorizontalLeanSlow; // 0x2DC
	private float EJCMDFHADJI; // 0x2E0
	private float AGLLCIKKICI; // 0x2E4
	public float m_MinAudioValumn; // 0x2E8
	public float m_MinAudioPitch; // 0x2EC
	private GameObject FAJMHALAJHM; // 0x2F0
	private AudioSource ALCGPILIAPB; // 0x2F8
	[Header("Effects")]
	public VehicleEffect[] WaterEffects; // 0x300
	private bool FPJLKOCPOHM; // 0x308
	private float JFDIOGMIEOL; // 0x30C
	private float OKILEKJCAKA; // 0x310
	private bool NHPGOBLDAAK; // 0x314
	private Collider KPJKBODHKMA; // 0x318
	private float ECDBAMJLNOM; // 0x320
	private IEnumerator AFPDICADFBH; // 0x328

	// Properties
	public bool JLHHHKHHBDH { get; }
	public override bool IMIPPAPHMKE { get; }
	private float HGDFBHBFLKH { get; }

	// Methods

	// RVA: 0x6DD7B10 Offset: 0x6DD7B10 VA: 0x6DD7B10 Slot: 61
	public bool get_IsPlayingShapeAnim() { }

	// RVA: 0x6DD7B70 Offset: 0x6DD7B70 VA: 0x6DD7B70 Slot: 48
	public override bool get_IsGrounded() { }

	// RVA: 0x6DD7BCC Offset: 0x6DD7BCC VA: 0x6DD7BCC Slot: 54
	public void Init(CarInWaterParam GMDLNNBJEIN, VehicleControllerInterface GDODMJMMAEM) { }

	// RVA: 0x6DD7C70 Offset: 0x6DD7C70 VA: 0x6DD7C70 Slot: 50
	public override void StartEngine() { }

	// RVA: 0x6DD8048 Offset: 0x6DD8048 VA: 0x6DD8048 Slot: 49
	public override void KillEngine() { }

	[IDTag(0)]
	// RVA: 0x6DD8268 Offset: 0x6DD8268 VA: 0x6DD8268 Slot: 51
	public override void VehicleUpdateInput(bool HLFBFFIAEEL, bool MHJBALOJNHD, Vector3 FBGMAMGKDJM) { }

	[IDTag(1)]
	// RVA: 0x6DD8334 Offset: 0x6DD8334 VA: 0x6DD8334 Slot: 52
	public override void VehicleUpdateInput(float HLFBFFIAEEL, float MHJBALOJNHD, Vector3 FBGMAMGKDJM) { }

	// RVA: 0x6DD8408 Offset: 0x6DD8408 VA: 0x6DD8408 Slot: 53
	public override void VehicleLazyFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6DD8498 Offset: 0x6DD8498 VA: 0x6DD8498
	private void GMLGNOIDELN() { }

	// RVA: 0x6DD8670 Offset: 0x6DD8670 VA: 0x6DD8670
	private void LDCBJINGOCG(RCC_WheelCollider CHCDFOMHGJK) { }

	// RVA: 0x6DD86E0 Offset: 0x6DD86E0 VA: 0x6DD86E0 Slot: 56
	public void UpdateInWater(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6DD87A4 Offset: 0x6DD87A4 VA: 0x6DD87A4
	private void OBAHMIKMEFG(float JFNNEFJACOK) { }

	// RVA: 0x6DD89C0 Offset: 0x6DD89C0 VA: 0x6DD89C0
	private void HMLGHPHOKKN(float JFNNEFJACOK) { }

	// RVA: 0x6DD8F0C Offset: 0x6DD8F0C VA: 0x6DD8F0C Slot: 55
	public void EnterWaterTrigger(Collider IOKLCGOOKLO) { }

	// RVA: 0x6DD9164 Offset: 0x6DD9164 VA: 0x6DD9164 Slot: 59
	public void ExitWater(bool DJAPGDOLPOC) { }

	// RVA: 0x6DD91CC Offset: 0x6DD91CC VA: 0x6DD91CC Slot: 58
	public bool HasExitedWater() { }

	// RVA: 0x6DD9234 Offset: 0x6DD9234 VA: 0x6DD9234
	private bool PODBFFOGAEP(float HHFFAAOGFMO) { }

	// RVA: 0x6DD9370 Offset: 0x6DD9370 VA: 0x6DD9370 Slot: 57
	public bool CheckEnteredWater(int GPBEOBIOCGK) { }

	// RVA: 0x6DD8E10 Offset: 0x6DD8E10 VA: 0x6DD8E10 Slot: 62
	public bool CheckExitedWater(int GPBEOBIOCGK) { }

	// RVA: 0x6DD9464 Offset: 0x6DD9464 VA: 0x6DD9464
	private bool PDNMHBFDLKA() { }

	// RVA: 0x6DD9648 Offset: 0x6DD9648 VA: 0x6DD9648
	public void DisableWheelSimulation(bool HCMOMEBOODN) { }

	// RVA: 0x6DD96DC Offset: 0x6DD96DC VA: 0x6DD96DC Slot: 60
	public void PlayTransformingAnim(bool IKFEMMHCFIK, bool ACGKNDNPAMM) { }

	// RVA: 0x6DD999C Offset: 0x6DD999C VA: 0x6DD999C
	protected void KNGHKFEGINM() { }

	[IteratorStateMachine]
	// RVA: 0x6DD98D4 Offset: 0x6DD98D4 VA: 0x6DD98D4
	private IEnumerator ILOJDADDLDM(bool IKFEMMHCFIK) { }

	// RVA: 0x6DD9D88 Offset: 0x6DD9D88 VA: 0x6DD9D88
	private AnimationState HMOPCDHMDEO() { }

	// RVA: 0x6DD9A5C Offset: 0x6DD9A5C VA: 0x6DD9A5C
	private void GAJCELMBPGO(bool IKFEMMHCFIK) { }

	[IteratorStateMachine]
	// RVA: 0x6DD9B20 Offset: 0x6DD9B20 VA: 0x6DD9B20
	private IEnumerator MJECMFJGPIM(bool IKFEMMHCFIK, float KOLAMDENAOM) { }

	// RVA: 0x6DD9C00 Offset: 0x6DD9C00 VA: 0x6DD9C00
	private void IBMFGKBINMO() { }

	// RVA: 0x6DD7CDC Offset: 0x6DD7CDC VA: 0x6DD7CDC
	private void NDKJOEPBJBG() { }

	// RVA: 0x6DD80B4 Offset: 0x6DD80B4 VA: 0x6DD80B4
	private void PLJIEFOEGIF() { }

	// RVA: 0x6DD8BDC Offset: 0x6DD8BDC VA: 0x6DD8BDC
	private void ANAECEGJMPH() { }

	// RVA: 0x6DDA12C Offset: 0x6DDA12C VA: 0x6DDA12C
	private float ELLDOFCNIEF() { }

	// RVA: 0x6DD8D48 Offset: 0x6DD8D48 VA: 0x6DD8D48
	private void PELDMAOIMBC() { }

	// RVA: 0x6DDA248 Offset: 0x6DDA248 VA: 0x6DDA248
	public void .ctor() { }

	// RVA: 0x6DDA274 Offset: 0x6DDA274 VA: 0x6DDA274
	public bool <>iFixBaseProxy_get_IsGrounded() { }

	// RVA: 0x6DDA27C Offset: 0x6DDA27C VA: 0x6DDA27C
	public void <>iFixBaseProxy_StartEngine() { }

	// RVA: 0x6DDA284 Offset: 0x6DDA284 VA: 0x6DDA284
	public void <>iFixBaseProxy_KillEngine() { }

	// RVA: 0x6DDA28C Offset: 0x6DDA28C VA: 0x6DDA28C
	public void <>iFixBaseProxy_VehicleUpdateInput(bool P0, bool P1, Vector3 P2) { }

	// RVA: 0x6DDA294 Offset: 0x6DDA294 VA: 0x6DDA294
	public void <>iFixBaseProxy_VehicleUpdateInput(float P0, float P1, Vector3 P2) { }

	// RVA: 0x6DDA29C Offset: 0x6DDA29C VA: 0x6DDA29C
	public void <>iFixBaseProxy_VehicleLazyFixedUpdate(float P0, float P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class MHHIHPFIBMJ : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 37917
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public InWaterCarController GNOIJAKDDPN; // 0x20
	public bool IKFEMMHCFIK; // 0x28
	public float KOLAMDENAOM; // 0x2C
	private bool PCELEEEJAAG; // 0x30
	private float EHGFPFKFELJ; // 0x34
	private AnimationState DLHGFIAJDMG; // 0x38
	private float JHOCEACCODD; // 0x40
	private float JLFLOPOPFFC; // 0x44
	private float CCNBIEJIADB; // 0x48
	private float KDDOFOEGOBE; // 0x4C
	private float FKKFJJHEFJF; // 0x50
	private float DHIIPLHLNKJ; // 0x54

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x6DDA100 Offset: 0x6DDA100 VA: 0x6DDA100
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x6DDA2A4 Offset: 0x6DDA2A4 VA: 0x6DDA2A4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6DDA2A8 Offset: 0x6DDA2A8 VA: 0x6DDA2A8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6DDAD18 Offset: 0x6DDAD18 VA: 0x6DDAD18 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6DDAD20 Offset: 0x6DDAD20 VA: 0x6DDAD20 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6DDAD60 Offset: 0x6DDAD60 VA: 0x6DDAD60 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class PCCMBJPPOEA : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 37918
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public bool IKFEMMHCFIK; // 0x20
	public InWaterCarController GNOIJAKDDPN; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x6DD9D5C Offset: 0x6DD9D5C VA: 0x6DD9D5C
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x6DDAD68 Offset: 0x6DDAD68 VA: 0x6DDAD68 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6DDAD6C Offset: 0x6DDAD6C VA: 0x6DDAD6C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6DDAEBC Offset: 0x6DDAEBC VA: 0x6DDAEBC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6DDAEC4 Offset: 0x6DDAEC4 VA: 0x6DDAEC4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6DDAF04 Offset: 0x6DDAF04 VA: 0x6DDAF04 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
