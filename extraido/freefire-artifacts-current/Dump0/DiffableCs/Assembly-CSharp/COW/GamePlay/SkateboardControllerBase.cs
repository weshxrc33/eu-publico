// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal abstract class SkateboardControllerBase : Entity, ENBGBNHOOPG, JMFCHMAHLBB // TypeDefIndex: 37937
{

	// Fields
	public Player Owner; // 0x68
	protected NAALCLJBNEO FIPNNNGOHDI; // 0x70
	protected bool AGOCFCBBDIG; // 0x78
	protected float PKCNFEAAACC; // 0x7C
	public Rigidbody RigidBody; // 0x80
	public Transform PlayerPos; // 0x88
	public StatedTaggedTriggerDelegator WaterOrShoalDelegator; // 0x90
	public InRoomDelegator EnterRoomDelegator; // 0x98
	public GameObject[] LocalPlayerOnly; // 0xA0
	[CompilerGenerated]
	private bool <MBHMLNNEJPF>k__BackingField; // 0xA8
	public float MaxSpeed; // 0xAC
	protected GameObject LKLNHEFKEKL; // 0xB0
	protected Transform GCOBINPBMJB; // 0xB8
	protected Transform GCMPJINDNLH; // 0xC0
	private VisualInstanceHolder JFLOMNOBJKA; // 0xC8
	private VisualInstanceHolder CFIDNPMHCFP; // 0xD0
	private bool NKGLJMGAAEE; // 0xD8
	private uint DPHMPEMECPL; // 0xDC
	private uint DJPOKKINJKL; // 0xE0
	private readonly AudioPlaybackParams_Unity IMPIOBCKEDG; // 0xE8
	private float AJCAJIOPPJJ; // 0xF0
	[CompilerGenerated]
	private bool <JDENELPHICA>k__BackingField; // 0xF4
	[CompilerGenerated]
	private bool <JOMFBDIHAEG>k__BackingField; // 0xF5
	private const ForceMode PFJPJNJNADC = 2;

	// Properties
	public bool ONLICECHLIB { get; set; }
	public abstract bool IMIPPAPHMKE { get; }
	public bool IIIAPBLNCOI { get; }
	public bool BJHPKJDANPE { get; set; }
	public bool LKIKHJDOHOE { get; set; }
	public Action MAJEPKNNLCA { set; }
	public Action HPOPGJFJPME { set; }
	public bool JNLPIEELOHF { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6DE71CC Offset: 0x6DE71CC VA: 0x6DE71CC
	public bool get_IsJumping() { }

	[CompilerGenerated]
	// RVA: 0x6DE71D4 Offset: 0x6DE71D4 VA: 0x6DE71D4
	protected void FDHIDJPPDFD(bool JMBIHKHIHFF) { }

	// RVA: 0x6DE71DC Offset: 0x6DE71DC VA: 0x6DE71DC Slot: 50
	public virtual Vector3 GetVelocity() { }

	//  Slot: 51
	public abstract bool get_IsGrounded();

	// RVA: 0x6DE7244 Offset: 0x6DE7244 VA: 0x6DE7244 Slot: 35
	public bool get_IsMovingUp() { }

	[CompilerGenerated]
	// RVA: 0x6DE72C4 Offset: 0x6DE72C4 VA: 0x6DE72C4
	public bool get_Visible() { }

	[CompilerGenerated]
	// RVA: 0x6DE72CC Offset: 0x6DE72CC VA: 0x6DE72CC
	protected void BJLHGHCNDHH(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6DE72D4 Offset: 0x6DE72D4 VA: 0x6DE72D4
	public bool get_HasPlayerOnBoard() { }

	[CompilerGenerated]
	// RVA: 0x6DE72DC Offset: 0x6DE72DC VA: 0x6DE72DC
	protected void LPKILGCIBKB(bool JMBIHKHIHFF) { }

	// RVA: 0x6DE72E4 Offset: 0x6DE72E4 VA: 0x6DE72E4 Slot: 52
	public virtual void Init(NAALCLJBNEO BHALEMFNGJN, Transform IICKLDDDBGA, bool LNNELHKPJFC) { }

	// RVA: 0x6DE7464 Offset: 0x6DE7464 VA: 0x6DE7464 Slot: 47
	public void set_OnEnterWater(Action JMBIHKHIHFF) { }

	// RVA: 0x6DE7558 Offset: 0x6DE7558 VA: 0x6DE7558 Slot: 48
	public void set_OnEnterRoom(Action JMBIHKHIHFF) { }

	// RVA: 0x6DE764C Offset: 0x6DE764C VA: 0x6DE764C Slot: 53
	public virtual void OnGetOn(Player GMDLNNBJEIN) { }

	// RVA: 0x6DE7A94 Offset: 0x6DE7A94 VA: 0x6DE7A94 Slot: 54
	public virtual void OnGetOff(Player GMDLNNBJEIN) { }

	// RVA: 0x6DE7718 Offset: 0x6DE7718 VA: 0x6DE7718
	protected void CNHJDGAMLHJ(Player GMDLNNBJEIN, Transform DMNLKHIKMBH) { }

	// RVA: 0x6DE7CB4 Offset: 0x6DE7CB4 VA: 0x6DE7CB4
	protected void FELICAKIACO(Player GMDLNNBJEIN) { }

	// RVA: 0x6DE7E0C Offset: 0x6DE7E0C VA: 0x6DE7E0C Slot: 39
	public void SetVisible(bool JBIJFIGOFMH) { }

	// RVA: 0x6DE7E78 Offset: 0x6DE7E78 VA: 0x6DE7E78 Slot: 55
	public virtual void Jump() { }

	// RVA: 0x6DE832C Offset: 0x6DE832C VA: 0x6DE832C Slot: 56
	public virtual void StopJump() { }

	// RVA: 0x6DE838C Offset: 0x6DE838C VA: 0x6DE838C Slot: 57
	public virtual void Dash() { }

	// RVA: 0x6DE85E0 Offset: 0x6DE85E0 VA: 0x6DE85E0 Slot: 58
	public virtual void StopDash() { }

	// RVA: 0x6DE7DA4 Offset: 0x6DE7DA4 VA: 0x6DE7DA4
	public bool get_IsDashing() { }

	//  Slot: 59
	public abstract void ApplyAxisControl(Vector3 AAIFMDEMBJB);

	//  Slot: 60
	public abstract bool DriverHasInput();

	// RVA: 0x6DE8788 Offset: 0x6DE8788 VA: 0x6DE8788 Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6DE8838 Offset: 0x6DE8838 VA: 0x6DE8838 Slot: 61
	protected virtual void EJJENGNIOHC(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6DE88C4 Offset: 0x6DE88C4 VA: 0x6DE88C4 Slot: 62
	protected virtual void OKPPGPEBBHC(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6DE893C Offset: 0x6DE893C VA: 0x6DE893C Slot: 26
	public override void OnUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6DE8C18 Offset: 0x6DE8C18 VA: 0x6DE8C18 Slot: 63
	protected virtual void PJCPLABKHMH(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6DE8C90 Offset: 0x6DE8C90 VA: 0x6DE8C90 Slot: 64
	protected virtual void OOCKIHHAKEM(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6DE8D08 Offset: 0x6DE8D08 VA: 0x6DE8D08 Slot: 65
	public virtual void OnForceSync(Vector3 EEHKKEKAPAH) { }

	// RVA: 0x6DE817C Offset: 0x6DE817C VA: 0x6DE817C
	protected void AJEJLOGODEK() { }

	// RVA: 0x6DE8428 Offset: 0x6DE8428 VA: 0x6DE8428
	protected void PIDIAJOCCFF() { }

	// RVA: 0x6DE8644 Offset: 0x6DE8644 VA: 0x6DE8644
	protected void DLAOPODCNEN() { }

	// RVA: 0x6DE9058 Offset: 0x6DE9058 VA: 0x6DE9058
	protected void OIFFAJEDPPG(ref VisualInstanceHolder GIDHJFGDCJK, Transform HACLDNACCMB, ResourceID DHOAGPPIFPJ, bool BGBODBGGBEL) { }

	// RVA: 0x6DE9294 Offset: 0x6DE9294 VA: 0x6DE9294
	protected bool OECCFIODIHL() { }

	// RVA: 0x6DE783C Offset: 0x6DE783C VA: 0x6DE783C
	protected void LBHHIBCAEFE() { }

	// RVA: 0x6DE8A18 Offset: 0x6DE8A18 VA: 0x6DE8A18
	protected void PNKNABCJFJG() { }

	// RVA: 0x6DE8284 Offset: 0x6DE8284 VA: 0x6DE8284
	protected void KECFOLCABFF() { }

	// RVA: 0x6DE8538 Offset: 0x6DE8538 VA: 0x6DE8538
	protected void MIKCLDJLNKC() { }

	// RVA: 0x6DE9358 Offset: 0x6DE9358 VA: 0x6DE9358
	protected void EKLDAAMFNBH(ResourceID DHOAGPPIFPJ) { }

	// RVA: 0x6DE94E0 Offset: 0x6DE94E0 VA: 0x6DE94E0
	protected void .ctor() { }

	// RVA: 0x6DE9594 Offset: 0x6DE9594 VA: 0x6DE9594
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }

	// RVA: 0x6DE959C Offset: 0x6DE959C VA: 0x6DE959C
	public void <>iFixBaseProxy_OnUpdate(float P0, float P1) { }
}
