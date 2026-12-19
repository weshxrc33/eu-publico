// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class VehicleDriverCamera : VehicleCameraBase // TypeDefIndex: 34349
{

	// Fields
	public static VehicleDriverCamera Instance; // 0x0
	public int Samples; // 0xC0
	public float AccThreshold; // 0xC4
	public float MaxAdditionalDist; // 0xC8
	public float MinAdditionalDist; // 0xCC
	public float m_CurrentAdditionalDist; // 0xD0
	public float AdditionalDistAccSpeed; // 0xD4
	public float AdditionalDistDecSpeed; // 0xD8
	public float AdditionalDistLerpSpeed; // 0xDC
	public bool DetailedCollisionChecks; // 0xE0
	public bool TransToWantedHeightOnce; // 0xE1
	private Vehicle MABNHGFOHON; // 0xE8
	private Transform MDMDBKPKLII; // 0xF0
	private bool DKNEACJMNPF; // 0xF8
	private VehicleDriverCamera.JLOKFNHCDMA BKJKDKIOMJD; // 0x100
	private VehicleDriverCamera.JLOKFNHCDMA NLNEFNDLGOK; // 0x108
	private UserControlAxisData ODPNGKCLAPF; // 0x110
	private UserControlAxisData HKFNIBFOMEF; // 0x118
	private UserControlAxisData LEDNOECJFOG; // 0x120
	public float m_ControlEularsLerpSpeed; // 0x128
	public float m_ControlDirLerpSpeed; // 0x12C
	public float m_ControlRotScaleX; // 0x130
	public float m_ControlRotScaleY; // 0x134
	public float m_AimSensitivity; // 0x138
	private Quaternion FLEICCKIEAI; // 0x13C
	private Quaternion KNHMCNIMIBH; // 0x14C
	private bool IOAMIDFLGLJ; // 0x15C
	private Vector3 EOBHFBLDANH; // 0x160
	public float m_ControlDirectionResetTime; // 0x16C
	public float ControlDirectionLerp; // 0x170
	public bool m_MultBaseRot; // 0x174
	private float GAEEMDDDCOA; // 0x178
	private bool PPBBGKCJAMG; // 0x17C
	[CompilerGenerated]
	private bool <MKEGFKCHGFL>k__BackingField; // 0x17D
	private UserControlAxisData PJGNDCOFIBF; // 0x180
	private const float LDJEJAHNPFH = 40;
	private const float KJOPDKACMNP = 60;
	private VehicleDriverCamera.AOIONIBMJDJ MDIHCGHELLO; // 0x188
	private VehicleDriverCamera.FGLGMADPJHP MOOKDAGIKCK; // 0x190
	private VehicleDriverCamera.FGLGMADPJHP EFOLIMBIGJF; // 0x198
	private VehicleDriverCamera.FGLGMADPJHP EFFAMBIMGMA; // 0x1A0
	public float AimPosLerpSpeed; // 0x1A8
	public float AimRotLerpSpeed; // 0x1AC
	public bool IsHelicopter; // 0x1B0
	public Vector3 EulerAngleOffset; // 0x1B4

	// Properties
	public bool MDKKFMADEHN { get; set; }
	public bool KCBMFIBJHNG { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x5E385F8 Offset: 0x5E385F8 VA: 0x5E385F8
	public bool get_IsStable() { }

	[CompilerGenerated]
	// RVA: 0x5E38600 Offset: 0x5E38600 VA: 0x5E38600
	protected void KFNKAJEAKIC(bool JMBIHKHIHFF) { }

	// RVA: 0x5E38608 Offset: 0x5E38608 VA: 0x5E38608
	public bool get_IsAiming() { }

	// RVA: 0x5E38670 Offset: 0x5E38670 VA: 0x5E38670 Slot: 6
	protected override void BPJINHEBAIB() { }

	// RVA: 0x5E38C74 Offset: 0x5E38C74 VA: 0x5E38C74
	private UserControlAxisData GCEPCKLAKLJ(int HCBFICLNGKE) { }

	// RVA: 0x5E38DBC Offset: 0x5E38DBC VA: 0x5E38DBC
	private bool GFOJLPEPOOD() { }

	// RVA: 0x5E38ED8 Offset: 0x5E38ED8 VA: 0x5E38ED8
	private void ICBHMBEJPCM() { }

	// RVA: 0x5E3947C Offset: 0x5E3947C VA: 0x5E3947C Slot: 4
	protected override void CJNDODJLACC() { }

	// RVA: 0x5E3C004 Offset: 0x5E3C004 VA: 0x5E3C004
	private void DKMEPPDLOKI() { }

	// RVA: 0x5E3A820 Offset: 0x5E3A820 VA: 0x5E3A820
	private void JMDIMCCIKNC(Vector3 JBAAADAKLFF) { }

	// RVA: 0x5E3A57C Offset: 0x5E3A57C VA: 0x5E3A57C
	private bool FBFBCPMJCGE() { }

	// RVA: 0x5E3A5FC Offset: 0x5E3A5FC VA: 0x5E3A5FC
	private bool FLJLBILGPKG() { }

	// RVA: 0x5E3C21C Offset: 0x5E3C21C VA: 0x5E3C21C
	public void StartAiming() { }

	// RVA: 0x5E3C674 Offset: 0x5E3C674 VA: 0x5E3C674
	public void StopAiming() { }

	// RVA: 0x5E3BF60 Offset: 0x5E3BF60 VA: 0x5E3BF60
	private void IDCBNKIAPCM() { }

	// RVA: 0x5E3BAC4 Offset: 0x5E3BAC4 VA: 0x5E3BAC4
	private void HNCMEBDCKJE() { }

	// RVA: 0x5E3C5E4 Offset: 0x5E3C5E4 VA: 0x5E3C5E4
	private void ELNINGCMDJB() { }

	[IDTag(1)]
	// RVA: 0x5E3B378 Offset: 0x5E3B378 VA: 0x5E3B378
	private void HKHHFGCLIDO(ref VehicleDriverCamera.FGLGMADPJHP FJEMKCPDAEH, Transform COAEPCNOMMO) { }

	// RVA: 0x5E3B548 Offset: 0x5E3B548 VA: 0x5E3B548
	private void GGIMEPPHDOK(ref Vector3 NAMFLEDCGNB, ref Quaternion OKGMOEJNIAC) { }

	[IDTag(0)]
	// RVA: 0x5E3C3D0 Offset: 0x5E3C3D0 VA: 0x5E3C3D0
	private void HKHHFGCLIDO(ref VehicleDriverCamera.FGLGMADPJHP FJEMKCPDAEH, Vector3 COAEPCNOMMO) { }

	[IDTag(1)]
	// RVA: 0x5E3B49C Offset: 0x5E3B49C VA: 0x5E3B49C
	private bool IHGMCBJICEO(VehicleDriverCamera.FGLGMADPJHP FFLEOEHFAPG, VehicleDriverCamera.FGLGMADPJHP IHINFJPCEPJ, float DKONFKCJICJ) { }

	[IDTag(0)]
	// RVA: 0x5E3B6DC Offset: 0x5E3B6DC VA: 0x5E3B6DC
	private bool IHGMCBJICEO(VehicleDriverCamera.FGLGMADPJHP FFLEOEHFAPG, Vector3 NAMFLEDCGNB, Quaternion OKGMOEJNIAC, float DKONFKCJICJ) { }

	// RVA: 0x5E3BB54 Offset: 0x5E3BB54 VA: 0x5E3BB54
	private void NGHKBFJGCJD(ref Vector3 NAMFLEDCGNB) { }

	// RVA: 0x5E3C7A0 Offset: 0x5E3C7A0 VA: 0x5E3C7A0 Slot: 7
	public override void OnCameraChanged() { }

	// RVA: 0x5E38BDC Offset: 0x5E38BDC VA: 0x5E38BDC
	public void EnableFreeCamera(bool OCGPBOOMGCP) { }

	// RVA: 0x5E3AF38 Offset: 0x5E3AF38 VA: 0x5E3AF38
	public bool NeedBlend2BaseRot(out float IPBAFKDKDPE) { }

	// RVA: 0x5E3B290 Offset: 0x5E3B290 VA: 0x5E3B290
	public bool HelicopterNeedBlendAim(out float IPBAFKDKDPE) { }

	// RVA: 0x5E3C880 Offset: 0x5E3C880 VA: 0x5E3C880
	public void .ctor() { }

	// RVA: 0x5E3C954 Offset: 0x5E3C954 VA: 0x5E3C954
	public void <>iFixBaseProxy_BPJINHEBAIB() { }

	// RVA: 0x5E3C958 Offset: 0x5E3C958 VA: 0x5E3C958
	public void <>iFixBaseProxy_CJNDODJLACC() { }

	// RVA: 0x5E3C960 Offset: 0x5E3C960 VA: 0x5E3C960
	public void <>iFixBaseProxy_OnCameraChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum AOIONIBMJDJ // TypeDefIndex: 34346
{

	// Fields
	public int value__; // 0x0
	public const VehicleDriverCamera.AOIONIBMJDJ None = 0;
	public const VehicleDriverCamera.AOIONIBMJDJ PreMove = 1;
	public const VehicleDriverCamera.AOIONIBMJDJ Aiming = 2;
	public const VehicleDriverCamera.AOIONIBMJDJ PostMove = 3;
	public const VehicleDriverCamera.AOIONIBMJDJ ResetFree = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class FGLGMADPJHP // TypeDefIndex: 34347
{

	// Fields
	public Vector3 NEEIDDCNLGH; // 0x10
	public Quaternion DDOPFKAEFMO; // 0x1C

	// Methods

	// RVA: 0x5E3B494 Offset: 0x5E3B494 VA: 0x5E3B494
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class JLOKFNHCDMA // TypeDefIndex: 34348
{

	// Fields
	private float[] BHALEMFNGJN; // 0x10
	private int GELNLKIDGKK; // 0x18
	private int CDIHDODIJIC; // 0x1C
	private int IDHGACHBJHE; // 0x20
	[CompilerGenerated]
	private float <AGDNJOLFGLD>k__BackingField; // 0x24

	// Properties
	public float PFAMPNKMMFP { get; set; }
	public int HJGNCIPPFDD { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x5E3C964 Offset: 0x5E3C964 VA: 0x5E3C964
	public float BNKLMGAHHHA() { }

	[CompilerGenerated]
	// RVA: 0x5E3C96C Offset: 0x5E3C96C VA: 0x5E3C96C
	protected void LPMDAHINJJM(float JMBIHKHIHFF) { }

	// RVA: 0x5E3C974 Offset: 0x5E3C974 VA: 0x5E3C974
	public int IMNNIGBEJOA() { }

	// RVA: 0x5E391B8 Offset: 0x5E391B8 VA: 0x5E391B8
	public void .ctor(int JLOHIMHPLEC) { }

	// RVA: 0x5E39230 Offset: 0x5E39230 VA: 0x5E39230
	public float LMMIJDPBMBB(float PCECDOJFDCB) { }

	// RVA: 0x5E393A8 Offset: 0x5E393A8 VA: 0x5E393A8
	public float NHGLFHFNKEG() { }
}
