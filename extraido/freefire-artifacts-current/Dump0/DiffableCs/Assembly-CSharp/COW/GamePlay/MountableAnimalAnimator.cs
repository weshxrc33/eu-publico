// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class MountableAnimalAnimator : MonoBehaviour, EDJKOLKDHCO // TypeDefIndex: 35296
{

	// Fields
	public Animator m_Animator; // 0x20
	public Renderer m_Renderer; // 0x28
	public HorseAudioComponent m_Audio; // 0x30
	public bool EnableSlavePlay; // 0x38
	public Renderer[] PassengerViewRenderers; // 0x40
	public Material PassengerViewMaterial; // 0x48
	private Material[] BDDPAHHJAGE; // 0x50
	private bool GGGJLLCPOBC; // 0x58
	private bool MIHEFALOBHL; // 0x59
	private NewPlayerAnimationSystemComponent FAPOEMNMGLP; // 0x60
	private Player PFKKMKGHCEF; // 0x68
	private NewPlayerAnimationSystemComponent JDLEAHALJKL; // 0x70
	private CNHDOFEHJGE APGNDJECEOO; // 0x78
	private HorseParam JLKODAGBBCE; // 0x80
	private IMCFMLDOOPJ HEMMKPDFHPP; // 0x88
	private float LOGAHMGLOGE; // 0x8C
	private bool PGCJLOPALJB; // 0x90
	private float PMBEHLDBENF; // 0x94
	private float LBJCIPGHPJF; // 0x98
	private bool GHBEGHOOPGF; // 0x9C
	private float BNPABHNEBIH; // 0xA0
	private static readonly int EKIDAKNKLGM; // 0x0
	private static readonly int FHHILNCOOME; // 0x4
	private static readonly int ELBAJGALJKM; // 0x8
	private static readonly int DLEKAGMEGEC; // 0xC
	private static readonly int EJLBLJCMBGP; // 0x10
	private static readonly int PNEEANBFPED; // 0x14
	private static readonly int MPLDLAGCIJE; // 0x18
	private static readonly int DEJMFDDDIOH; // 0x1C
	private static readonly int ELFDGAGNACE; // 0x20
	private static readonly int PJHAIFMJGCO; // 0x24
	private static readonly int PJJFIBELEDO; // 0x28
	private float HMCJADGKJON; // 0xA4
	private bool MEDBBDJPJCF; // 0xA8
	private float JKOCKEFOAEF; // 0xAC
	private float NAPIGNNHKHG; // 0xB0
	private float IOJFLCNABGH; // 0xB4
	private LPPKBBAKEJI IIJMMJFJKFE; // 0xB8
	private float NHCJPIHNKBB; // 0xBC
	private KPBPKHLPLGK CMFDBFEJLNF; // 0xC0
	private const string NGCICGFIDIG = "BRDITHER_ON";
	private static int GGHJGPBIKJG; // 0x2C
	private List<Material> OHJEPEJIPDP; // 0xC8
	private Player.ADMNGLOGIDL DEHOFGMFAJG; // 0xD0
	private Dictionary<string, Player.ADMNGLOGIDL> OBLMHDPLIMA; // 0xD8
	public uint SlavePlayInterval; // 0xE0
	private float EGLAICCJENK; // 0xE4
	private float COJJFLJBJOI; // 0xE8
	private uint LEIHLJKOHAM; // 0xEC

	// Methods

	// RVA: 0x6209BB4 Offset: 0x6209BB4 VA: 0x6209BB4
	public void SetHorseParam(MountableAnimal PCHHAJODFAN, HorseParam MKMFPEHLKJD) { }

	// RVA: 0x62116E0 Offset: 0x62116E0 VA: 0x62116E0
	private void Awake() { }

	// RVA: 0x6211FA4 Offset: 0x6211FA4 VA: 0x6211FA4
	private void Start() { }

	// RVA: 0x62120B0 Offset: 0x62120B0 VA: 0x62120B0
	public void OnAniStartJumpUp() { }

	// RVA: 0x621210C Offset: 0x621210C VA: 0x621210C
	public void OnAniGotoFalling() { }

	// RVA: 0x6212178 Offset: 0x6212178 VA: 0x6212178
	public void OnAniEnterLanding() { }

	// RVA: 0x62121DC Offset: 0x62121DC VA: 0x62121DC
	public void OnAniBrake() { }

	// RVA: 0x6207A30 Offset: 0x6207A30 VA: 0x6207A30
	public void PlaySwim() { }

	// RVA: 0x62076E8 Offset: 0x62076E8 VA: 0x62076E8
	public void PlayJump(float MLCKBMHNDPB, float FAHNJDNLFEK) { }

	// RVA: 0x62123B4 Offset: 0x62123B4 VA: 0x62123B4
	private void AMOGDMMCJNI() { }

	// RVA: 0x620C82C Offset: 0x620C82C VA: 0x620C82C
	public void PlayFall() { }

	// RVA: 0x620B9FC Offset: 0x620B9FC VA: 0x620B9FC
	public void UpdateJump(Vector3 HOBIAEEIOPJ) { }

	// RVA: 0x620BFC0 Offset: 0x620BFC0 VA: 0x620BFC0
	public void Move(Vector3 HOBIAEEIOPJ, Vector3 NDGLAHAGMGE, float GGMLFOIPJLB, float HKDHMCDHIJG, bool IAMENMONCDO, bool AIKKPLJLBID, bool BJDPFBKKGGK) { }

	// RVA: 0x620630C Offset: 0x620630C VA: 0x620630C
	public bool IsDuringLand() { }

	// RVA: 0x620DE44 Offset: 0x620DE44 VA: 0x620DE44
	public void PlayBrake(bool NGGCBAJLPDL) { }

	// RVA: 0x620CF88 Offset: 0x620CF88 VA: 0x620CF88
	public void UpdateLandInfo(bool GFINGMBJOFP, float NNMBFBKILKN) { }

	// RVA: 0x6207C98 Offset: 0x6207C98 VA: 0x6207C98
	public void PlayIdle(bool CFLIIHOAENC = true) { }

	// RVA: 0x620BA98 Offset: 0x620BA98 VA: 0x620BA98
	public void OnUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6212B0C Offset: 0x6212B0C VA: 0x6212B0C
	private void FixedUpdate() { }

	// RVA: 0x6212CBC Offset: 0x6212CBC VA: 0x6212CBC
	private void CGKICGEBALA(string LJLEEIFBDKA, float DKONFKCJICJ) { }

	// RVA: 0x6212D48 Offset: 0x6212D48 VA: 0x6212D48 Slot: 4
	public void EnterLanding() { }

	[IDTag(0)]
	// RVA: 0x6212884 Offset: 0x6212884 VA: 0x6212884
	public void SafeSetFloat(int KMEFBBGOBAD, float JMBIHKHIHFF) { }

	[IDTag(1)]
	// RVA: 0x6211F18 Offset: 0x6211F18 VA: 0x6211F18 Slot: 6
	public void SafeSetFloat(string AJMECPJJKMB, float JMBIHKHIHFF) { }

	// RVA: 0x6212E58 Offset: 0x6212E58 VA: 0x6212E58 Slot: 7
	public void SafeSetInt(string AJMECPJJKMB, int JMBIHKHIHFF) { }

	// RVA: 0x6212EE4 Offset: 0x6212EE4 VA: 0x6212EE4
	public void SafeSetBool(string AJMECPJJKMB, bool JMBIHKHIHFF, bool DAELINDAKGN, int MGLNGCPFCNP = 0) { }

	// RVA: 0x6212644 Offset: 0x6212644 VA: 0x6212644 Slot: 8
	public void SafeSetTrigger(string AJMECPJJKMB, bool JMBIHKHIHFF, bool DAELINDAKGN, int MGLNGCPFCNP = 0) { }

	// RVA: 0x621310C Offset: 0x621310C VA: 0x621310C Slot: 10
	public void CheckFalling() { }

	// RVA: 0x621319C Offset: 0x621319C VA: 0x621319C Slot: 11
	public void FixHeight(float OBGOPOJPNEJ, float JFNNEFJACOK, bool MDAFHNJBAIB = false) { }

	// RVA: 0x620D014 Offset: 0x620D014 VA: 0x620D014 Slot: 9
	public bool NeedGoLanding() { }

	// RVA: 0x62132BC Offset: 0x62132BC VA: 0x62132BC Slot: 5
	public void PlayAni(IMCFMLDOOPJ HKFDKOHDDEG) { }

	// RVA: 0x6213B1C Offset: 0x6213B1C VA: 0x6213B1C
	private bool DOABFEEDPCN(bool JOGPDOPGEGE) { }

	// RVA: 0x6208670 Offset: 0x6208670 VA: 0x6208670
	public void BindPlayer(NewPlayerAnimationSystemComponent GOBMBFCBEPE, bool BKJJCLNGIGF) { }

	// RVA: 0x6209134 Offset: 0x6209134 VA: 0x6209134
	public bool BindPassenger(Player EBJFCDMDKEM) { }

	// RVA: 0x6213DBC Offset: 0x6213DBC VA: 0x6213DBC
	private void OIKHKOGMJLG(Player MMMHPMGFDIE) { }

	// RVA: 0x6208060 Offset: 0x6208060 VA: 0x6208060
	public AnimationID GetPassengerAnimName() { }

	// RVA: 0x620F03C Offset: 0x620F03C VA: 0x620F03C
	public bool IsMoveing() { }

	// RVA: 0x620F7CC Offset: 0x620F7CC VA: 0x620F7CC
	public void SimulateDead() { }

	// RVA: 0x62140F8 Offset: 0x62140F8 VA: 0x62140F8
	private void LateUpdate() { }

	// RVA: 0x6214294 Offset: 0x6214294 VA: 0x6214294
	private void Update() { }

	// RVA: 0x6210238 Offset: 0x6210238 VA: 0x6210238
	public Player.ADMNGLOGIDL GetBoneTransform(string LICGKLIPMHI) { }

	// RVA: 0x621461C Offset: 0x621461C VA: 0x621461C
	public void PlayHorseStepSound(AnimationEvent OHBLNJKFHNE) { }

	// RVA: 0x620FD64 Offset: 0x620FD64 VA: 0x620FD64
	public List<Renderer> GetOwnedRenderers() { }

	// RVA: 0x6214690 Offset: 0x6214690 VA: 0x6214690
	public void .ctor() { }

	// RVA: 0x6214804 Offset: 0x6214804 VA: 0x6214804
	private static void .cctor() { }
}
