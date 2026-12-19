// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelMotionPlatform : LevelMovePlatform // TypeDefIndex: 35646
{

	// Fields
	[Header("Game Server Config")]
	public LevelMotionPlatform.OCKFAFLNFMB m_MotionType; // 0x174
	public Vector3 m_StartValue; // 0x178
	public Vector3 m_EndValue; // 0x184
	public float m_StartMoment; // 0x190
	public float m_MotionTime; // 0x194
	public float m_StayTime; // 0x198
	public bool m_IsReset; // 0x19C
	public float m_MotionX; // 0x1A0
	public float m_MotionY; // 0x1A4
	public float m_MotionZ; // 0x1A8
	public JLFHDGIBBBH m_MotionPlatformType; // 0x1AC
	protected bool DBBLBJHPPFG; // 0x1B0
	protected float OAGMBDDDMMO; // 0x1B4
	[Header("For MultiPlatform Control")]
	public bool DontNeedTick; // 0x1B8
	private Quaternion EENNOFPPBCF; // 0x1BC
	private bool FELJCLIPHBG; // 0x1CC
	protected LevelMotionPlatform.LCOFNGEEIGN FGBIKCMGDJC; // 0x1D0
	protected bool FMAOIJCBBLN; // 0x1D4
	private int MGOJEPCBKMA; // 0x1D8

	// Methods

	// RVA: 0x642C398 Offset: 0x642C398 VA: 0x642C398 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x642C420 Offset: 0x642C420 VA: 0x642C420
	public uint GetPlatformId() { }

	// RVA: 0x642C4D8 Offset: 0x642C4D8 VA: 0x642C4D8 Slot: 89
	protected virtual void Start() { }

	// RVA: 0x642C54C Offset: 0x642C54C VA: 0x642C54C Slot: 90
	protected virtual void OINLGGIEAJN() { }

	// RVA: 0x642C6CC Offset: 0x642C6CC VA: 0x642C6CC
	public void RegisterPlatformIfNeed() { }

	// RVA: 0x642C7E8 Offset: 0x642C7E8 VA: 0x642C7E8
	private void OnApplicationPause(bool JLDHKHLPBEH) { }

	// RVA: 0x642C8C0 Offset: 0x642C8C0 VA: 0x642C8C0
	public bool CheckServerTickInitState(float ENJPIBJAPML) { }

	// RVA: 0x642CA70 Offset: 0x642CA70 VA: 0x642CA70 Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x642D214 Offset: 0x642D214 VA: 0x642D214
	protected void BKCFINPBKNP() { }

	// RVA: 0x642CCD0 Offset: 0x642CCD0 VA: 0x642CCD0
	protected bool OIIDHLJDPHD(float ENJPIBJAPML, out Vector3 GPFHFJINCEC) { }

	// RVA: 0x642CFA4 Offset: 0x642CFA4 VA: 0x642CFA4
	protected void EGBHDINJCNJ(Vector3 GPFHFJINCEC) { }

	// RVA: 0x642D4A8 Offset: 0x642D4A8 VA: 0x642D4A8
	private void DDGLMPPFPMK() { }

	// RVA: 0x642D600 Offset: 0x642D600 VA: 0x642D600
	public void SetMotionData(LevelMotionPlatform.OCKFAFLNFMB IINIBDHMPJH, Vector3 NJDAPLGDOLM, Vector3 HJJBJPOANKJ, float PNBAADGGLFP) { }

	// RVA: 0x642D7A8 Offset: 0x642D7A8 VA: 0x642D7A8
	public void UpdateMotionValue() { }

	// RVA: 0x642D9F8 Offset: 0x642D9F8 VA: 0x642D9F8
	public void SyncPostionWithServer(Vector3 DDJNJHKNOED, uint HKFDKOHDDEG) { }

	// RVA: 0x642DC80 Offset: 0x642DC80 VA: 0x642DC80
	public void .ctor() { }

	// RVA: 0x642DD58 Offset: 0x642DD58 VA: 0x642DD58
	public string <>iFixBaseProxy_GetObjectTag() { }

	// RVA: 0x642DE68 Offset: 0x642DE68 VA: 0x642DE68
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected enum LCOFNGEEIGN // TypeDefIndex: 35644
{

	// Fields
	public int value__; // 0x0
	public const LevelMotionPlatform.LCOFNGEEIGN None = 0;
	public const LevelMotionPlatform.LCOFNGEEIGN Stable = 1;
	public const LevelMotionPlatform.LCOFNGEEIGN Moving = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum OCKFAFLNFMB // TypeDefIndex: 35645
{

	// Fields
	public int value__; // 0x0
	public const LevelMotionPlatform.OCKFAFLNFMB Position = 0;
	public const LevelMotionPlatform.OCKFAFLNFMB Rotation = 1;
	public const LevelMotionPlatform.OCKFAFLNFMB Scale = 2;
}
