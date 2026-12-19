// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class VehicleCameraBase : CameraControllerBase, JNDLHPJNKNL<UGCCameraConfigRepItem> // TypeDefIndex: 34345
{

	// Fields
	protected static uint FJAADJMGMGJ; // 0x0
	public float TargetFieldOfView; // 0x6C
	public float MinimumFOV; // 0x70
	public float MaximumFOV; // 0x74
	public float MaximumTilt; // 0x78
	public float HeightDamping; // 0x7C
	public float RotationDamping; // 0x80
	public float MaxRotationDamping; // 0x84
	private float BMMPPFKNHDA; // 0x88
	protected DINIFPDHMOP MDILHGGBMOP; // 0x90
	protected float NMECKCCKAAL; // 0x98
	protected float POEAFNLNPCM; // 0x9C
	[CompilerGenerated]
	private float <ELBMJAHDLAP>k__BackingField; // 0xA0
	[CompilerGenerated]
	private float <HPBHNFCJICK>k__BackingField; // 0xA4
	protected Vector3 DLLGADMCBPL; // 0xA8
	protected float NAPIGNNHKHG; // 0xB4
	protected JNHPMNJDKEN FDAMCOJIIDP; // 0xB8

	// Properties
	public float IKPHKDEOIGF { set; }
	public float DMCGMHINKHG { set; }
	public float BBGJMEMBOPG { get; set; }
	public float PKLNPDJAMHB { get; set; }

	// Methods

	// RVA: 0x5E37270 Offset: 0x5E37270 VA: 0x5E37270
	public void set_Distance(float JMBIHKHIHFF) { }

	// RVA: 0x5E372DC Offset: 0x5E372DC VA: 0x5E372DC
	public void set_Height(float JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5E37348 Offset: 0x5E37348 VA: 0x5E37348
	public float get_MinPitchAngle() { }

	[CompilerGenerated]
	// RVA: 0x5E37350 Offset: 0x5E37350 VA: 0x5E37350
	public void set_MinPitchAngle(float JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5E37358 Offset: 0x5E37358 VA: 0x5E37358
	public float get_MaxPitchAngle() { }

	[CompilerGenerated]
	// RVA: 0x5E37360 Offset: 0x5E37360 VA: 0x5E37360
	public void set_MaxPitchAngle(float JMBIHKHIHFF) { }

	// RVA: 0x5E37368 Offset: 0x5E37368 VA: 0x5E37368 Slot: 6
	protected override void BPJINHEBAIB() { }

	// RVA: 0x5E3759C Offset: 0x5E3759C VA: 0x5E3759C Slot: 7
	public override void OnCameraChanged() { }

	// RVA: 0x5E37888 Offset: 0x5E37888 VA: 0x5E37888
	protected bool LFGAIDPJPEL(Vector3 DACJDMFKOKP, Vector3 GIAMHDGLIPD, out Vector3 NHDAGFHBKAO) { }

	// RVA: 0x5E37B44 Offset: 0x5E37B44 VA: 0x5E37B44
	public float CalculateCollisionBackOffset(Vector3 OCNLEDJNJAE, Vector3 FJEJAPEOIEB, float JKMPLGMDIAN, string NNDKOJIPJAE) { }

	// RVA: 0x5E382A4 Offset: 0x5E382A4 VA: 0x5E382A4 Slot: 12
	public void RefreshState(UGCCameraConfigRepItem OKAMKMBEJOI) { }

	// RVA: 0x5E3832C Offset: 0x5E3832C VA: 0x5E3832C Slot: 13
	public void InitManually(CBNBAFLENJK IEPBGEAKOAF, float NPBJILOJNCK, float LBNFEMJNMDO, float ALAKLLHBBME, float NNMBFBKILKN, Vector3 HHFFAAOGFMO, GEKOLGOFKED KHBKGEFCBAG, PDIGEEPAIFN HGCEAMJPLJG, JOOIOMGCLOO JNLEFPKCEOC) { }

	// RVA: 0x5E38428 Offset: 0x5E38428 VA: 0x5E38428 Slot: 14
	public void UninitManually() { }

	// RVA: 0x5E38484 Offset: 0x5E38484 VA: 0x5E38484
	public void .ctor() { }

	// RVA: 0x5E38564 Offset: 0x5E38564 VA: 0x5E38564
	private static void .cctor() { }

	// RVA: 0x5E385E8 Offset: 0x5E385E8 VA: 0x5E385E8
	public void <>iFixBaseProxy_BPJINHEBAIB() { }

	// RVA: 0x5E385F0 Offset: 0x5E385F0 VA: 0x5E385F0
	public void <>iFixBaseProxy_OnCameraChanged() { }
}
