// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class ModelWL26_GPOccupyAirdrop : MonoBehaviour // TypeDefIndex: 36029
{

	// Fields
	private const float KGCBLMOLFLN = 0.1;
	private const float HDDGMPHKFGG = 3;
	private const int JDFFCEGKEPO = 0;
	private const int PKEMDIKLPNB = 1;
	private const int IKBEBMEODFC = 2;
	private const int ENPBGNCIKIF = 3;
	private const int DCGHKNFNBJH = 300;
	private const float PALKKHCNJAI = 0.475;
	public Transform ProgressColumn; // 0x20
	public Renderer BodyRenderer; // 0x28
	public Animator AnimatorCtrl; // 0x30
	public Transform EffectRoot; // 0x38
	public VFXCreateHelper[] StageEffects; // 0x40
	public Animation OccupyingAnimation; // 0x48
	public string[] YetiRideMaleAnimationResources; // 0x50
	public string[] YetiRideFemaleAnimationResources; // 0x58
	public Animation YetiRideAnimationPrefab; // 0x60
	private static readonly string[] GKCCOABIPJD; // 0x0
	private static readonly string[] IOMGLONGEFE; // 0x8
	private Transform[] NGPPNNOMCPN; // 0x68
	private readonly uint[] KGEHENFLAFF; // 0x70
	private Renderer[] BOFPLNNKKGM; // 0x78
	private bool[] GKCLHHGKOMB; // 0x80
	public Renderer[] MeltRenderers; // 0x88
	public GameObject StatueMeltEffect; // 0x90
	private VisualInstanceHolder AAKNALPKIID; // 0x98
	private DHODMPLKGLO LLLFCOCDOHO; // 0xA0
	private bool LJNBFHLJEHJ; // 0xA4
	private GameObject[] LHLAKDBMGLM; // 0xA8
	private ParticleSystem[][] PKJFCGFKLHG; // 0xB0
	private bool[] AHLCHFFABOP; // 0xB8
	private bool EFFPLCDGCHI; // 0xC0
	private float IDCHJDMNPHL; // 0xC4
	private AnimationClip MKNEGHJIHCP; // 0xC8
	private string HIICLAPKMBE; // 0xD0
	private int GJEIMJGALHC; // 0xD8
	private float IHMJADIFOKF; // 0xDC
	private MaterialPropertyBlock DEEJLHKILFO; // 0xE0
	private MaterialPropertyBlock DJLDBMECEKA; // 0xE8
	private float BEFDPEOPHDB; // 0xF0
	private float EIKDDPHGNOL; // 0xF4
	private float LBBAAFFIPGM; // 0xF8
	private float JBIEOOKGGCC; // 0xFC
	private bool LDELEOGGDIG; // 0x100
	private bool GJHJBIBFCJM; // 0x101
	private float KHELKDFBFGA; // 0x104
	private float EIBCMDBDJDB; // 0x108
	private float JBGPIHBNFDN; // 0x10C

	// Methods

	// RVA: 0x6614204 Offset: 0x6614204 VA: 0x6614204
	public void Refresh(DHODMPLKGLO HKFDKOHDDEG, float EOMNLFOGJEC, int PJIPIABODMK, int MAFHFOBNPHE, float NODCJDONPLO, bool NEGAIGCCOGM, bool BGCEFHLBKJB, Transform HEOFLPPCELN, int EKIIMHAMHCF, float OKIMMKPMPNK, float IJIFBGKOKIJ) { }

	// RVA: 0x6615620 Offset: 0x6615620 VA: 0x6615620
	private bool KLOEKCHONJF(string AJMECPJJKMB, AnimatorControllerParameterType NFGODEOKJDM) { }

	// RVA: 0x6614808 Offset: 0x6614808 VA: 0x6614808
	private void GNPGHNEIICE(float CCPIDIPIAJB, bool MGMDDPHBCOO) { }

	// RVA: 0x6615CDC Offset: 0x6615CDC VA: 0x6615CDC
	private void NEMGJGGEBMA() { }

	// RVA: 0x6615958 Offset: 0x6615958 VA: 0x6615958
	private void KKBKKDKMGMO(float EOMNLFOGJEC) { }

	// RVA: 0x6614924 Offset: 0x6614924 VA: 0x6614924
	private void MIELLGKIHEE(bool PKDCMPPAHPC) { }

	// RVA: 0x6615F58 Offset: 0x6615F58 VA: 0x6615F58
	private void AOELNPGCLAP(float EOMNLFOGJEC) { }

	// RVA: 0x6615DB4 Offset: 0x6615DB4 VA: 0x6615DB4
	private void DCCJNHKCIJL(Material HCANDMDHCNC) { }

	// RVA: 0x6616158 Offset: 0x6616158 VA: 0x6616158
	private float HBBHINBGENB(float EOMNLFOGJEC) { }

	// RVA: 0x6616230 Offset: 0x6616230 VA: 0x6616230
	private void CAMFOOPOCNM() { }

	// RVA: 0x6616674 Offset: 0x6616674 VA: 0x6616674
	public bool TryFindClosestYeti(Vector3 DDJNJHKNOED, int CHDDGLMAEDM, out int KPOPBJOJPNH) { }

	// RVA: 0x661689C Offset: 0x661689C VA: 0x661689C
	public void SetYetiOccupiedMask(int CHDDGLMAEDM) { }

	// RVA: 0x6616A04 Offset: 0x6616A04 VA: 0x6616A04
	public ResourceID GetYetiRideAnimation(int KPOPBJOJPNH, bool PMHGMGMCEKB) { }

	// RVA: 0x6616BA8 Offset: 0x6616BA8 VA: 0x6616BA8
	public Animation CreateYetiRideModel(int KPOPBJOJPNH, Transform DMNLKHIKMBH) { }

	// RVA: 0x6615160 Offset: 0x6615160 VA: 0x6615160
	private void KBCCHKEMBFP(bool PKDCMPPAHPC) { }

	// RVA: 0x661527C Offset: 0x661527C VA: 0x661527C
	private void NICNNJLFLEO(bool GDBEFGMCHDN, float ADPMALDAPJP = 0, bool INOHKLIHHNK = false, bool BGCEFHLBKJB = false) { }

	// RVA: 0x6616E24 Offset: 0x6616E24 VA: 0x6616E24
	private void FIJHOHJKGHG(bool BGCEFHLBKJB) { }

	// RVA: 0x6614B60 Offset: 0x6614B60 VA: 0x6614B60
	private void CCEMDNEIDPH(bool BGCEFHLBKJB) { }

	// RVA: 0x661722C Offset: 0x661722C VA: 0x661722C
	private void HKJNCMJGDKO(GameObject MIGLAKFDFPP) { }

	// RVA: 0x6617368 Offset: 0x6617368 VA: 0x6617368
	private void NBDDOPLPJOO(int KPOPBJOJPNH, Transform HBCLCIILEIP) { }

	// RVA: 0x66174E0 Offset: 0x66174E0 VA: 0x66174E0
	private void NCLEDKPFDBA() { }

	// RVA: 0x6614D98 Offset: 0x6614D98 VA: 0x6614D98
	private void FNMHIEFJODK(int KPOPBJOJPNH, bool EFOAPKBHKGO, bool MGMDDPHBCOO, bool MELDFKJJJAM = false) { }

	// RVA: 0x66176E4 Offset: 0x66176E4 VA: 0x66176E4
	private void NECMCOBLOCD() { }

	// RVA: 0x6615488 Offset: 0x6615488 VA: 0x6615488
	private void KPCGNDPHOMP(Transform LPBMCDHLCGI, DHODMPLKGLO HKFDKOHDDEG, int EKIIMHAMHCF) { }

	// RVA: 0x66157F4 Offset: 0x66157F4 VA: 0x66157F4
	private void JIMNJMHFNJJ() { }

	// RVA: 0x6617940 Offset: 0x6617940 VA: 0x6617940
	private void Update() { }

	// RVA: 0x6617A1C Offset: 0x6617A1C VA: 0x6617A1C
	public void PlayYetiLandingSound(int KPOPBJOJPNH) { }

	// RVA: 0x6617D74 Offset: 0x6617D74 VA: 0x6617D74
	public void Clear() { }

	// RVA: 0x6618018 Offset: 0x6618018 VA: 0x6618018
	private void OnDisable() { }

	// RVA: 0x6618078 Offset: 0x6618078 VA: 0x6618078
	public void .ctor() { }

	// RVA: 0x6618144 Offset: 0x6618144 VA: 0x6618144
	private static void .cctor() { }
}
