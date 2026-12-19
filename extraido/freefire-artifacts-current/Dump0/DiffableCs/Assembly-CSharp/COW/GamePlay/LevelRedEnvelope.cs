// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class LevelRedEnvelope : BaseLevelObject // TypeDefIndex: 35805
{

	// Fields
	public Transform TitleNode; // 0x138
	public GameObject AliveEffect; // 0x140
	private CADEFBGCPFE DHGOFHHEONP; // 0x148
	private HMGPJFPFGNN LOLDBHMOLFL; // 0x150
	private string POHAKJIKGLH; // 0x168
	private bool HKINGMEOKLH; // 0x170
	private UIHudNameRedEnvelopeController FDGEIDIHFBC; // 0x178
	private AudioResource JDLCJFLGDHD; // 0x180
	private Animator JKPOFHNONCP; // 0x188
	public static uint birthdayCakeID; // 0x0
	private List<RedEnvelopeAwardDisplayInfo> MNJGDLEDBPG; // 0x190
	private RedEnvelopeAwardDisplayInfo NIFLAAOFOKH; // 0x198
	private ResourceID BOPJBHAFCOC; // 0x1A0

	// Properties
	public bool KGGGGGMGPAB { get; }
	public List<RedEnvelopeAwardDisplayInfo> GJPLOHLKIKJ { get; }
	public HMGPJFPFGNN EKHJCNJNHAC { get; }
	public string KLNGEIHKBJO { get; }
	public CADEFBGCPFE BKCOIGDFJFF { get; }
	public RedEnvelopeAwardDisplayInfo HDJCGLPKLIH { get; set; }

	// Methods

	// RVA: 0x652E368 Offset: 0x652E368 VA: 0x652E368
	public bool get_IsActive() { }

	// RVA: 0x652E3C8 Offset: 0x652E3C8 VA: 0x652E3C8
	public List<RedEnvelopeAwardDisplayInfo> get_ReceivedList() { }

	// RVA: 0x652E428 Offset: 0x652E428 VA: 0x652E428
	public HMGPJFPFGNN get_OwnerID() { }

	// RVA: 0x652E49C Offset: 0x652E49C VA: 0x652E49C
	public string get_OwnerName() { }

	// RVA: 0x652E4F4 Offset: 0x652E4F4 VA: 0x652E4F4
	public CADEFBGCPFE get_RedData() { }

	// RVA: 0x652E554 Offset: 0x652E554 VA: 0x652E554 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x652E5B8 Offset: 0x652E5B8 VA: 0x652E5B8 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x652E638 Offset: 0x652E638 VA: 0x652E638 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x652E6C0 Offset: 0x652E6C0 VA: 0x652E6C0
	public RedEnvelopeAwardDisplayInfo get_MyReceivedData() { }

	// RVA: 0x652E720 Offset: 0x652E720 VA: 0x652E720
	public void set_MyReceivedData(RedEnvelopeAwardDisplayInfo JMBIHKHIHFF) { }

	// RVA: 0x652E790 Offset: 0x652E790 VA: 0x652E790
	public void Init(CADEFBGCPFE BHALEMFNGJN, ulong ABNKBCKCHLD, ResourceID IJNPKCNDFGJ) { }

	// RVA: 0x652EB6C Offset: 0x652EB6C VA: 0x652EB6C Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x652EDB0 Offset: 0x652EDB0 VA: 0x652EDB0 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x652EE88 Offset: 0x652EE88 VA: 0x652EE88
	public void AddReceivedAward(EODFBJHLEEN NALDGMJOJEN) { }

	// RVA: 0x652F440 Offset: 0x652F440 VA: 0x652F440 Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x652F598 Offset: 0x652F598 VA: 0x652F598 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x652F5F8 Offset: 0x652F5F8 VA: 0x652F5F8
	protected void BLGMALFIADN(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x652F758 Offset: 0x652F758 VA: 0x652F758
	public void AddNameHud() { }

	// RVA: 0x652E990 Offset: 0x652E990 VA: 0x652E990
	private void PFMHKDILAGN() { }

	// RVA: 0x652ECD4 Offset: 0x652ECD4 VA: 0x652ECD4
	private void MEGGCKLCEHP() { }

	// RVA: 0x652F8DC Offset: 0x652F8DC VA: 0x652F8DC
	private void KIBLFLDGIBN() { }

	// RVA: 0x652FA30 Offset: 0x652FA30 VA: 0x652FA30
	public void .ctor() { }

	// RVA: 0x652FB5C Offset: 0x652FB5C VA: 0x652FB5C
	private static void .cctor() { }

	// RVA: 0x652FBB0 Offset: 0x652FBB0 VA: 0x652FBB0
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x652FBB8 Offset: 0x652FBB8 VA: 0x652FBB8
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x652FBC0 Offset: 0x652FBC0 VA: 0x652FBC0
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x652FBC8 Offset: 0x652FBC8 VA: 0x652FBC8
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x652FBD0 Offset: 0x652FBD0 VA: 0x652FBD0
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x652FBD8 Offset: 0x652FBD8 VA: 0x652FBD8
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }
}
