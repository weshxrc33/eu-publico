// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelAirDropInteract : BaseLevelObject, IQuickChatLevelObject // TypeDefIndex: 35358
{

	// Fields
	public Collider m_InteractCollider; // 0x138
	public Color[] ActivatedStateColorArray; // 0x140
	public Color[] CapturedStateColorArray; // 0x148
	protected BAKGALPKGJK PGEDGJKIKCH; // 0x150
	protected int PPIHKKKMDNB; // 0x158
	protected byte COHJJLJBGGO; // 0x15C
	protected InteractiveState FGBIKCMGDJC; // 0x160
	protected int NECBNJAJBEE; // 0x164
	public float m_BaseRaduis; // 0x168
	protected float GJPMLAJFKBF; // 0x16C
	protected OMDOLGHHCIC DBAJKPFAMKG; // 0x170
	protected bool AFCOPGOMFJO; // 0x178
	protected int DLGPCDLKKHC; // 0x17C
	private LevelAirdrop DHGFLGLEPMD; // 0x180
	private GameObject IDBPKBPKNNA; // 0x188
	private GameObject FCGPHKPPIAP; // 0x190
	private Vector3 FFBFIOOMPNC; // 0x198
	private Quaternion AEGBNCMLLOK; // 0x1A4
	private VisualInstanceHolder DFMNOLPCNMD; // 0x1B8
	protected GameObject FDOIBKOEPIF; // 0x1C0
	protected Color OIBMFHOJFFE; // 0x1C8
	private uint KPMHJLMGJKK; // 0x1D8
	protected bool ODJHEFBJHKM; // 0x1DC
	private ResourceID MACNOMHJGPB; // 0x1E0
	private bool HAMBHKONEEE; // 0x1E4
	protected bool FOEDFJBGIJF; // 0x1E5
	protected bool MPHFPJLDOIE; // 0x1E6
	protected bool BKPBPFHAIKI; // 0x1E7
	private bool OKNPJLFOEBF; // 0x1E8
	private int MLIDMLOOGCH; // 0x1EC
	protected bool JBGDPJLEJLC; // 0x1F0
	protected ResourceID BOPJBHAFCOC; // 0x1F4
	protected AFFIKOCHALO JOOPIKJHPGM; // 0x1F8
	protected AFFIKOCHALO KPMMFDMCGNM; // 0x1FC
	private ResourceID APLDDPBKKMO; // 0x200
	private bool JAENIMFJHDM; // 0x204
	private bool NDNEEDPBIFM; // 0x205

	// Properties
	protected virtual ResourceID EEBHDNEPPIA { get; }
	protected virtual ResourceID APPNDKKNLKK { get; }

	// Methods

	// RVA: 0x6230EC8 Offset: 0x6230EC8 VA: 0x6230EC8 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x6230F50 Offset: 0x6230F50 VA: 0x6230F50 Slot: 90
	public virtual bool PrepareForDestroy(AFFIKOCHALO HKFDKOHDDEG, uint MKMFPEHLKJD, bool KALCNPANNGM) { }

	// RVA: 0x6230FD4 Offset: 0x6230FD4 VA: 0x6230FD4 Slot: 91
	public virtual bool NeedHighLight() { }

	// RVA: 0x6231030 Offset: 0x6231030 VA: 0x6231030 Slot: 92
	public virtual void OnCreate(uint BKGJFNMBHMO, AFFIKOCHALO HKFDKOHDDEG, ResourceID NDPOFCCOCIO, bool PIBKFGCEJGK, List<LevelAirDropInteract.NMDKEDMIHAJ> LPBCOFJFKPB) { }

	// RVA: 0x62310D4 Offset: 0x62310D4 VA: 0x62310D4 Slot: 93
	public virtual void SetReward(float FKAMCAHMBAK, uint HICLKEIBEEG, uint IDPIKCILNNH) { }

	// RVA: 0x6231158 Offset: 0x6231158 VA: 0x6231158 Slot: 94
	public virtual void SetPreviewItems(List<uint> DIEMIGBAHGD) { }

	// RVA: 0x62311B4 Offset: 0x62311B4 VA: 0x62311B4
	protected void NEBNCFLKELM(bool EFOAPKBHKGO, uint LMNKMMFJEMN, Vector3 DDJNJHKNOED, uint BLOOEADHOIA, uint MKMFPEHLKJD = 0) { }

	// RVA: 0x6231608 Offset: 0x6231608 VA: 0x6231608 Slot: 95
	protected virtual int MOLKMOCLMKK() { }

	// RVA: 0x6231660 Offset: 0x6231660 VA: 0x6231660 Slot: 96
	public virtual GKECLCBKHEJ GetAirdropInteractType() { }

	// RVA: 0x62316B4 Offset: 0x62316B4 VA: 0x62316B4 Slot: 20
	protected override void OnStart() { }

	// RVA: 0x623193C Offset: 0x623193C VA: 0x623193C
	private void OACJJNCEFAN(ObserverSwitchContext HKMMKMOFEBN) { }

	// RVA: 0x6231B78 Offset: 0x6231B78 VA: 0x6231B78
	private void JDPBPBDMNOM(UiSpectatorSelfAndTeammateInfoToggleContext HKMMKMOFEBN) { }

	// RVA: 0x6231C9C Offset: 0x6231C9C VA: 0x6231C9C
	private void BPEFCLPKEBL(PlayerGetOnVehicleContext HKMMKMOFEBN) { }

	// RVA: 0x6232030 Offset: 0x6232030 VA: 0x6232030 Slot: 97
	protected virtual void GFLNMPMOFKB() { }

	// RVA: 0x6232108 Offset: 0x6232108 VA: 0x6232108 Slot: 98
	protected virtual void KFFCBLDJNDN(Vector3 DLIMBEGFDEC) { }

	// RVA: 0x6232224 Offset: 0x6232224 VA: 0x6232224 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x6232284 Offset: 0x6232284 VA: 0x6232284 Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x62326B8 Offset: 0x62326B8 VA: 0x62326B8 Slot: 99
	protected virtual void KGJLOKKKJCL(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x6232730 Offset: 0x6232730 VA: 0x6232730 Slot: 100
	protected virtual void POOOHGJCADC(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x62327A8 Offset: 0x62327A8 VA: 0x62327A8 Slot: 101
	protected virtual void PBAOCPFCCIC(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x62329E4 Offset: 0x62329E4 VA: 0x62329E4 Slot: 102
	protected virtual void AKOLCICMECC(int AFLOKFJINHC, int PJNPMDCNNCA) { }

	// RVA: 0x6232E4C Offset: 0x6232E4C VA: 0x6232E4C Slot: 89
	public bool IsInChargeTrigger() { }

	// RVA: 0x6232EA4 Offset: 0x6232EA4 VA: 0x6232EA4 Slot: 103
	protected virtual void BJHCIAPGDHO(ulong AFLOKFJINHC, ulong PJNPMDCNNCA) { }

	// RVA: 0x6233378 Offset: 0x6233378 VA: 0x6233378
	public void OnTriggerEnter(Collider IOKLCGOOKLO) { }

	// RVA: 0x62337A8 Offset: 0x62337A8 VA: 0x62337A8
	public void OnTriggerExit(Collider IOKLCGOOKLO) { }

	// RVA: 0x62334E0 Offset: 0x62334E0 VA: 0x62334E0
	protected void HDNFJIGJOHB() { }

	// RVA: 0x6231DA0 Offset: 0x6231DA0 VA: 0x6231DA0
	protected void EGADFLFHDEF() { }

	// RVA: 0x6232B5C Offset: 0x6232B5C VA: 0x6232B5C
	private void DMDBJLPOILJ(bool GCDNEOOIDCF) { }

	// RVA: 0x62338D4 Offset: 0x62338D4 VA: 0x62338D4 Slot: 104
	protected virtual bool PEKONFPGKKB() { }

	// RVA: 0x6233934 Offset: 0x6233934 VA: 0x6233934 Slot: 105
	protected virtual void JJHNNMGMHMF() { }

	// RVA: 0x6233988 Offset: 0x6233988 VA: 0x6233988 Slot: 106
	protected virtual void ENNOLOOPGCH(bool ALCCCCCLBBH) { }

	// RVA: 0x62339E4 Offset: 0x62339E4 VA: 0x62339E4 Slot: 107
	protected virtual void LNDCHBIGLGH(bool JMBIHKHIHFF) { }

	// RVA: 0x6232954 Offset: 0x6232954 VA: 0x6232954
	protected void IJEELMBIICO() { }

	// RVA: 0x6233AF0 Offset: 0x6233AF0 VA: 0x6233AF0 Slot: 108
	protected virtual void JFINDBBGHED(Color[] GDIILIALDNG) { }

	// RVA: 0x6233B54 Offset: 0x6233B54 VA: 0x6233B54 Slot: 109
	protected virtual void HCHPBLPFCLJ(bool LIIHPBBGPAI) { }

	// RVA: 0x6233BB8 Offset: 0x6233BB8 VA: 0x6233BB8 Slot: 110
	public virtual void EnterSync(uint BLOOEADHOIA, uint MKLJJAOKCBD, uint LMDAEPKCBON, byte MFKILFGBFJE) { }

	// RVA: 0x62342E4 Offset: 0x62342E4 VA: 0x62342E4 Slot: 111
	public virtual void StayUnlockState() { }

	// RVA: 0x623435C Offset: 0x623435C VA: 0x623435C Slot: 112
	protected virtual void KBLMJFKDFMH(bool AGMAMEJNNGP, int DECOKBNCJHB) { }

	// RVA: 0x62343D4 Offset: 0x62343D4 VA: 0x62343D4 Slot: 113
	protected virtual void LOBGFOAJENG(int DECOKBNCJHB) { }

	// RVA: 0x6234438 Offset: 0x6234438 VA: 0x6234438 Slot: 114
	protected virtual float ADGBBLPIBFG() { }

	// RVA: 0x6234498 Offset: 0x6234498 VA: 0x6234498 Slot: 115
	protected virtual ResourceID POKOGICEODK() { }

	// RVA: 0x6234554 Offset: 0x6234554 VA: 0x6234554 Slot: 116
	protected virtual ResourceID DKBJJFPOGAF() { }

	// RVA: 0x6234610 Offset: 0x6234610 VA: 0x6234610
	protected void GCNKBLHNDPD() { }

	// RVA: 0x6234A28 Offset: 0x6234A28 VA: 0x6234A28
	private void NHAOOLLHOED(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }

	// RVA: 0x6234E2C Offset: 0x6234E2C VA: 0x6234E2C
	private void NOFFCBKOMMM(GameObject APDNDLCPIGF) { }

	// RVA: 0x62351B4 Offset: 0x62351B4 VA: 0x62351B4
	private void DDDABHKIMLF() { }

	// RVA: 0x6235338 Offset: 0x6235338 VA: 0x6235338 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x62353B8 Offset: 0x62353B8 VA: 0x62353B8 Slot: 32
	public override void RecycleForInGameReload() { }

	// RVA: 0x6233C90 Offset: 0x6233C90 VA: 0x6233C90
	protected void FOFHPHNNEOP(uint BLOOEADHOIA, uint MKLJJAOKCBD, uint LMDAEPKCBON) { }

	// RVA: 0x6235484 Offset: 0x6235484 VA: 0x6235484
	public void ShowAirDropWeaponLevelBoxVFX(bool HDBHFAHNBED, bool LOELHEIKAOA, Vector3 HHFFAAOGFMO, Vector3 MIKKIMGJLHB) { }

	// RVA: 0x6235730 Offset: 0x6235730 VA: 0x6235730
	public void RecyleAirDropWeaponLevelBoxVFX() { }

	// RVA: 0x62359F4 Offset: 0x62359F4 VA: 0x62359F4
	private void JECPDHJPKKJ(GameObject APDNDLCPIGF) { }

	// RVA: 0x6235D9C Offset: 0x6235D9C VA: 0x6235D9C Slot: 117
	protected virtual ResourceID FJKFGDBADAJ(ResourceID CNKIEILPEKP, uint KMAOAHIPHJO, out bool COEDNPOJABA) { }

	// RVA: 0x6235E1C Offset: 0x6235E1C VA: 0x6235E1C
	private void BHNHOGKHFAH(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }

	// RVA: 0x62361E0 Offset: 0x62361E0 VA: 0x62361E0
	private void JIMDLAHMAFG(GameObject APDNDLCPIGF) { }

	// RVA: 0x62364F8 Offset: 0x62364F8 VA: 0x62364F8 Slot: 118
	protected virtual Vector3 KCPFGCLCIKA() { }

	// RVA: 0x623657C Offset: 0x623657C VA: 0x623657C Slot: 119
	protected virtual void FCBDEFPIKHF(Vector3 NAMFLEDCGNB) { }

	// RVA: 0x62366A4 Offset: 0x62366A4 VA: 0x62366A4 Slot: 120
	public virtual void PlayCloseEffect(AFFIKOCHALO HKFDKOHDDEG) { }

	// RVA: 0x6236700 Offset: 0x6236700 VA: 0x6236700
	protected void DKDGCFAGOND() { }

	// RVA: 0x62369BC Offset: 0x62369BC VA: 0x62369BC Slot: 26
	public override void OnUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6236B44 Offset: 0x6236B44 VA: 0x6236B44 Slot: 121
	protected virtual bool BAMGKLOHNML() { }

	// RVA: 0x6236CD0 Offset: 0x6236CD0 VA: 0x6236CD0 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x623722C Offset: 0x623722C VA: 0x623722C Slot: 18
	public override bool Recycle() { }

	// RVA: 0x6237298 Offset: 0x6237298 VA: 0x6237298 Slot: 122
	public virtual void DoDestroy() { }

	// RVA: 0x623708C Offset: 0x623708C VA: 0x623708C
	protected void FIHBIPKCNPN() { }

	// RVA: 0x6237350 Offset: 0x6237350 VA: 0x6237350
	private bool BDDDHINNOCA(ulong GFDALNLILNH) { }

	// RVA: 0x6231A60 Offset: 0x6231A60 VA: 0x6231A60
	private void BPMAMNAKECI(ulong GFDALNLILNH) { }

	// RVA: 0x6237650 Offset: 0x6237650 VA: 0x6237650
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x6237710 Offset: 0x6237710 VA: 0x6237710
	private void GFDKPIHCCDJ() { }

	// RVA: 0x6237714 Offset: 0x6237714 VA: 0x6237714
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x623771C Offset: 0x623771C VA: 0x623771C
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x6237724 Offset: 0x6237724 VA: 0x6237724
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x623772C Offset: 0x623772C VA: 0x623772C
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x6237734 Offset: 0x6237734 VA: 0x6237734
	public void <>iFixBaseProxy_RecycleForInGameReload() { }

	// RVA: 0x623773C Offset: 0x623773C VA: 0x623773C
	public void <>iFixBaseProxy_OnUpdate(float P0, float P1) { }

	// RVA: 0x6237744 Offset: 0x6237744 VA: 0x6237744
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x623774C Offset: 0x623774C VA: 0x623774C
	public bool <>iFixBaseProxy_Recycle() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NMDKEDMIHAJ // TypeDefIndex: 35357
{

	// Fields
	public Vector3 NEEIDDCNLGH; // 0x10
	public Quaternion DDOPFKAEFMO; // 0x1C
	public Vector3 FIABPJAKAGM; // 0x2C

	// Methods

	// RVA: 0x6237754 Offset: 0x6237754 VA: 0x6237754
	public void .ctor() { }
}
