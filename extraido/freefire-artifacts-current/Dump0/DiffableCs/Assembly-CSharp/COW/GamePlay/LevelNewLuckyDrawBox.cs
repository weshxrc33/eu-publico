// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelNewLuckyDrawBox : LevelLuckyDrawBox // TypeDefIndex: 35664
{

	// Fields
	public const uint BuySuccess = 0;
	public const uint BuyInsufficientFunds = 4;
	private uint FFNCEOKFPBJ; // 0x1E0
	private uint GOPFJIECADO; // 0x1E4
	private bool BAKDHMIBIMA; // 0x1E8
	private bool DPBALJNJKIL; // 0x1E9
	private LuckyDrawBoxUI GNFINHDKGHC; // 0x1F0
	public UILabel PriceLabel; // 0x1F8
	public GameObject PriceIcon; // 0x200
	public UISprite ItemIcon; // 0x208
	public float MinUIScale; // 0x210
	public Transform EffectRoot; // 0x218
	private const float HIICKKGENMB = 2;
	private const float CJPCIPDMMLB = 2;
	private const float BMBHMCBKHLB = 6;
	private static readonly int CIMNMIEMMBM; // 0x0
	private uint IKIPMJOEHAM; // 0x220
	private GameObject HCALPGJPCNF; // 0x228
	private MaterialPropertyBlock AKJJGCEKOML; // 0x230
	private uint BCBCGHPLOAE; // 0x238
	private readonly List<uint> PPNEBGAIGDN; // 0x240
	private Color CKNLFHHCNAH; // 0x248
	private Color MOEHFLBKOJK; // 0x258
	private Color MKOLEBKGKPB; // 0x268
	[CompilerGenerated]
	private bool <LJKCFAGBPEO>k__BackingField; // 0x278

	// Properties
	public bool LLLMJEJHFAI { get; set; }

	// Methods

	// RVA: 0x6437568 Offset: 0x6437568 VA: 0x6437568
	public uint GetPrice() { }

	// RVA: 0x64375C0 Offset: 0x64375C0 VA: 0x64375C0
	public uint GetItemVersion() { }

	// RVA: 0x6437620 Offset: 0x6437620 VA: 0x6437620
	public bool IsUnlimited() { }

	// RVA: 0x6437680 Offset: 0x6437680 VA: 0x6437680
	public bool CanPurchase() { }

	[CompilerGenerated]
	// RVA: 0x6437724 Offset: 0x6437724 VA: 0x6437724
	public bool get_IsLucky() { }

	[CompilerGenerated]
	// RVA: 0x643772C Offset: 0x643772C VA: 0x643772C
	public void set_IsLucky(bool JMBIHKHIHFF) { }

	// RVA: 0x6437734 Offset: 0x6437734 VA: 0x6437734
	public bool HasItemForSale() { }

	// RVA: 0x64377BC Offset: 0x64377BC VA: 0x64377BC Slot: 96
	public override bool IsUseByOtherPlayer() { }

	// RVA: 0x6437818 Offset: 0x6437818 VA: 0x6437818 Slot: 72
	public override void DoAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x64378EC Offset: 0x64378EC VA: 0x64378EC
	public void RequestBuy() { }

	// RVA: 0x64379F4 Offset: 0x64379F4 VA: 0x64379F4
	public void OnBuyResponse(uint DLMIHBHFPKF) { }

	// RVA: 0x6437CB0 Offset: 0x6437CB0 VA: 0x6437CB0 Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x64382AC Offset: 0x64382AC VA: 0x64382AC
	private void JHKEAMFFFFL(List<OCBJNLAEEHJ> DIEMIGBAHGD, uint HPNDPNOFMPL, int KGONNLKNBGL, uint OAMJGDCEMJC, bool CGJIGLFJEBE, uint BMJNEPKFBFO) { }

	// RVA: 0x6438690 Offset: 0x6438690 VA: 0x6438690
	private void DJFJEOHAGPC(List<OCBJNLAEEHJ> DIEMIGBAHGD) { }

	// RVA: 0x6438378 Offset: 0x6438378 VA: 0x6438378
	private void EBJFEKFMCMF() { }

	// RVA: 0x6438D28 Offset: 0x6438D28 VA: 0x6438D28
	private void DCGDHMPEFHK(bool NAIEKGOJEJO) { }

	// RVA: 0x6438FD0 Offset: 0x6438FD0 VA: 0x6438FD0
	private void KGPGPHOADCJ(bool NAIEKGOJEJO) { }

	// RVA: 0x64392E0 Offset: 0x64392E0 VA: 0x64392E0 Slot: 98
	public override void OnLocalPlayerEnter() { }

	// RVA: 0x64393BC Offset: 0x64393BC VA: 0x64393BC Slot: 99
	public override void OnLocalPlayerExit() { }

	// RVA: 0x64394E0 Offset: 0x64394E0 VA: 0x64394E0 Slot: 100
	public override void StopUse() { }

	// RVA: 0x643953C Offset: 0x643953C VA: 0x643953C Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x643981C Offset: 0x643981C VA: 0x643981C Slot: 97
	protected override bool JBHGEBKOCHB() { }

	// RVA: 0x6439878 Offset: 0x6439878 VA: 0x6439878 Slot: 81
	protected override void OnModelShowed() { }

	// RVA: 0x6439AF0 Offset: 0x6439AF0 VA: 0x6439AF0 Slot: 82
	protected override void JJLPGKAAMEI() { }

	// RVA: 0x64398F8 Offset: 0x64398F8 VA: 0x64398F8
	private void IIPEJMEFBHP(bool MEDMNNNEKIG = false) { }

	// RVA: 0x6438BFC Offset: 0x6438BFC VA: 0x6438BFC
	private void BNOEJHBAGMJ() { }

	// RVA: 0x64385C0 Offset: 0x64385C0 VA: 0x64385C0
	private bool NGBLALBOGEC() { }

	// RVA: 0x6439CAC Offset: 0x6439CAC VA: 0x6439CAC
	private Transform FIPLIGLJHNE() { }

	// RVA: 0x643845C Offset: 0x643845C VA: 0x643845C
	private void CFLGOFMPOMA() { }

	// RVA: 0x6439D90 Offset: 0x6439D90 VA: 0x6439D90
	private void CODGPGABINB(bool EFOAPKBHKGO) { }

	// RVA: 0x643A480 Offset: 0x643A480 VA: 0x643A480
	private void PCDHNAKJGBN(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }

	// RVA: 0x6439BE4 Offset: 0x6439BE4 VA: 0x6439BE4
	private uint GJEBNLDCAHB() { }

	// RVA: 0x643A5A0 Offset: 0x643A5A0 VA: 0x643A5A0
	private Color GJEPCMONJMC() { }

	// RVA: 0x6439F70 Offset: 0x6439F70 VA: 0x6439F70
	private void MGNNAGBJLMK() { }

	// RVA: 0x643A944 Offset: 0x643A944 VA: 0x643A944
	private void MNCAFMNFCFD() { }

	// RVA: 0x643A660 Offset: 0x643A660 VA: 0x643A660
	private static Material IAEPBIKHGKI(Renderer JAFCJEHGOKI) { }

	// RVA: 0x643A7D0 Offset: 0x643A7D0 VA: 0x643A7D0
	private void HOLIDJGFBCI(Renderer JAFCJEHGOKI, Color JDPIDLHGDGB) { }

	// RVA: 0x643A35C Offset: 0x643A35C VA: 0x643A35C
	private void OLGMBBGKNFM() { }

	// RVA: 0x643A1AC Offset: 0x643A1AC VA: 0x643A1AC
	private void KCOLIAPGBMG(ref uint HCOECPEPPAK, ResourceID BPKHAGEHPGH, bool EFOAPKBHKGO) { }

	// RVA: 0x64389E8 Offset: 0x64389E8 VA: 0x64389E8
	private void DMAHLMLELDK(ResourceID BPKHAGEHPGH, float MCGKKJNFFMF) { }

	// RVA: 0x643A420 Offset: 0x643A420 VA: 0x643A420
	private VisualEffectLoadMethod GFEFDPFPINI() { }

	// RVA: 0x64396B8 Offset: 0x64396B8 VA: 0x64396B8
	private void KENFOLGMBOF() { }

	// RVA: 0x643AB48 Offset: 0x643AB48 VA: 0x643AB48
	private void NJIJBGGPOAJ(ref uint HCOECPEPPAK) { }

	// RVA: 0x643ABBC Offset: 0x643ABBC VA: 0x643ABBC Slot: 94
	protected override void MKEIDECFHMC() { }

	// RVA: 0x643AD1C Offset: 0x643AD1C VA: 0x643AD1C Slot: 95
	protected override ResourceID BJFGMHBOGJO() { }

	// RVA: 0x643ADD8 Offset: 0x643ADD8 VA: 0x643ADD8
	public void .ctor() { }

	// RVA: 0x643AE94 Offset: 0x643AE94 VA: 0x643AE94
	private static void .cctor() { }

	// RVA: 0x643AF08 Offset: 0x643AF08 VA: 0x643AF08
	public bool <>iFixBaseProxy_IsUseByOtherPlayer() { }

	// RVA: 0x643AF10 Offset: 0x643AF10 VA: 0x643AF10
	public void <>iFixBaseProxy_DoAction(object[] P0) { }

	// RVA: 0x643AF18 Offset: 0x643AF18 VA: 0x643AF18
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x643AF20 Offset: 0x643AF20 VA: 0x643AF20
	public void <>iFixBaseProxy_OnLocalPlayerEnter() { }

	// RVA: 0x643AF28 Offset: 0x643AF28 VA: 0x643AF28
	public void <>iFixBaseProxy_OnLocalPlayerExit() { }

	// RVA: 0x643AF30 Offset: 0x643AF30 VA: 0x643AF30
	public void <>iFixBaseProxy_StopUse() { }

	// RVA: 0x643AF38 Offset: 0x643AF38 VA: 0x643AF38
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x643AF40 Offset: 0x643AF40 VA: 0x643AF40
	public bool <>iFixBaseProxy_JBHGEBKOCHB() { }

	// RVA: 0x643AF48 Offset: 0x643AF48 VA: 0x643AF48
	public void <>iFixBaseProxy_OnModelShowed() { }

	// RVA: 0x643AF50 Offset: 0x643AF50 VA: 0x643AF50
	public void <>iFixBaseProxy_JJLPGKAAMEI() { }

	// RVA: 0x643AF58 Offset: 0x643AF58 VA: 0x643AF58
	public void <>iFixBaseProxy_MKEIDECFHMC() { }

	// RVA: 0x643AF60 Offset: 0x643AF60 VA: 0x643AF60
	public ResourceID <>iFixBaseProxy_BJFGMHBOGJO() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PFBOAGEBBAJ // TypeDefIndex: 35663
{

	// Fields
	public int value__; // 0x0
	public const LevelNewLuckyDrawBox.PFBOAGEBBAJ Add = 0;
	public const LevelNewLuckyDrawBox.PFBOAGEBBAJ Refresh = 1;
	public const LevelNewLuckyDrawBox.PFBOAGEBBAJ LevelUp = 2;
}
