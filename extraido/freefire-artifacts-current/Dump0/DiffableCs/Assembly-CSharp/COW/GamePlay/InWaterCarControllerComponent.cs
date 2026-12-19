// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class InWaterCarControllerComponent : MonoBehaviour, IAGFFDHGHBP // TypeDefIndex: 37922
{

	// Fields
	private VehicleControllerInterface NJLKPGHJPNP; // 0x20
	private BGNJKJNOOAI FBAHCNCIHKH; // 0x28
	public Rigidbody rigid; // 0x30
	public Transform VehicleBody; // 0x38
	public bool EnableBodyRotation; // 0x40
	public Animation AnimCompnent; // 0x48
	public string InWaterSoundClip; // 0x50
	private bool GNKMAAOCCPB; // 0x58
	private Vector3 NJOOPOKCOBK; // 0x5C
	private CarInWaterParam NIAEJLJIINF; // 0x68
	[Header("Lean Params")]
	public float MaxVerticalLean; // 0x70
	public float MaxHorizontalLean; // 0x74
	public float VerticalLeanScale; // 0x78
	public float HorizontalLeanScale; // 0x7C
	public float VerticalLeanSlow; // 0x80
	public float HorizontalLeanSlow; // 0x84
	private float EJCMDFHADJI; // 0x88
	private float AGLLCIKKICI; // 0x8C
	public float m_MinAudioValumn; // 0x90
	public float m_MinAudioPitch; // 0x94
	private GameObject FAJMHALAJHM; // 0x98
	private AudioSource ALCGPILIAPB; // 0xA0
	[Header("Effects")]
	public VehicleEffect[] WaterEffects; // 0xA8
	private bool FPJLKOCPOHM; // 0xB0
	private float JFDIOGMIEOL; // 0xB4
	private float OKILEKJCAKA; // 0xB8
	private bool NHPGOBLDAAK; // 0xBC
	private Collider KPJKBODHKMA; // 0xC0
	private float ECDBAMJLNOM; // 0xC8
	private IEnumerator AFPDICADFBH; // 0xD0
	public bool NeedWaterSound; // 0xD8

	// Properties
	public bool JLHHHKHHBDH { get; }
	public bool EFPHECHDBLN { set; }
	public bool IMIPPAPHMKE { get; }
	private float HGDFBHBFLKH { get; }
	private float KOLAMDENAOM { get; }

	// Methods

	// RVA: 0x6DDAF0C Offset: 0x6DDAF0C VA: 0x6DDAF0C Slot: 11
	public bool get_IsPlayingShapeAnim() { }

	// RVA: 0x6DDAF6C Offset: 0x6DDAF6C VA: 0x6DDAF6C
	public void set_Gas(bool JMBIHKHIHFF) { }

	// RVA: 0x6DDAFD4 Offset: 0x6DDAFD4 VA: 0x6DDAFD4
	public bool get_IsGrounded() { }

	// RVA: 0x6DDB030 Offset: 0x6DDB030 VA: 0x6DDB030 Slot: 4
	public void Init(CarInWaterParam GMDLNNBJEIN, VehicleControllerInterface GDODMJMMAEM) { }

	// RVA: 0x6DDB144 Offset: 0x6DDB144 VA: 0x6DDB144
	public void StartEngine() { }

	// RVA: 0x6DDB5BC Offset: 0x6DDB5BC VA: 0x6DDB5BC
	public void KillEngine() { }

	[IDTag(0)]
	// RVA: 0x6DDB870 Offset: 0x6DDB870 VA: 0x6DDB870
	public void VehicleUpdateInput(bool HLFBFFIAEEL, bool MHJBALOJNHD, Vector3 FBGMAMGKDJM) { }

	[IDTag(1)]
	// RVA: 0x6DDB9D4 Offset: 0x6DDB9D4 VA: 0x6DDB9D4
	public void VehicleUpdateInput(float HLFBFFIAEEL, float MHJBALOJNHD, Vector3 FBGMAMGKDJM) { }

	// RVA: 0x6DDBB40 Offset: 0x6DDBB40 VA: 0x6DDBB40
	public void VehicleLazyFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6DDBC68 Offset: 0x6DDBC68 VA: 0x6DDBC68
	public void UpdateWheels() { }

	// RVA: 0x6DDBD84 Offset: 0x6DDBD84 VA: 0x6DDBD84 Slot: 6
	public void UpdateInWater(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6DDBE48 Offset: 0x6DDBE48 VA: 0x6DDBE48
	private void OBAHMIKMEFG(float JFNNEFJACOK) { }

	// RVA: 0x6DDC064 Offset: 0x6DDC064 VA: 0x6DDC064
	private void HMLGHPHOKKN(float JFNNEFJACOK) { }

	// RVA: 0x6DDC5D0 Offset: 0x6DDC5D0 VA: 0x6DDC5D0 Slot: 5
	public void EnterWaterTrigger(Collider IOKLCGOOKLO) { }

	// RVA: 0x6DDC82C Offset: 0x6DDC82C VA: 0x6DDC82C Slot: 9
	public void ExitWater(bool DJAPGDOLPOC) { }

	// RVA: 0x6DDC894 Offset: 0x6DDC894 VA: 0x6DDC894 Slot: 8
	public bool HasExitedWater() { }

	// RVA: 0x6DDC8FC Offset: 0x6DDC8FC VA: 0x6DDC8FC
	private bool PODBFFOGAEP(float HHFFAAOGFMO) { }

	// RVA: 0x6DDCA38 Offset: 0x6DDCA38 VA: 0x6DDCA38 Slot: 7
	public bool CheckEnteredWater(int GPBEOBIOCGK) { }

	// RVA: 0x6DDC4D4 Offset: 0x6DDC4D4 VA: 0x6DDC4D4 Slot: 12
	public bool CheckExitedWater(int GPBEOBIOCGK) { }

	// RVA: 0x6DDCB2C Offset: 0x6DDCB2C VA: 0x6DDCB2C
	private bool PDNMHBFDLKA() { }

	// RVA: 0x6DDCCD4 Offset: 0x6DDCCD4 VA: 0x6DDCCD4
	public void DisableWheelSimulation(bool HCMOMEBOODN) { }

	// RVA: 0x6DDCDEC Offset: 0x6DDCDEC VA: 0x6DDCDEC Slot: 10
	public void PlayTransformingAnim(bool IKFEMMHCFIK, bool ACGKNDNPAMM) { }

	// RVA: 0x6DDD0B8 Offset: 0x6DDD0B8 VA: 0x6DDD0B8
	protected void KNGHKFEGINM() { }

	[IteratorStateMachine]
	// RVA: 0x6DDCFF0 Offset: 0x6DDCFF0 VA: 0x6DDCFF0
	private IEnumerator ILOJDADDLDM(bool IKFEMMHCFIK) { }

	// RVA: 0x6DDD5B0 Offset: 0x6DDD5B0 VA: 0x6DDD5B0
	private AnimationState HMOPCDHMDEO() { }

	// RVA: 0x6DDD174 Offset: 0x6DDD174 VA: 0x6DDD174
	private void GAJCELMBPGO(bool IKFEMMHCFIK) { }

	[IteratorStateMachine]
	// RVA: 0x6DDD348 Offset: 0x6DDD348 VA: 0x6DDD348
	private IEnumerator MJECMFJGPIM(bool IKFEMMHCFIK, float KOLAMDENAOM) { }

	// RVA: 0x6DDD428 Offset: 0x6DDD428 VA: 0x6DDD428
	private void IBMFGKBINMO() { }

	// RVA: 0x6DDB248 Offset: 0x6DDB248 VA: 0x6DDB248
	public void StartInWaterSound() { }

	// RVA: 0x6DDB6C0 Offset: 0x6DDB6C0 VA: 0x6DDB6C0
	public void StopInWaterSound() { }

	// RVA: 0x6DDC2A0 Offset: 0x6DDC2A0 VA: 0x6DDC2A0
	private void ANAECEGJMPH() { }

	// RVA: 0x6DDD954 Offset: 0x6DDD954 VA: 0x6DDD954
	private float ELLDOFCNIEF() { }

	// RVA: 0x6DDD238 Offset: 0x6DDD238 VA: 0x6DDD238
	private float MFLMOOBIKEF() { }

	// RVA: 0x6DDC40C Offset: 0x6DDC40C VA: 0x6DDC40C
	private void PELDMAOIMBC() { }

	// RVA: 0x6DDDA74 Offset: 0x6DDDA74 VA: 0x6DDDA74
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class OMFBFPGNBHK : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 37920
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public InWaterCarControllerComponent GNOIJAKDDPN; // 0x20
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
	// RVA: 0x6DDD928 Offset: 0x6DDD928 VA: 0x6DDD928
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x6DDDA9C Offset: 0x6DDDA9C VA: 0x6DDDA9C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6DDDAA0 Offset: 0x6DDDAA0 VA: 0x6DDDAA0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6DDE504 Offset: 0x6DDE504 VA: 0x6DDE504 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6DDE50C Offset: 0x6DDE50C VA: 0x6DDE50C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6DDE54C Offset: 0x6DDE54C VA: 0x6DDE54C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class FJEDGFIPBHG : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 37921
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public bool IKFEMMHCFIK; // 0x20
	public InWaterCarControllerComponent GNOIJAKDDPN; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x6DDD584 Offset: 0x6DDD584 VA: 0x6DDD584
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x6DDE554 Offset: 0x6DDE554 VA: 0x6DDE554 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6DDE558 Offset: 0x6DDE558 VA: 0x6DDE558 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6DDE6A8 Offset: 0x6DDE6A8 VA: 0x6DDE6A8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6DDE6B0 Offset: 0x6DDE6B0 VA: 0x6DDE6B0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6DDE6F0 Offset: 0x6DDE6F0 VA: 0x6DDE6F0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
