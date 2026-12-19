// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelCannon : BaseLevelObject // TypeDefIndex: 35406
{

	// Fields
	private HMGPJFPFGNN JDDGEGLJPPD; // 0x138
	public uint CannonID; // 0x150
	public Transform PivotTransform; // 0x158
	public Transform InCannonPosition; // 0x160
	public Transform OutCannonPosition; // 0x168
	[HideInInspector]
	public Vector3 originalForward; // 0x170
	public Transform HorizontalRotRoot; // 0x180
	public Transform VerticalRotRoot; // 0x188
	public Transform CannonRoot; // 0x190
	private Collider HKBIKDJLIND; // 0x198
	private GameObject MBBMLBGJOLP; // 0x1A0
	private GameObject HPDNHPACMGM; // 0x1A8
	private GameObject NANDDMNNIMF; // 0x1B0
	private GameObject DMLFADDGEKH; // 0x1B8
	private bool MJJJPKAPMBA; // 0x1C0
	private float HKOHHELNJOH; // 0x1C4
	private float FOHNCLOJIJM; // 0x1C8
	private bool MOBKHKJPBPB; // 0x1CC
	private uint MEBHJBJIPHP; // 0x1D0
	private PDKBOMMGINL CPCMHOOEHPD; // 0x1D8
	public Quaternion OriginLocalRotation; // 0x1E0
	public uint BindVehicleId; // 0x1F0
	public string SpecialModelName; // 0x1F8
	public Quaternion CachedAimRotation; // 0x200
	private JNHPMNJDKEN BDBEJJJOEOO; // 0x210
	[Header("AimAssist")]
	public float MinViewAngle; // 0x218
	public float MaxViewAngle; // 0x21C
	public float ViewDistance; // 0x220
	public AnimationCurve AnimCurve; // 0x228
	[Header("RunTime")]
	public float AngleReal; // 0x230
	public float DistReal; // 0x234
	public float ViewAngle; // 0x238
	protected uint AILBGIAMODD; // 0x23C
	private LevelCannon.JLHDFBKEBBC IDAGHNBHDMD; // 0x240
	private Vector3 JHLAIIPMKBG; // 0x248
	private Quaternion CFGEHHOLBGP; // 0x254
	public float RotHorizontalRangeMinAngle; // 0x264
	public float RotHorizontalRangeMaxAngle; // 0x268
	public float OriginalForwardAngle; // 0x26C
	public Transform CachedEnemy; // 0x270

	// Properties
	public Vector3 HLEBCAHAPKO { get; set; }
	public Quaternion ALKNLENLMEO { get; set; }

	// Methods

	// RVA: 0x62671A0 Offset: 0x62671A0 VA: 0x62671A0
	public HMGPJFPFGNN PIDInCannon() { }

	// RVA: 0x6267218 Offset: 0x6267218 VA: 0x6267218
	public Vector3 get_AbsoluteForward() { }

	// RVA: 0x626727C Offset: 0x626727C VA: 0x626727C
	public void set_AbsoluteForward(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x626753C Offset: 0x626753C VA: 0x626753C
	public Quaternion get_AbsoluteRotation() { }

	// RVA: 0x62675AC Offset: 0x62675AC VA: 0x62675AC
	public void set_AbsoluteRotation(Quaternion JMBIHKHIHFF) { }

	// RVA: 0x6267380 Offset: 0x6267380 VA: 0x6267380
	public void UpdateCannonAllPartsRotation() { }

	// RVA: 0x6267AAC Offset: 0x6267AAC VA: 0x6267AAC Slot: 20
	protected override void OnStart() { }

	// RVA: 0x6267F94 Offset: 0x6267F94 VA: 0x6267F94
	private void GKLAFOJAACK() { }

	// RVA: 0x62682A8 Offset: 0x62682A8 VA: 0x62682A8
	public uint GetAmmoID() { }

	// RVA: 0x6268318 Offset: 0x6268318 VA: 0x6268318 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x6267DB4 Offset: 0x6267DB4 VA: 0x6267DB4
	public void CalculateHorizontalRotationRange() { }

	// RVA: 0x6268528 Offset: 0x6268528 VA: 0x6268528
	public void PushSyncState(Quaternion HFJDFOGGNOL, uint OPDKCEKJAFJ) { }

	// RVA: 0x626864C Offset: 0x626864C VA: 0x626864C Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6268934 Offset: 0x6268934 VA: 0x6268934 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x62689BC Offset: 0x62689BC VA: 0x62689BC Slot: 72
	public override void DoAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x6268DD8 Offset: 0x6268DD8 VA: 0x6268DD8
	private bool LNHCOJBHEOD(Player GMDLNNBJEIN) { }

	// RVA: 0x6268F44 Offset: 0x6268F44 VA: 0x6268F44
	internal void PFKAINIAHJI(Player DKJHHNCOGOJ, uint ADMNDAPJDJN, byte CCFELNPKLMG) { }

	// RVA: 0x62697FC Offset: 0x62697FC VA: 0x62697FC
	public void GetInOrOut(HMGPJFPFGNN BGOHGFAJAKG, bool BEPAOMHJAPD) { }

	// RVA: 0x62699F4 Offset: 0x62699F4 VA: 0x62699F4
	public void OnPlayerDeadInCannon() { }

	// RVA: 0x6269148 Offset: 0x6269148 VA: 0x6269148
	private void OEMLEBOOCEO(Player GMDLNNBJEIN, bool BEPAOMHJAPD) { }

	// RVA: 0x6269C6C Offset: 0x6269C6C VA: 0x6269C6C
	private void KPBPCKOJBCN() { }

	// RVA: 0x6269E94 Offset: 0x6269E94 VA: 0x6269E94 Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x626A7F0 Offset: 0x626A7F0 VA: 0x626A7F0
	public void OnCannonFire() { }

	// RVA: 0x626B624 Offset: 0x626B624 VA: 0x626B624
	private void DBJAIPHLGDO() { }

	// RVA: 0x6267788 Offset: 0x6267788 VA: 0x6267788
	private void KNJGJMEEIGP() { }

	// RVA: 0x626799C Offset: 0x626799C VA: 0x626799C
	private void BIJFKCCHEBA() { }

	// RVA: 0x6269B50 Offset: 0x6269B50 VA: 0x6269B50
	private void OOEKGKEAFCO() { }

	// RVA: 0x626B870 Offset: 0x626B870 VA: 0x626B870 Slot: 82
	protected override void JJLPGKAAMEI() { }

	// RVA: 0x626B8DC Offset: 0x626B8DC VA: 0x626B8DC Slot: 81
	protected override void OnModelShowed() { }

	// RVA: 0x626BD44 Offset: 0x626BD44 VA: 0x626BD44 Slot: 31
	protected override void OnUpdateVisibleStateByStreamer(Vector3 KIEPMOAODDM, Vector3 OBGOPOJPNEJ) { }

	// RVA: 0x626BEDC Offset: 0x626BEDC VA: 0x626BEDC Slot: 85
	protected override void AGEONHFILAB(bool GPIGNFPBCEJ) { }

	// RVA: 0x626B948 Offset: 0x626B948 VA: 0x626B948
	private void ALDLJNDJAEH() { }

	// RVA: 0x6268384 Offset: 0x6268384 VA: 0x6268384
	private void NCJJEKKHAJK() { }

	// RVA: 0x626BF74 Offset: 0x626BF74 VA: 0x626BF74
	private void NFOEJOJGFPC(uint EIECGJDANGA, bool OMONHFKDODH, Object NMIDIEOBGPJ) { }

	// RVA: 0x626C2F0 Offset: 0x626C2F0 VA: 0x626C2F0
	private void JEJIPAGECLI(uint EIECGJDANGA, bool OMONHFKDODH, Object NMIDIEOBGPJ) { }

	// RVA: 0x626C104 Offset: 0x626C104 VA: 0x626C104
	private void LEPMHMECBFK(GameObject APLOHOJKLAG) { }

	// RVA: 0x626B6E0 Offset: 0x626B6E0 VA: 0x626B6E0
	private void HKGIKGPDMGA(ResourceID IJNPKCNDFGJ, GameObject APLOHOJKLAG) { }

	// RVA: 0x626AD28 Offset: 0x626AD28 VA: 0x626AD28
	private void NBDBJJOOHNI(INLOKDLLJIC BHALEMFNGJN, Vector3 BOHHPCALIDA) { }

	// RVA: 0x626B010 Offset: 0x626B010 VA: 0x626B010
	private void DCOFBOKEJNG(INLOKDLLJIC GEFKGBJLPGM, Vector3 BOHHPCALIDA) { }

	// RVA: 0x626C524 Offset: 0x626C524 VA: 0x626C524 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x626C584 Offset: 0x626C584 VA: 0x626C584 Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x626ABB4 Offset: 0x626ABB4 VA: 0x626ABB4
	public int GetCurrentHeat() { }

	// RVA: 0x626ACC8 Offset: 0x626ACC8 VA: 0x626ACC8
	public bool GetFireState() { }

	// RVA: 0x626C764 Offset: 0x626C764 VA: 0x626C764
	public PDKBOMMGINL GetData() { }

	// RVA: 0x626C7C4 Offset: 0x626C7C4 VA: 0x626C7C4
	public int GetShotCount() { }

	// RVA: 0x626C868 Offset: 0x626C868 VA: 0x626C868
	public int GetTotalShotCount() { }

	// RVA: 0x626C8F4 Offset: 0x626C8F4 VA: 0x626C8F4
	public void SetVehicleData(uint NDMNKAKMHME, uint GNINLOKHAKE, uint BOCEFHPACFC) { }

	// RVA: 0x626CC28 Offset: 0x626CC28 VA: 0x626CC28
	public Transform GetEnemyVehicle(Camera EJEOIJHHHGE) { }

	// RVA: 0x626CF64 Offset: 0x626CF64 VA: 0x626CF64
	private bool IGEBHPICFCG(Transform APLOHOJKLAG, Camera EJEOIJHHHGE) { }

	// RVA: 0x626D424 Offset: 0x626D424 VA: 0x626D424
	private void FIFMICLOIGG(float AFLOKFJINHC, float PJNPMDCNNCA) { }

	// RVA: 0x626D4A0 Offset: 0x626D4A0 VA: 0x626D4A0 Slot: 32
	public override void RecycleForInGameReload() { }

	// RVA: 0x626D5A8 Offset: 0x626D5A8 VA: 0x626D5A8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x626D6FC Offset: 0x626D6FC VA: 0x626D6FC
	private bool NNIKANKPCLL(CSVBaseData ELODGGGIDLK) { }

	// RVA: 0x626D790 Offset: 0x626D790 VA: 0x626D790
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x626D798 Offset: 0x626D798 VA: 0x626D798
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x626D7A0 Offset: 0x626D7A0 VA: 0x626D7A0
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }

	// RVA: 0x626D7A8 Offset: 0x626D7A8 VA: 0x626D7A8
	public void <>iFixBaseProxy_DoAction(object[] P0) { }

	// RVA: 0x626D7B0 Offset: 0x626D7B0 VA: 0x626D7B0
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x626D7B8 Offset: 0x626D7B8 VA: 0x626D7B8
	public void <>iFixBaseProxy_JJLPGKAAMEI() { }

	// RVA: 0x626D7C0 Offset: 0x626D7C0 VA: 0x626D7C0
	public void <>iFixBaseProxy_OnModelShowed() { }

	// RVA: 0x626D7C8 Offset: 0x626D7C8 VA: 0x626D7C8
	public void <>iFixBaseProxy_OnUpdateVisibleStateByStreamer(Vector3 P0, Vector3 P1) { }

	// RVA: 0x626D7D0 Offset: 0x626D7D0 VA: 0x626D7D0
	public void <>iFixBaseProxy_AGEONHFILAB(bool P0) { }

	// RVA: 0x626D7D8 Offset: 0x626D7D8 VA: 0x626D7D8
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x626D7E0 Offset: 0x626D7E0 VA: 0x626D7E0
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x626D7E8 Offset: 0x626D7E8 VA: 0x626D7E8
	public void <>iFixBaseProxy_RecycleForInGameReload() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class JLHDFBKEBBC : ShadowStateBase // TypeDefIndex: 35404
{

	// Fields
	public Quaternion NAOHCOCPGBI; // 0x24
	public Quaternion EENNOFPPBCF; // 0x34

	// Methods

	// RVA: 0x626D6F4 Offset: 0x626D6F4 VA: 0x626D6F4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum KCLPCJEMLLE // TypeDefIndex: 35405
{

	// Fields
	public int value__; // 0x0
	public const LevelCannon.KCLPCJEMLLE SYNC = 0;
	public const LevelCannon.KCLPCJEMLLE SYNCLIST = 1;
	public const LevelCannon.KCLPCJEMLLE GET_IN = 2;
	public const LevelCannon.KCLPCJEMLLE GET_OUT = 3;
	public const LevelCannon.KCLPCJEMLLE FIRE = 4;
}
