// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelNipCatapult : BaseLevelObject // TypeDefIndex: 35670
{

	// Fields
	private const float BMCALKENGNH = 2;
	public static readonly Vector3 RailModelMountOffset; // 0x0
	public static readonly Vector3 RailMountOffset; // 0xC
	public static readonly Vector3 CatapultMountOffset; // 0x18
	public Transform MountAnchor; // 0x138
	public Transform ExitAnchor; // 0x140
	public Transform HorizontalRotRoot; // 0x148
	public Transform VerticalRotRoot; // 0x150
	private GameObject GADJGLCOKCO; // 0x158
	private readonly OMDOLGHHCIC HHNNOPHMFEB; // 0x160
	private readonly EntityVisualEffectManager OJALKDKIIOI; // 0x168
	private uint ALBGAGCHENF; // 0x170
	private uint INNFPJNDCJP; // 0x174
	private uint OMAGHNPBHGG; // 0x178
	private GameObject BDHLILFLEPN; // 0x180
	private GameObject HIGJJCOAGDJ; // 0x188
	private bool IBBMCCONIPB; // 0x190
	private bool EJJFJELNLBA; // 0x191
	private HMGPJFPFGNN DKAJJDJHGHI; // 0x198
	private Quaternion LIKCCDDHIEH; // 0x1B0
	private Vector3 ENPIGEJCHKG; // 0x1C0
	private bool PMBHEMHJNIO; // 0x1CC
	private bool HDHEGHCCGPL; // 0x1CD
	private uint IBBHEJPOCMH; // 0x1D0
	private uint PFJPJPDACLJ; // 0x1D4
	private bool GPPCMECBHNP; // 0x1D8
	private bool JELKNIDLGAB; // 0x1D9
	[CompilerGenerated]
	private bool <HPDPEAHPGKC>k__BackingField; // 0x1DA

	// Properties
	public static float BGDIEDHOCNJ { get; }
	public static float FDDPIGPMFCB { get; }
	public bool LCCAEKMHNMP { get; }
	private ResourceID DKFICNEHBON { get; }
	private ResourceID INLFIPGOBMI { get; }
	private ResourceID FHIAHICBJHB { get; }
	public Quaternion ALKNLENLMEO { get; }
	public Vector3 HLEBCAHAPKO { get; }
	public Vector3 JNBGAMAKPKN { get; }
	public Vector3 FMIBGCBGBIB { get; }
	public float HHBCINJDKCL { get; }
	public bool GLBOAJCAIAP { get; set; }

	// Methods

	// RVA: 0x643D2D8 Offset: 0x643D2D8 VA: 0x643D2D8
	public static float get_MinPitch() { }

	// RVA: 0x643D4C4 Offset: 0x643D4C4 VA: 0x643D4C4
	public static float get_MaxPitch() { }

	// RVA: 0x643D37C Offset: 0x643D37C VA: 0x643D37C
	private static void MBHGFDMJMAI(out float KIEPMOAODDM, out float OBGOPOJPNEJ) { }

	// RVA: 0x643D568 Offset: 0x643D568 VA: 0x643D568
	public bool get_UsesNipModels() { }

	// RVA: 0x643D5C0 Offset: 0x643D5C0 VA: 0x643D5C0
	private ResourceID HGFGDAHNPLP() { }

	// RVA: 0x643D6A0 Offset: 0x643D6A0 VA: 0x643D6A0
	private ResourceID LBCHACNMJMK() { }

	// RVA: 0x643D780 Offset: 0x643D780 VA: 0x643D780
	private ResourceID MBLNMCLPDJF() { }

	// RVA: 0x643D860 Offset: 0x643D860 VA: 0x643D860
	public Quaternion get_AbsoluteRotation() { }

	// RVA: 0x643D8C8 Offset: 0x643D8C8 VA: 0x643D8C8
	public Vector3 get_AbsoluteForward() { }

	// RVA: 0x643D990 Offset: 0x643D990 VA: 0x643D990
	public Vector3 get_MountPosition() { }

	[IDTag(1)]
	// RVA: 0x643DC78 Offset: 0x643DC78 VA: 0x643DC78
	public static Vector3 CalculateMountPosition(Vector3 OKPODCOONEK, Quaternion PKBAEGBAOEG) { }

	[IDTag(0)]
	// RVA: 0x643DAF4 Offset: 0x643DAF4 VA: 0x643DAF4
	public static Vector3 CalculateMountPosition(Vector3 OKPODCOONEK, Quaternion PKBAEGBAOEG, bool IOEGGOJOHAF, float CMPBPFLDPLD = 0) { }

	// RVA: 0x643DF7C Offset: 0x643DF7C VA: 0x643DF7C
	public Vector3 get_ExitPosition() { }

	// RVA: 0x643DFE0 Offset: 0x643DFE0 VA: 0x643DFE0
	public float get_LaunchSpeed() { }

	[CompilerGenerated]
	// RVA: 0x643E08C Offset: 0x643E08C VA: 0x643E08C
	public bool get_IsWaitingForLaunch() { }

	[CompilerGenerated]
	// RVA: 0x643E094 Offset: 0x643E094 VA: 0x643E094
	private void OOIAIMKAOED(bool JMBIHKHIHFF) { }

	// RVA: 0x643E09C Offset: 0x643E09C VA: 0x643E09C
	public static float SteerAirYaw(float IABMOKOINJG, float CBOAMEGLNBL, float ICJAGNIDIHL, float NLIOKAPLPGI, float MOLNBCNCJJK, float JFNNEFJACOK) { }

	// RVA: 0x643E2C8 Offset: 0x643E2C8 VA: 0x643E2C8
	public static float AirGravityMultiplier(float JMCIOBDILEG, float DGHPFJIBCLB) { }

	// RVA: 0x643E354 Offset: 0x643E354 VA: 0x643E354
	public static float WrapYaw(float ALAKLLHBBME) { }

	// RVA: 0x643DD90 Offset: 0x643DD90 VA: 0x643DD90
	public static Quaternion ClampRotation(Quaternion PKBAEGBAOEG) { }

	// RVA: 0x643E3E8 Offset: 0x643E3E8 VA: 0x643E3E8 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x643E470 Offset: 0x643E470 VA: 0x643E470 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x643E508 Offset: 0x643E508 VA: 0x643E508 Slot: 20
	protected override void OnStart() { }

	// RVA: 0x643ECFC Offset: 0x643ECFC VA: 0x643ECFC
	internal void PFLIGAMIDOL() { }

	// RVA: 0x643F3C8 Offset: 0x643F3C8 VA: 0x643F3C8 Slot: 31
	protected override void OnUpdateVisibleStateByStreamer(Vector3 KIEPMOAODDM, Vector3 OBGOPOJPNEJ) { }

	// RVA: 0x643F6C4 Offset: 0x643F6C4 VA: 0x643F6C4
	internal void NKDHDLPAHOI(LevelCatapult AMBGHKALAMB, bool IOEGGOJOHAF) { }

	// RVA: 0x643E698 Offset: 0x643E698 VA: 0x643E698
	internal void KENMHJLMMBC() { }

	// RVA: 0x643F1B8 Offset: 0x643F1B8 VA: 0x643F1B8
	private void ALDLJNDJAEH() { }

	// RVA: 0x643FA14 Offset: 0x643FA14 VA: 0x643FA14
	private void DHACNMODHBJ(string GFHPKLKJEJJ, ResourceID MLJDBBLAPNN, Transform DMNLKHIKMBH, ref GameObject CDHOHPLEAOL, Action<uint, bool, Object> PKDILIFGKIM) { }

	// RVA: 0x6440160 Offset: 0x6440160 VA: 0x6440160
	private void JKFHNHHLHMJ(uint EIECGJDANGA, bool OMONHFKDODH, Object NMIDIEOBGPJ) { }

	// RVA: 0x643FCEC Offset: 0x643FCEC VA: 0x643FCEC
	private void GCKCHGKEOEK() { }

	// RVA: 0x64405DC Offset: 0x64405DC VA: 0x64405DC
	private bool AGFDACEKJIE() { }

	// RVA: 0x64406C0 Offset: 0x64406C0 VA: 0x64406C0
	private void HENNLCBNKPH(Player LNNELHKPJFC) { }

	// RVA: 0x6440390 Offset: 0x6440390 VA: 0x6440390
	private void LIMPDBBBFIK() { }

	// RVA: 0x644087C Offset: 0x644087C VA: 0x644087C
	private void JKIHFMKDIKO() { }

	// RVA: 0x64409A0 Offset: 0x64409A0 VA: 0x64409A0
	private void DMHJJIFJCMI(uint EIECGJDANGA, bool OMONHFKDODH, Object NMIDIEOBGPJ) { }

	// RVA: 0x6440AB4 Offset: 0x6440AB4 VA: 0x6440AB4
	private void DINELEKMOFG() { }

	// RVA: 0x6440C58 Offset: 0x6440C58 VA: 0x6440C58
	private void GCFGHBANEAG(uint EIECGJDANGA, bool OMONHFKDODH, Object NMIDIEOBGPJ) { }

	// RVA: 0x6440284 Offset: 0x6440284 VA: 0x6440284
	private GameObject FLJNLHJBLCN(ResourceID MLJDBBLAPNN, GameObject CDHOHPLEAOL, Transform DMNLKHIKMBH) { }

	// RVA: 0x6440EB8 Offset: 0x6440EB8 VA: 0x6440EB8
	internal static Vector3 OEGJONIEEPC(ResourceID MLJDBBLAPNN) { }

	// RVA: 0x643FEAC Offset: 0x643FEAC VA: 0x643FEAC
	private static void JKEMNKPHJAK(GameObject CDHOHPLEAOL, Transform DMNLKHIKMBH, ResourceID MLJDBBLAPNN) { }

	// RVA: 0x643F880 Offset: 0x643F880 VA: 0x643F880
	private static void EHGGHLBJBFA(Transform BICGEPKGEMA) { }

	// RVA: 0x643F4EC Offset: 0x643F4EC VA: 0x643F4EC
	private void NCJJEKKHAJK() { }

	// RVA: 0x6440D74 Offset: 0x6440D74 VA: 0x6440D74
	private static void NNNPMGFOCPL(ResourceID MLJDBBLAPNN, GameObject CDHOHPLEAOL) { }

	// RVA: 0x643EE5C Offset: 0x643EE5C VA: 0x643EE5C
	public void SetRotation(Quaternion PKBAEGBAOEG) { }

	// RVA: 0x64411E4 Offset: 0x64411E4 VA: 0x64411E4 Slot: 72
	public override void DoAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x6441628 Offset: 0x6441628 VA: 0x6441628
	public void PrepareLaunch() { }

	// RVA: 0x6441460 Offset: 0x6441460 VA: 0x6441460
	private void CJELEEFIOCL(LAEAPMHEGFA BHGFJPDDIAD) { }

	// RVA: 0x6441900 Offset: 0x6441900 VA: 0x6441900
	public void SendAim(uint BDPKCGHJAJO) { }

	// RVA: 0x6441760 Offset: 0x6441760 VA: 0x6441760
	private Player MJMIKCIHLOG() { }

	// RVA: 0x6441A48 Offset: 0x6441A48 VA: 0x6441A48 Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x6442158 Offset: 0x6442158 VA: 0x6442158
	private void HCLCCEHEMFB() { }

	// RVA: 0x6442320 Offset: 0x6442320 VA: 0x6442320 Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6442488 Offset: 0x6442488 VA: 0x6442488
	private void BEIDEABPCIK(Player LNNELHKPJFC) { }

	// RVA: 0x644265C Offset: 0x644265C VA: 0x644265C
	private void LLCABMMPKAM(bool EFOAPKBHKGO) { }

	// RVA: 0x6442014 Offset: 0x6442014 VA: 0x6442014
	private void DONLGKNPJEC() { }

	// RVA: 0x6442858 Offset: 0x6442858 VA: 0x6442858
	internal void BMCHEBHMJKH(Player EBJFCDMDKEM) { }

	// RVA: 0x6442968 Offset: 0x6442968 VA: 0x6442968 Slot: 33
	public override void ResetForInGameReload() { }

	// RVA: 0x6442A24 Offset: 0x6442A24 VA: 0x6442A24 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x6442AB0 Offset: 0x6442AB0 VA: 0x6442AB0
	private void OnEnable() { }

	// RVA: 0x6442B78 Offset: 0x6442B78 VA: 0x6442B78
	private void OnDisable() { }

	// RVA: 0x6442BD8 Offset: 0x6442BD8 VA: 0x6442BD8 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x6442C4C Offset: 0x6442C4C VA: 0x6442C4C
	public void .ctor() { }

	// RVA: 0x6442D28 Offset: 0x6442D28 VA: 0x6442D28
	private static void .cctor() { }

	// RVA: 0x6442D90 Offset: 0x6442D90 VA: 0x6442D90
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x6442D98 Offset: 0x6442D98 VA: 0x6442D98
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x6442DA0 Offset: 0x6442DA0 VA: 0x6442DA0
	public void <>iFixBaseProxy_OnUpdateVisibleStateByStreamer(Vector3 P0, Vector3 P1) { }

	// RVA: 0x6442DA8 Offset: 0x6442DA8 VA: 0x6442DA8
	public void <>iFixBaseProxy_DoAction(object[] P0) { }

	// RVA: 0x6442DB0 Offset: 0x6442DB0 VA: 0x6442DB0
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x6442DB8 Offset: 0x6442DB8 VA: 0x6442DB8
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }

	// RVA: 0x6442DC0 Offset: 0x6442DC0 VA: 0x6442DC0
	public void <>iFixBaseProxy_ResetForInGameReload() { }

	// RVA: 0x6442DC8 Offset: 0x6442DC8 VA: 0x6442DC8
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x6442DD0 Offset: 0x6442DD0 VA: 0x6442DD0
	public void <>iFixBaseProxy_OnOnDestroy() { }
}
