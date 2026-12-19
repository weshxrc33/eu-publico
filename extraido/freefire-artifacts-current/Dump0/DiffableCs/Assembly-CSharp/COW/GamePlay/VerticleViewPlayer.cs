// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class VerticleViewPlayer : AttackableEntity // TypeDefIndex: 37992
{

	// Fields
	[Header("Net Sync Data")]
	public HMGPJFPFGNN VPlayerId; // 0x88
	public bool HasFireInput; // 0xA0
	public uint GunId; // 0xA4
	public bool IsLocalPlayer; // 0xA8
	public float LifeTime; // 0xAC
	[Header("Client")]
	public Transform ModelRoot; // 0xB0
	public Transform ArtRoot; // 0xB8
	public float MoveSpeed; // 0xC0
	public bool IsFiring; // 0xC4
	public List<uint> m_GunIdList; // 0xC8
	public MeshRenderer EffectCircle; // 0xD0
	public GameObject Listener; // 0xD8
	public Renderer[] GunGuides; // 0xE0
	public float GrenadeLineOffset; // 0xE8
	public int GrenadePointCnt; // 0xEC
	public int TeamIndex; // 0xF0
	public bool ReverseInput; // 0xF4
	private uint[] FAJEFKFGHKJ; // 0xF8
	private Vector3 CBMDJDPDBJJ; // 0x100
	private UserControlHandler CFGCFOJMDMO; // 0x110
	private UIHudVerticlePlayerHPController CJKFDEACNDO; // 0x118
	private Rigidbody DJNJCBANKPF; // 0x120
	private bool ONGLPELHNOM; // 0x128
	private VerticleGunController FCOBFFDKOFP; // 0x130
	private Dictionary<uint, VerticleGunController> PIPBJALNLAK; // 0x138
	private UIVerticleViewGameScene HKHGNMNJAJK; // 0x140
	private KOLJMDNLMBI CGJLCJNDNOO; // 0x148
	private Transform ACFJKGPAFGI; // 0x150
	private int LGLJOAOOLOD; // 0x158
	private static float EFBEBAPNCGK; // 0x0
	private Animator FBHCDCJEFGN; // 0x160
	private float AEIPOHOLMPK; // 0x168
	private float JHNHABPDHLB; // 0x16C
	private float GAFEGCBHJIC; // 0x170
	private Transform HMBCPDOBEGH; // 0x178
	private MeshRenderer[] MFNMKJAOGFB; // 0x180
	private float FPOPEIPPENC; // 0x188
	private float DBDOPIMBPBI; // 0x18C
	private const string LICGCKHIHOO = "VERTICLEVIEWGUN";
	private float DHPNCGPJFEO; // 0x190
	private float PJHNJEKJIOJ; // 0x194
	private float BHPLDMOKEEL; // 0x198
	private float CMIBBGDCJFL; // 0x19C
	private bool HPBAFOILAOO; // 0x1A0
	private AudioSource EDEONHHHHIB; // 0x1A8
	private GameObject JHNLCLJGPEC; // 0x1B0
	private static float MCKHIHPAHCD; // 0x4
	private float HABCLAEOIPF; // 0x1B8
	private VerticleViewPlayer.HJAMPBFLFFP KEDEKHCCOPB; // 0x1BC
	protected uint AILBGIAMODD; // 0x1C0
	private VerticleViewPlayer.FNIOKOCMLBN IDAGHNBHDMD; // 0x1C8
	[HideInInspector]
	public bool IsInitModels; // 0x1D0
	private VerticleViewPlayer.DIIKNJJLLBL EKCPOCOIPKM; // 0x1D4

	// Properties
	public int NHPCKJECEIP { get; set; }
	public int KPHGGGLKECP { get; set; }
	public int DBFCCJFFION { get; set; }
	public int BNJJKFFIIHK { get; set; }
	public int JALHHKBFKFC { get; }
	public int PCOICJHOJHB { get; }
	public int BNJPFFCPCLK { get; }

	// Methods

	// RVA: 0x6E27824 Offset: 0x6E27824 VA: 0x6E27824
	public int get_CurHP() { }

	// RVA: 0x6E27934 Offset: 0x6E27934 VA: 0x6E27934
	public void set_CurHP(int JMBIHKHIHFF) { }

	// RVA: 0x6E27A50 Offset: 0x6E27A50 VA: 0x6E27A50
	public int get_MaxHP() { }

	// RVA: 0x6E27B60 Offset: 0x6E27B60 VA: 0x6E27B60
	public void set_MaxHP(int JMBIHKHIHFF) { }

	// RVA: 0x6E27C7C Offset: 0x6E27C7C VA: 0x6E27C7C
	public int get_CurEP() { }

	// RVA: 0x6E27D94 Offset: 0x6E27D94 VA: 0x6E27D94
	public void set_CurEP(int JMBIHKHIHFF) { }

	// RVA: 0x6E27EB0 Offset: 0x6E27EB0 VA: 0x6E27EB0
	public int get_MaxEP() { }

	// RVA: 0x6E27FC8 Offset: 0x6E27FC8 VA: 0x6E27FC8
	public void set_MaxEP(int JMBIHKHIHFF) { }

	// RVA: 0x6E280E4 Offset: 0x6E280E4 VA: 0x6E280E4
	public int get_KillCount() { }

	// RVA: 0x6E281FC Offset: 0x6E281FC VA: 0x6E281FC
	public int get_DeadCount() { }

	// RVA: 0x6E28314 Offset: 0x6E28314 VA: 0x6E28314
	public int get_TotalDamage() { }

	// RVA: 0x6E28428 Offset: 0x6E28428 VA: 0x6E28428
	private void Awake() { }

	// RVA: 0x6E28B78 Offset: 0x6E28B78 VA: 0x6E28B78 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x6E28C98 Offset: 0x6E28C98 VA: 0x6E28C98
	private void GLFAAAKMDBO() { }

	// RVA: 0x6E28D7C Offset: 0x6E28D7C VA: 0x6E28D7C Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x6E295CC Offset: 0x6E295CC VA: 0x6E295CC
	protected void NMAOJIFFCHK(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x6E29DC4 Offset: 0x6E29DC4 VA: 0x6E29DC4
	protected void GANDEICHIED(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x6E29F1C Offset: 0x6E29F1C VA: 0x6E29F1C
	protected void FKNKEENGONO(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x6E2A0B8 Offset: 0x6E2A0B8 VA: 0x6E2A0B8
	protected void BMIBEMGJNCM(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x6E2A2E8 Offset: 0x6E2A2E8 VA: 0x6E2A2E8
	protected void MNFKMHKDBHB(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x6E2A3EC Offset: 0x6E2A3EC VA: 0x6E2A3EC
	protected void EHJICFDDCDN(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x6E2A63C Offset: 0x6E2A63C VA: 0x6E2A63C
	public void SetData(bool FDAFDDJMDLN, HMGPJFPFGNN MLEMDLEGAFG) { }

	// RVA: 0x6E2AAF4 Offset: 0x6E2AAF4 VA: 0x6E2AAF4
	private uint CPBPIAIFCKI(MIOEMABAGNM KNCAOKOMCCF) { }

	// RVA: 0x6E2AB70 Offset: 0x6E2AB70 VA: 0x6E2AB70
	private void FFOMMGEILIP(MIOEMABAGNM KNCAOKOMCCF, uint OBKMAPALBJI) { }

	// RVA: 0x6E2AC00 Offset: 0x6E2AC00 VA: 0x6E2AC00
	private Renderer FFNLICOIFLI(MIOEMABAGNM KNCAOKOMCCF) { }

	// RVA: 0x6E289B0 Offset: 0x6E289B0 VA: 0x6E289B0
	private void CGOLLBBDKAM(MIOEMABAGNM KNCAOKOMCCF, bool MNAPLDAMPPL) { }

	// RVA: 0x6E2AC7C Offset: 0x6E2AC7C VA: 0x6E2AC7C
	private void ECMMMKBNGHB(uint KPEIALBCKGJ) { }

	// RVA: 0x6E2B0C4 Offset: 0x6E2B0C4 VA: 0x6E2B0C4
	public VerticleGunController GetGunCtrlById(uint OBKMAPALBJI) { }

	// RVA: 0x6E2BB80 Offset: 0x6E2BB80 VA: 0x6E2BB80
	public void InitModel(ResourceID IJNPKCNDFGJ) { }

	// RVA: 0x6E2A930 Offset: 0x6E2A930 VA: 0x6E2A930
	private void PBHGIIKPBBB() { }

	// RVA: 0x6E2C07C Offset: 0x6E2C07C VA: 0x6E2C07C
	public UserControlHandler GetUserControlHandler() { }

	// RVA: 0x6E2C0DC Offset: 0x6E2C0DC VA: 0x6E2C0DC Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6E2CC68 Offset: 0x6E2CC68 VA: 0x6E2CC68
	private void LateUpdate() { }

	// RVA: 0x6E2CEC4 Offset: 0x6E2CEC4 VA: 0x6E2CEC4 Slot: 26
	public override void OnUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6E2C608 Offset: 0x6E2C608 VA: 0x6E2C608
	private void GJAGFNPBMDD() { }

	// RVA: 0x6E2B464 Offset: 0x6E2B464 VA: 0x6E2B464
	public void DrawRectMesh(float DANKINDACDP, float MEGEBMBCAIO) { }

	[ContextMenu("DrawSectorMeshRenderer")]
	// RVA: 0x6E2B674 Offset: 0x6E2B674 VA: 0x6E2B674
	public void DrawSectorMeshRenderer() { }

	// RVA: 0x6E2D518 Offset: 0x6E2D518 VA: 0x6E2D518
	public void DrawGrenadeLine(int NFHIOCKHPPL, float MBOFDMMJFGD) { }

	// RVA: 0x6E2BEC8 Offset: 0x6E2BEC8 VA: 0x6E2BEC8
	private void BKHDOLIPCBH(VerticleViewPlayer.HJAMPBFLFFP GFHPKLKJEJJ) { }

	// RVA: 0x6E2D7E0 Offset: 0x6E2D7E0 VA: 0x6E2D7E0
	private void HLDDCHACJAA(VerticleViewPlayer.LGLNPLDMMOD GMNFOKAPAHO, int IFKFOMIDCDA) { }

	[IteratorStateMachine]
	// RVA: 0x6E2D880 Offset: 0x6E2D880 VA: 0x6E2D880
	private IEnumerator GCKHAIMELCB() { }

	// RVA: 0x6E2C514 Offset: 0x6E2C514 VA: 0x6E2C514
	private void KCOHBGNLFOG() { }

	// RVA: 0x6E2CB70 Offset: 0x6E2CB70 VA: 0x6E2CB70
	private void CKMAFACMFLE(bool GCOGEMACKFC) { }

	// RVA: 0x6E2D6F8 Offset: 0x6E2D6F8 VA: 0x6E2D6F8
	private void FLNINIJBCEO() { }

	// RVA: 0x6E2D934 Offset: 0x6E2D934 VA: 0x6E2D934
	private void LMKINMFHHBB(float AIBNPEIABGO) { }

	// RVA: 0x6E2DCE0 Offset: 0x6E2DCE0 VA: 0x6E2DCE0
	private void LGDHHPIBIIL(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x6E2DE4C Offset: 0x6E2DE4C VA: 0x6E2DE4C
	public void OnKillCountChanged(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x6E2E0F8 Offset: 0x6E2E0F8 VA: 0x6E2E0F8
	private void ABCCOELOFKD(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x6E2E38C Offset: 0x6E2E38C VA: 0x6E2E38C
	public void OnPlayerTotalDamageChanged(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x6E2E4CC Offset: 0x6E2E4CC VA: 0x6E2E4CC
	public void OnPlayerDeadCountChanged(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x6E2A15C Offset: 0x6E2A15C VA: 0x6E2A15C
	public bool IsTeammate() { }

	// RVA: 0x6E29B44 Offset: 0x6E29B44 VA: 0x6E29B44
	public bool IsLocalTeam() { }

	// RVA: 0x6E2E60C Offset: 0x6E2E60C VA: 0x6E2E60C Slot: 72
	protected override void OnDead() { }

	// RVA: 0x6E2E670 Offset: 0x6E2E670 VA: 0x6E2E670 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x6E2E6D0 Offset: 0x6E2E6D0 VA: 0x6E2E6D0
	private void LJCJDDFLPCC(Vector3 DDJNJHKNOED, uint OPDKCEKJAFJ) { }

	// RVA: 0x6E2E7E0 Offset: 0x6E2E7E0 VA: 0x6E2E7E0
	public void SyncPlayerInfo(FEBHMPHKHPA HAGGEFBLJDE, uint FDDAMKLHCBD, uint INBDNEBEDBF) { }

	// RVA: 0x6E2EAAC Offset: 0x6E2EAAC VA: 0x6E2EAAC
	public void DoRevive(DDEDHDHDJHF EAGECFPGCCI) { }

	// RVA: 0x6E2D4A8 Offset: 0x6E2D4A8 VA: 0x6E2D4A8
	public bool CanCastSkill() { }

	// RVA: 0x6E2EBE0 Offset: 0x6E2EBE0 VA: 0x6E2EBE0
	public void OnTriggerShoot(bool JFAPAKFPEPP) { }

	// RVA: 0x6E2C7C4 Offset: 0x6E2C7C4 VA: 0x6E2C7C4
	private void NPMLCOGPMLO(bool JFAPAKFPEPP) { }

	// RVA: 0x6E2CAA0 Offset: 0x6E2CAA0 VA: 0x6E2CAA0
	private void HIMMIFKFDEO() { }

	// RVA: 0x6E2EC6C Offset: 0x6E2EC6C VA: 0x6E2EC6C
	public void DestroySelf() { }

	// RVA: 0x6E29C40 Offset: 0x6E29C40 VA: 0x6E29C40
	private void JNDBBAHBDNC(bool JMBIHKHIHFF) { }

	// RVA: 0x6E2EDB8 Offset: 0x6E2EDB8 VA: 0x6E2EDB8
	public void RushFollowBullet(VerticleBulletController FMBGDBFHJLO) { }

	// RVA: 0x6E2EE38 Offset: 0x6E2EE38 VA: 0x6E2EE38
	public void ChangeRole(int LCNAAMPGDGH, int GCLOLLKELPM) { }

	// RVA: 0x6E2CCF4 Offset: 0x6E2CCF4 VA: 0x6E2CCF4
	private void NAIKCBGDDLC(float JFNNEFJACOK) { }

	// RVA: 0x6E29A50 Offset: 0x6E29A50 VA: 0x6E29A50
	private void LFMMMGLLIFE(int PFLFKDEKGKC) { }

	// RVA: 0x6E2F154 Offset: 0x6E2F154 VA: 0x6E2F154
	public void .ctor() { }

	// RVA: 0x6E2F2A4 Offset: 0x6E2F2A4 VA: 0x6E2F2A4
	private static void .cctor() { }

	// RVA: 0x6E2F2F8 Offset: 0x6E2F2F8 VA: 0x6E2F2F8
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x6E2F300 Offset: 0x6E2F300 VA: 0x6E2F300
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x6E2F308 Offset: 0x6E2F308 VA: 0x6E2F308
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }

	// RVA: 0x6E2F310 Offset: 0x6E2F310 VA: 0x6E2F310
	public void <>iFixBaseProxy_OnUpdate(float P0, float P1) { }

	// RVA: 0x6E2F318 Offset: 0x6E2F318 VA: 0x6E2F318
	public void <>iFixBaseProxy_OnDead() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum HJAMPBFLFFP // TypeDefIndex: 37987
{

	// Fields
	public int value__; // 0x0
	public const VerticleViewPlayer.HJAMPBFLFFP Idle = 0;
	public const VerticleViewPlayer.HJAMPBFLFFP Walk = 1;
	public const VerticleViewPlayer.HJAMPBFLFFP Dash = 2;
	public const VerticleViewPlayer.HJAMPBFLFFP Dead = 3;
	public const VerticleViewPlayer.HJAMPBFLFFP Upper = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum LGLNPLDMMOD // TypeDefIndex: 37988
{

	// Fields
	public int value__; // 0x0
	public const VerticleViewPlayer.LGLNPLDMMOD Base = 0;
	public const VerticleViewPlayer.LGLNPLDMMOD Fire = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class FNIOKOCMLBN : ShadowStateBase // TypeDefIndex: 37989
{

	// Fields
	public Vector3 NKJJDGNCAMB; // 0x24
	public Vector3 ANAIGJIFOAK; // 0x30

	// Methods

	// RVA: 0x6E2F320 Offset: 0x6E2F320 VA: 0x6E2F320
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum DIIKNJJLLBL // TypeDefIndex: 37990
{

	// Fields
	public int value__; // 0x0
	public const VerticleViewPlayer.DIIKNJJLLBL None = 0;
	public const VerticleViewPlayer.DIIKNJJLLBL Normal = 1;
	public const VerticleViewPlayer.DIIKNJJLLBL Skill = 2;
	public const VerticleViewPlayer.DIIKNJJLLBL Sight = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class PKDGGFPAFCI : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 37991
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public VerticleViewPlayer GNOIJAKDDPN; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x6E2F328 Offset: 0x6E2F328 VA: 0x6E2F328
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x6E2F354 Offset: 0x6E2F354 VA: 0x6E2F354 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6E2F358 Offset: 0x6E2F358 VA: 0x6E2F358 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6E2F42C Offset: 0x6E2F42C VA: 0x6E2F42C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6E2F434 Offset: 0x6E2F434 VA: 0x6E2F434 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6E2F474 Offset: 0x6E2F474 VA: 0x6E2F474 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
