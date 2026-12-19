// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelTeleportDoor : BaseLevelObject // TypeDefIndex: 35902
{

	// Fields
	public ABFDAELODLA TeleportDoorType; // 0x138
	public OHOEJHKLAIE TeleportDoorStyle; // 0x13C
	public int GroupID; // 0x140
	public bool ProvideBuff; // 0x144
	public int BuffID; // 0x148
	public Transform[] TeleportPoints; // 0x150
	public float TeleportPointRadius; // 0x158
	public string Region; // 0x160
	public string MapGroup; // 0x168
	public GameObject ArrowObj; // 0x170
	public GameObject PairedEffect; // 0x178
	public GameObject TeleportEffect; // 0x180
	public Collider TeleportTrigger; // 0x188
	private uint HIOGNNNBNIN; // 0x190
	private uint AHLIOHMFFFL; // 0x194
	private TeleportDoorArrowController KKGHAGIMOJM; // 0x198
	private Dictionary<uint, uint> PEDJLINIHPL; // 0x1A0
	private EntityVisualEffectManager DLMIOJOPPGI; // 0x1A8
	private LevelTeleportDoor GPKNICPOFFB; // 0x1B0
	private BitArrayBoolean KPNLDPFNOHO; // 0x1B8
	private GameObject JHLEBKGJGEF; // 0x1C0
	private TeleportDoor PNEAKKKKPNI; // 0x1C8
	private TeleportDoorProperty NPGFFGEIEGM; // 0x1D0
	private UIModelMatch GHLCNJMGNHJ; // 0x1D8
	private bool CJOBNGKHMEO; // 0x1E0
	private bool JLHECALGDKM; // 0x1E1
	private uint GJJBNADDPPH; // 0x1E4
	private GameObject BBICOFCHNPB; // 0x1E8
	private GameObject MOMJECOPNPL; // 0x1F0
	private OMDOLGHHCIC DBAJKPFAMKG; // 0x1F8
	private ResourceID BOPJBHAFCOC; // 0x200
	[CompilerGenerated]
	private bool <CDMJMGPILDB>k__BackingField; // 0x204
	private bool ILDHCENEBGD; // 0x205
	private LevelTeleportDoor.KPLOJHODEIE FGBIKCMGDJC; // 0x208
	protected bool MEEOAHBDNAK; // 0x20C
	public uint m_DestinationLevelObjID; // 0x210
	private GameObject INBLIDLNFBO; // 0x218

	// Properties
	private BitArrayBoolean HFOPIAGDMNB { get; }
	private GNFCCFLANDF CLIJPCBDJLL { get; }
	public bool FJIHEGCILBN { get; set; }
	public bool MHLGANIDNOE { get; }

	// Methods

	// RVA: 0x659661C Offset: 0x659661C VA: 0x659661C
	public EntityVisualEffectManager GetVisualEffectManager() { }

	// RVA: 0x65966F8 Offset: 0x65966F8 VA: 0x65966F8
	private BitArrayBoolean NJCBPKHPBPI() { }

	// RVA: 0x659692C Offset: 0x659692C VA: 0x659692C
	public bool IsVisible() { }

	// RVA: 0x659698C Offset: 0x659698C VA: 0x659698C
	private GNFCCFLANDF NLPIACPJGPJ() { }

	// RVA: 0x6596A9C Offset: 0x6596A9C VA: 0x6596A9C
	public void Init(ResourceID IJNPKCNDFGJ) { }

	// RVA: 0x6596AFC Offset: 0x6596AFC VA: 0x6596AFC Slot: 18
	public override bool Recycle() { }

	// RVA: 0x6596BD4 Offset: 0x6596BD4 VA: 0x6596BD4 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x65970F8 Offset: 0x65970F8 VA: 0x65970F8 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x6597178 Offset: 0x6597178 VA: 0x6597178
	public Vector3 GetLineHookPosition() { }

	// RVA: 0x6597248 Offset: 0x6597248 VA: 0x6597248
	public bool CheckActionValid() { }

	[CompilerGenerated]
	// RVA: 0x65976DC Offset: 0x65976DC VA: 0x65976DC
	public bool get_HasLine() { }

	[CompilerGenerated]
	// RVA: 0x65976E4 Offset: 0x65976E4 VA: 0x65976E4
	public void set_HasLine(bool JMBIHKHIHFF) { }

	// RVA: 0x65976EC Offset: 0x65976EC VA: 0x65976EC Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x6596760 Offset: 0x6596760 VA: 0x6596760
	private void PEIPDBDNOKC() { }

	// RVA: 0x65979C4 Offset: 0x65979C4 VA: 0x65979C4 Slot: 20
	protected override void OnStart() { }

	// RVA: 0x6597B0C Offset: 0x6597B0C VA: 0x6597B0C
	protected void MKLFNCDPOCM() { }

	// RVA: 0x6597D14 Offset: 0x6597D14 VA: 0x6597D14 Slot: 26
	public override void OnUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x65981C0 Offset: 0x65981C0 VA: 0x65981C0 Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x65984A0 Offset: 0x65984A0 VA: 0x65984A0 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x6598500 Offset: 0x6598500 VA: 0x6598500
	private void BMIIGBPBFBA(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x659885C Offset: 0x659885C VA: 0x659885C
	public bool IsActive() { }

	// RVA: 0x65989A0 Offset: 0x65989A0 VA: 0x65989A0
	public bool IsParachuteTeleportDoor() { }

	// RVA: 0x6598A08 Offset: 0x6598A08 VA: 0x6598A08
	public void OnLocalPlayerEnter() { }

	// RVA: 0x6598AD0 Offset: 0x6598AD0 VA: 0x6598AD0
	public void OnLocalPlayerExit() { }

	// RVA: 0x6598B8C Offset: 0x6598B8C VA: 0x6598B8C
	public void OnRemoved() { }

	// RVA: 0x6598CDC Offset: 0x6598CDC VA: 0x6598CDC
	public int GetCurHP() { }

	// RVA: 0x6598DDC Offset: 0x6598DDC VA: 0x6598DDC
	public void SetCurHP(int HJDJFBHCNLJ) { }

	// RVA: 0x6599018 Offset: 0x6599018 VA: 0x6599018 Slot: 31
	protected override void OnUpdateVisibleStateByStreamer(Vector3 KIEPMOAODDM, Vector3 OBGOPOJPNEJ) { }

	// RVA: 0x6599298 Offset: 0x6599298 VA: 0x6599298
	private void PFKDENOGIOL(uint HKGLBIIKKIG, ResourceID BOCBPFJALOP, GameObject APDNDLCPIGF) { }

	// RVA: 0x6599704 Offset: 0x6599704 VA: 0x6599704
	private void FHCNCLHCIEP(uint HKGLBIIKKIG, ResourceID BOCBPFJALOP, GameObject APDNDLCPIGF) { }

	// RVA: 0x65999BC Offset: 0x65999BC VA: 0x65999BC
	private void JODFFPNMNMO(uint HKGLBIIKKIG, ResourceID BOCBPFJALOP, GameObject APDNDLCPIGF) { }

	// RVA: 0x6597774 Offset: 0x6597774 VA: 0x6597774
	private void FKNINGFALLL(LevelTeleportDoor.KPLOJHODEIE HKFDKOHDDEG) { }

	// RVA: 0x6599B90 Offset: 0x6599B90 VA: 0x6599B90
	private void ALDLJNDJAEH(LevelTeleportDoor.KPLOJHODEIE HKFDKOHDDEG) { }

	// RVA: 0x659A2D4 Offset: 0x659A2D4 VA: 0x659A2D4
	public void CancelOrDetachEntityVisualEffect(LevelTeleportDoor.ADAHCNCLGOP LJODGNIEKLL) { }

	// RVA: 0x659703C Offset: 0x659703C VA: 0x659703C
	private void KKHGJHJGPPG() { }

	// RVA: 0x6596D34 Offset: 0x6596D34 VA: 0x6596D34
	private void NCJJEKKHAJK(LevelTeleportDoor.KPLOJHODEIE HKFDKOHDDEG) { }

	// RVA: 0x6597F1C Offset: 0x6597F1C VA: 0x6597F1C
	private void NAPGOJFOCCC() { }

	// RVA: 0x659A628 Offset: 0x659A628 VA: 0x659A628
	private void FNMEJKMIMPA(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }

	// RVA: 0x659A8C8 Offset: 0x659A8C8 VA: 0x659A8C8
	public void ShowTeleportEffect() { }

	// RVA: 0x659AE38 Offset: 0x659AE38 VA: 0x659AE38
	private void FFAINEGKFEO(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }

	// RVA: 0x659B230 Offset: 0x659B230 VA: 0x659B230
	public void InitByServer(uint OFHHJCMGMFN, uint DMDMMMPAEDA, bool CPJFAIGOKMB) { }

	// RVA: 0x659ABC0 Offset: 0x659ABC0 VA: 0x659ABC0
	public void ShowWorkshopTeleportEffect() { }

	// RVA: 0x659A050 Offset: 0x659A050 VA: 0x659A050
	private ResourceID LPDLENEDDPF() { }

	// RVA: 0x659A480 Offset: 0x659A480 VA: 0x659A480
	private ResourceID KEBAENGPCFC() { }

	// RVA: 0x659ACA8 Offset: 0x659ACA8 VA: 0x659ACA8
	private ResourceID GENALPOJEOB(OHOEJHKLAIE NFGODEOKJDM) { }

	// RVA: 0x659B3AC Offset: 0x659B3AC VA: 0x659B3AC
	public bool get_IsAlone() { }

	// RVA: 0x659B404 Offset: 0x659B404 VA: 0x659B404
	public void BecomePair(uint NFLGJAABLHM) { }

	// RVA: 0x659B504 Offset: 0x659B504 VA: 0x659B504 Slot: 89
	public virtual void BecomeAlone() { }

	// RVA: 0x659B5F0 Offset: 0x659B5F0 VA: 0x659B5F0
	public bool NeedDelayTransfer() { }

	// RVA: 0x659B6D0 Offset: 0x659B6D0 VA: 0x659B6D0
	public void ClientRefreshPrepareTransferEffect(bool ODFDOPMFIIE) { }

	// RVA: 0x659BB30 Offset: 0x659BB30 VA: 0x659BB30
	public void OnPrepareTrasferEffectStateSync(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x659B8F8 Offset: 0x659B8F8 VA: 0x659B8F8
	public void PrepareTrasferEffectStateSync(bool ODFDOPMFIIE) { }

	// RVA: 0x659BBB0 Offset: 0x659BBB0 VA: 0x659BBB0 Slot: 64
	public override bool CreateDynamicallyForUGC(string GFHCKJJNHMI) { }

	// RVA: 0x659BC38 Offset: 0x659BC38 VA: 0x659BC38
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x659BD50 Offset: 0x659BD50 VA: 0x659BD50
	private void BLILALOANEL() { }

	[CompilerGenerated]
	// RVA: 0x659BD9C Offset: 0x659BD9C VA: 0x659BD9C
	private void FIIDCDHMJCC() { }

	// RVA: 0x659BDE8 Offset: 0x659BDE8 VA: 0x659BDE8
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x659BDF0 Offset: 0x659BDF0 VA: 0x659BDF0
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x659BDF8 Offset: 0x659BDF8 VA: 0x659BDF8
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x659BE00 Offset: 0x659BE00 VA: 0x659BE00
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x659BE08 Offset: 0x659BE08 VA: 0x659BE08
	public void <>iFixBaseProxy_OnUpdate(float P0, float P1) { }

	// RVA: 0x659BE10 Offset: 0x659BE10 VA: 0x659BE10
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x659BE18 Offset: 0x659BE18 VA: 0x659BE18
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x659BE20 Offset: 0x659BE20 VA: 0x659BE20
	public void <>iFixBaseProxy_OnUpdateVisibleStateByStreamer(Vector3 P0, Vector3 P1) { }

	// RVA: 0x659BE28 Offset: 0x659BE28 VA: 0x659BE28
	public bool <>iFixBaseProxy_CreateDynamicallyForUGC(string P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum KPLOJHODEIE // TypeDefIndex: 35900
{

	// Fields
	public int value__; // 0x0
	public const LevelTeleportDoor.KPLOJHODEIE NONE = 0;
	public const LevelTeleportDoor.KPLOJHODEIE Acite_Show = 1;
	public const LevelTeleportDoor.KPLOJHODEIE Active_Hide = 2;
	public const LevelTeleportDoor.KPLOJHODEIE Streamer_Show = 3;
	public const LevelTeleportDoor.KPLOJHODEIE Streamer_Hide = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ADAHCNCLGOP // TypeDefIndex: 35901
{

	// Fields
	public int value__; // 0x0
	public const LevelTeleportDoor.ADAHCNCLGOP EModelEffect = 0;
	public const LevelTeleportDoor.ADAHCNCLGOP ELineEffect = 1;
	public const LevelTeleportDoor.ADAHCNCLGOP EStartEffect = 2;
}
