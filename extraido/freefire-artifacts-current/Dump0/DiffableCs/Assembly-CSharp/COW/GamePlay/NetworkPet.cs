// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class NetworkPet : COWReplicationEntity, IEventContext // TypeDefIndex: 36607
{

	// Fields
	protected NetworkPet.FNIOKOCMLBN IDAGHNBHDMD; // 0x80
	protected uint AILBGIAMODD; // 0x88
	[Header("Settings")]
	public GameObject m_Model; // 0x90
	public PetAnimComponent m_AnimComp; // 0x98
	public Transform NamePos; // 0xA0
	public bool ParachuteBinding; // 0xA8
	public string ParachuteBindBoneName; // 0xB0
	public Vector3 ParachuteTargetOffset; // 0xB8
	public Vector3 ParachuteTargetAngle; // 0xC4
	public bool ParachuteSimulation; // 0xD0
	protected float KOIJLJAJLND; // 0xD4
	protected float JIODECONEIK; // 0xD8
	protected float BEIEBICJNMF; // 0xDC
	protected float HLKHEBDBOBO; // 0xE0
	private float COAJFGIDELB; // 0xE4
	private Vector3 MCPPLDBMLOO; // 0xE8
	private float KPKLFJLCFGG; // 0xF4
	private float BCDFNEPADJC; // 0xF8
	private float PJGKKFIJIIE; // 0xFC
	private float EFGPPCHBKFB; // 0x100
	private float BAIPPCBBDBJ; // 0x104
	private float FOIJDMCDCGC; // 0x108
	[Header("Readonly")]
	public OPFEGNEELML Category; // 0x10C
	public uint Id; // 0x110
	public Player Owner; // 0x118
	public HMGPJFPFGNN OwnerID; // 0x120
	public string Name; // 0x138
	public int DataID; // 0x140
	public int Level; // 0x144
	private bool MKMGKOJNMCJ; // 0x148
	private bool MEMADDBEANI; // 0x149
	private float JFOOEEHLAFD; // 0x14C
	public JNKPELKGKIG m_CurrentAction; // 0x150
	public byte m_CurrentActionParam; // 0x154
	public bool m_LowQuality; // 0x155
	public bool m_HidingForRole; // 0x156
	public bool m_SkipShowAnimForRole; // 0x157
	public int m_SyncTick; // 0x158
	public int m_UpdateTick; // 0x15C
	public float m_LastUpdateVisibilityTime; // 0x160
	protected Transform AFFDPLEIKKI; // 0x168
	protected bool NOHOEDJKGGB; // 0x170
	protected float NNNPPPGPJOF; // 0x174
	public List<uint> UnclockedActionIDs; // 0x178
	protected List<PNAEBOAPHMN> MCGAEKFCNAG; // 0x180
	public ResourceID m_ResId; // 0x188
	[SerializeField]
	private bool m_IsHiddenShell; // 0x18C
	[CompilerGenerated]
	private bool <GIHMIMMPMDH>k__BackingField; // 0x18D

	// Properties
	private static bool AAJPHEECDOD { get; }
	public bool DGKNLIFFCFK { get; }
	public bool JHEGPPACINE { get; }
	public bool KGGGGGMGPAB { get; set; }

	// Methods

	// RVA: 0x6944558 Offset: 0x6944558 VA: 0x6944558
	private static bool EJIADOHDPJB() { }

	// RVA: 0x69445FC Offset: 0x69445FC VA: 0x69445FC
	public bool get_IsHiddenShell() { }

	// RVA: 0x6944654 Offset: 0x6944654 VA: 0x6944654 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x69446B0 Offset: 0x69446B0 VA: 0x69446B0
	public void Init(OPFEGNEELML PEAPENBLFDM, uint MGLNGCPFCNP, Player CPPADHGBCEG, string AJMECPJJKMB, int OFHHJCMGMFN, int HPNDPNOFMPL, PetData BHALEMFNGJN, PetSkinData GADCHHEEGPN, bool JDGDMNFJFLC) { }

	// RVA: 0x6944F84 Offset: 0x6944F84 VA: 0x6944F84
	protected void FHHOFDBPFDN() { }

	// RVA: 0x6945DD0 Offset: 0x6945DD0 VA: 0x6945DD0 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x6946314 Offset: 0x6946314 VA: 0x6946314 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x6946380 Offset: 0x6946380 VA: 0x6946380
	public List<PNAEBOAPHMN> GetSkills() { }

	[IDTag(0)]
	// RVA: 0x69463D8 Offset: 0x69463D8 VA: 0x69463D8
	public PNAEBOAPHMN GetSkill(ILFBBIKLKNJ NFGODEOKJDM) { }

	[IDTag(1)]
	// RVA: 0x6946688 Offset: 0x6946688 VA: 0x6946688
	public PNAEBOAPHMN GetSkill(string NFGODEOKJDM) { }

	// RVA: 0x69468D0 Offset: 0x69468D0 VA: 0x69468D0
	public void AddSkill(PNAEBOAPHMN PACALFLMOPP) { }

	// RVA: 0x6946148 Offset: 0x6946148 VA: 0x6946148
	private void NNKNBCKFOPN() { }

	// RVA: 0x6946A2C Offset: 0x6946A2C VA: 0x6946A2C
	public void ChangeSkills(List<PNAEBOAPHMN> GGOOBNLPJEP) { }

	// RVA: 0x6945BA0 Offset: 0x6945BA0 VA: 0x6945BA0
	protected void JFIGDOOEAMF() { }

	// RVA: 0x6945F18 Offset: 0x6945F18 VA: 0x6945F18
	protected void PJPAONNJCLI() { }

	// RVA: 0x694514C Offset: 0x694514C VA: 0x694514C
	public List<PetActionData> GetAllActionData() { }

	// RVA: 0x6947A1C Offset: 0x6947A1C VA: 0x6947A1C
	public List<PetActionData> GetUnlockedActionData() { }

	// RVA: 0x6947B88 Offset: 0x6947B88 VA: 0x6947B88
	public float GetCurrentPetSkillCD() { }

	// RVA: 0x6947DEC Offset: 0x6947DEC VA: 0x6947DEC
	public PetSkillLevelData GetCurrentPetSkill() { }

	// RVA: 0x69475E4 Offset: 0x69475E4 VA: 0x69475E4
	private static void IBBCGCMOGIK(int EHNDGPNHPIG, List<uint> DLLOKNDOKDD, Action<PetActionData> PKDILIFGKIM) { }

	// RVA: 0x6947F9C Offset: 0x6947F9C VA: 0x6947F9C
	public float GetNameHeight() { }

	// RVA: 0x6947FFC Offset: 0x6947FFC VA: 0x6947FFC
	public static bool IsMoving(JNKPELKGKIG OADIMEDFCLO) { }

	// RVA: 0x6945B1C Offset: 0x6945B1C VA: 0x6945B1C
	protected void EPMDKEMHPKH() { }

	// RVA: 0x6948344 Offset: 0x6948344 VA: 0x6948344
	protected void DCDJBKJEBCC() { }

	// RVA: 0x6948170 Offset: 0x6948170 VA: 0x6948170
	protected void MNFHOADJCOI(bool JBIJFIGOFMH) { }

	// RVA: 0x694840C Offset: 0x694840C VA: 0x694840C
	protected void KKMKCCBPOLP() { }

	// RVA: 0x694853C Offset: 0x694853C VA: 0x694853C
	public bool get_IsVisible() { }

	// RVA: 0x6943F7C Offset: 0x6943F7C VA: 0x6943F7C Slot: 40
	protected virtual void NMBNDPNEHOG(bool EFOAPKBHKGO, bool DBGIMPBACGM) { }

	[CompilerGenerated]
	// RVA: 0x69486FC Offset: 0x69486FC VA: 0x69486FC
	public bool get_IsActive() { }

	[CompilerGenerated]
	// RVA: 0x6948704 Offset: 0x6948704 VA: 0x6948704
	protected void EIMPDOKCBIL(bool JMBIHKHIHFF) { }

	// RVA: 0x694870C Offset: 0x694870C VA: 0x694870C
	public void RequestPlayAnim(uint MGLNGCPFCNP, bool HGBIJJKHBED = false) { }

	// RVA: 0x6948994 Offset: 0x6948994 VA: 0x6948994
	public void RequestShowPet() { }

	// RVA: 0x69489FC Offset: 0x69489FC VA: 0x69489FC
	public void RequestHidePet() { }

	[IDTag(1)]
	// RVA: 0x6948A5C Offset: 0x6948A5C VA: 0x6948A5C
	private void DHPJAMFGFCP() { }

	[IDTag(0)]
	// RVA: 0x6948AB8 Offset: 0x6948AB8 VA: 0x6948AB8
	private void DHPJAMFGFCP(ObserverSwitchContext HKMMKMOFEBN) { }

	// RVA: 0x6945370 Offset: 0x6945370 VA: 0x6945370
	private void OJOGHAEHHNL(bool IGAJKAOHPAA = false) { }

	// RVA: 0x6945258 Offset: 0x6945258 VA: 0x6945258
	private void GBINFLDFHMM(bool OCEPCBEKBOH, bool CKPHMFHMENE, bool IAMENMONCDO = false) { }

	// RVA: 0x6948DC4 Offset: 0x6948DC4 VA: 0x6948DC4
	public void SyncState(uint OKGEPPFEOHP, DJCBEAFLFGM FJEMKCPDAEH) { }

	// RVA: 0x6949068 Offset: 0x6949068 VA: 0x6949068
	private void EDGLFCOJMMJ(uint OKGEPPFEOHP, DJCBEAFLFGM FJEMKCPDAEH) { }

	// RVA: 0x69494F4 Offset: 0x69494F4 VA: 0x69494F4 Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x694A2FC Offset: 0x694A2FC VA: 0x694A2FC
	private void MGHBOAINIHP(bool MDMMJMHJKNM, bool KIAABILEDFC, float JGPEBEGNBGC) { }

	// RVA: 0x6948B1C Offset: 0x6948B1C VA: 0x6948B1C
	private bool JIELFIELPAH() { }

	// RVA: 0x694A7FC Offset: 0x694A7FC VA: 0x694A7FC
	public void SimParachutting(float JFNNEFJACOK) { }

	// RVA: 0x694A918 Offset: 0x694A918 VA: 0x694A918 Slot: 26
	public override void OnUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6949FB0 Offset: 0x6949FB0 VA: 0x6949FB0
	protected void PAKHIFOBEGG(float JFNNEFJACOK) { }

	// RVA: 0x694ABA4 Offset: 0x694ABA4 VA: 0x694ABA4
	protected void COIIJGCKALI() { }

	// RVA: 0x6948E90 Offset: 0x6948E90 VA: 0x6948E90
	protected void AJCDCCGJEIB(JNKPELKGKIG EMIKAGINLBK, uint OKGEPPFEOHP, DJCBEAFLFGM FJEMKCPDAEH) { }

	// RVA: 0x694AEA8 Offset: 0x694AEA8 VA: 0x694AEA8
	public void ForceShowHide() { }

	// RVA: 0x694A4E0 Offset: 0x694A4E0 VA: 0x694A4E0
	protected bool ODPEFLBKMDO() { }

	// RVA: 0x694A74C Offset: 0x694A74C VA: 0x694A74C
	protected void AAGIKIGAKLN(bool PKDCMPPAHPC, bool MOGCMGGHGMO) { }

	// RVA: 0x694A3D8 Offset: 0x694A3D8 VA: 0x694A3D8
	protected bool EJMBCAKCBAJ() { }

	// RVA: 0x694ACE8 Offset: 0x694ACE8 VA: 0x694ACE8
	protected void GPMKNMAKAOE() { }

	// RVA: 0x694805C Offset: 0x694805C VA: 0x694805C
	protected void MEPGLMKLNAF() { }

	// RVA: 0x694979C Offset: 0x694979C VA: 0x694979C
	protected void BACHAJNKHFF(float JFNNEFJACOK) { }

	// RVA: 0x694AF04 Offset: 0x694AF04 VA: 0x694AF04
	private void JECHMAJCHKK() { }

	// RVA: 0x694B010 Offset: 0x694B010 VA: 0x694B010
	public void ChangeSkin(uint INJFCEKLGPG) { }

	// RVA: 0x694B8A0 Offset: 0x694B8A0 VA: 0x694B8A0
	public void DestorySelf() { }

	// RVA: 0x69441C4 Offset: 0x69441C4 VA: 0x69441C4 Slot: 41
	protected virtual void PFDNGPOLAIO() { }

	// RVA: 0x694BA7C Offset: 0x694BA7C VA: 0x694BA7C
	public void OnResetServerTime() { }

	// RVA: 0x694BAE4 Offset: 0x694BAE4 VA: 0x694BAE4 Slot: 32
	public override void RecycleForInGameReload() { }

	// RVA: 0x69443EC Offset: 0x69443EC VA: 0x69443EC
	public void .ctor() { }

	// RVA: 0x694BBCC Offset: 0x694BBCC VA: 0x694BBCC
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x694BBD4 Offset: 0x694BBD4 VA: 0x694BBD4
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x694BBDC Offset: 0x694BBDC VA: 0x694BBDC
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }

	// RVA: 0x694BBE4 Offset: 0x694BBE4 VA: 0x694BBE4
	public void <>iFixBaseProxy_OnUpdate(float P0, float P1) { }

	// RVA: 0x694BBEC Offset: 0x694BBEC VA: 0x694BBEC
	public void <>iFixBaseProxy_RecycleForInGameReload() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FNIOKOCMLBN : ShadowStateBase // TypeDefIndex: 36605
{

	// Fields
	public Vector3 NKJJDGNCAMB; // 0x24
	public Vector3 ANAIGJIFOAK; // 0x30
	public Vector3 DGMECDNPAHB; // 0x3C
	public Quaternion EENNOFPPBCF; // 0x48
	public JNKPELKGKIG JHNMIAFMKIJ; // 0x58
	public byte BKEKGJDLIEP; // 0x5C

	// Methods

	// RVA: 0x6944F7C Offset: 0x6944F7C VA: 0x6944F7C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class KKNLBBLAMIL // TypeDefIndex: 36606
{

	// Fields
	public List<PetActionData> FJEMKCPDAEH; // 0x10

	// Methods

	// RVA: 0x6947B80 Offset: 0x6947B80 VA: 0x6947B80
	public void .ctor() { }

	// RVA: 0x694BBF4 Offset: 0x694BBF4 VA: 0x694BBF4
	internal void HCNKOPPIDCN(PetActionData BHKNNDHMIIK) { }
}
