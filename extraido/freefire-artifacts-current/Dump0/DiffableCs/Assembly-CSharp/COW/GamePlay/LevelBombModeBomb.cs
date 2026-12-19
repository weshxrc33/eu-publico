// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelBombModeBomb : BaseLevelObject // TypeDefIndex: 35388
{

	// Fields
	private Color NBJGFKACAAM; // 0x138
	public GameObject BoomVFX; // 0x148
	public GameObject AlarmVFX; // 0x150
	public MeshRenderer AlarmRenderer; // 0x158
	public TweenProperty AlarmTween; // 0x160
	private Material DIAIKONFADB; // 0x168
	[HideInInspector]
	public int BombZoneIndex; // 0x170
	public float m_CountdownSecond; // 0x174
	private GameObject HCIBGLJCMBP; // 0x178
	private uint PMFCNOPFHAC; // 0x180
	private const float OFOCKBOGOJP = 0.8;
	private const float OFLHFJDOPII = 0.9;
	private const float CHGLMIDGHLM = 0.3;
	private float FKMNAOEIIMB; // 0x184
	private float ONJECCIBINB; // 0x188
	private bool DBKIJDHFIKN; // 0x18C
	private GameObject LOFGCNBFIEL; // 0x190
	private ACPGEAIIJJM AIAAHBNLHCK; // 0x198
	private float LGAKBDOJDGF; // 0x1A0
	private float IPGFLEDBKDM; // 0x1A4
	private bool GKACEOPMLHK; // 0x1A8
	private AudioResource JDPAMFCMELH; // 0x1B0
	private AudioResource CAMKECMIGGO; // 0x1B8
	private OMDOLGHHCIC DBAJKPFAMKG; // 0x1C0

	// Methods

	// RVA: 0x6258B78 Offset: 0x6258B78 VA: 0x6258B78 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x6258C00 Offset: 0x6258C00 VA: 0x6258C00 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x6258D6C Offset: 0x6258D6C VA: 0x6258D6C Slot: 72
	public override void DoAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x6258F3C Offset: 0x6258F3C VA: 0x6258F3C Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x6259080 Offset: 0x6259080 VA: 0x6259080 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x6259188 Offset: 0x6259188 VA: 0x6259188 Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x6259BD4 Offset: 0x6259BD4 VA: 0x6259BD4
	public void ClearSound() { }

	// RVA: 0x6258FB0 Offset: 0x6258FB0 VA: 0x6258FB0
	private void BJOMOBLNHEN() { }

	// RVA: 0x6259D08 Offset: 0x6259D08 VA: 0x6259D08 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x62595F4 Offset: 0x62595F4 VA: 0x62595F4
	public void PlayBoomVFX(bool AGMAMEJNNGP) { }

	// RVA: 0x6259D88 Offset: 0x6259D88 VA: 0x6259D88
	private void EKNKMPNCJOG(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }

	// RVA: 0x625A0F8 Offset: 0x625A0F8 VA: 0x625A0F8
	private void IKKPLAOJMME(GameObject APDNDLCPIGF) { }

	// RVA: 0x62598D0 Offset: 0x62598D0 VA: 0x62598D0
	private void CBIMOMAGICA() { }

	// RVA: 0x625A414 Offset: 0x625A414 VA: 0x625A414
	public void PlayBombSoundEffect(float JOKLEHAADEA) { }

	// RVA: 0x625A490 Offset: 0x625A490 VA: 0x625A490
	private void Update() { }

	// RVA: 0x625A9D4 Offset: 0x625A9D4 VA: 0x625A9D4
	public void SetAlarmColor(int OCIFLEKKKKM) { }

	// RVA: 0x625A640 Offset: 0x625A640 VA: 0x625A640
	public void SetAlarmDuration(float HJBOJPKAGEA) { }

	// RVA: 0x625A8A8 Offset: 0x625A8A8 VA: 0x625A8A8
	public void SetAlarmTexOffset(float MNNPINKBAKL) { }

	// RVA: 0x625AAC4 Offset: 0x625AAC4 VA: 0x625AAC4
	public void UpdateAlarmRemoveing(bool PAIGMIHDKDF, float EICPFPKLMNN) { }

	// RVA: 0x625AB78 Offset: 0x625AB78 VA: 0x625AB78 Slot: 32
	public override void RecycleForInGameReload() { }

	// RVA: 0x625AC80 Offset: 0x625AC80 VA: 0x625AC80
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x625AD20 Offset: 0x625AD20 VA: 0x625AD20
	private void PGHLIGBAEAD() { }

	// RVA: 0x625AE1C Offset: 0x625AE1C VA: 0x625AE1C
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x625AE24 Offset: 0x625AE24 VA: 0x625AE24
	public void <>iFixBaseProxy_DoAction(object[] P0) { }

	// RVA: 0x625AE2C Offset: 0x625AE2C VA: 0x625AE2C
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x625AE34 Offset: 0x625AE34 VA: 0x625AE34
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x625AE3C Offset: 0x625AE3C VA: 0x625AE3C
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x625AE44 Offset: 0x625AE44 VA: 0x625AE44
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x625AE4C Offset: 0x625AE4C VA: 0x625AE4C
	public void <>iFixBaseProxy_RecycleForInGameReload() { }
}
