// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelBaseDrum : BaseAutoGenIDLevelObject // TypeDefIndex: 35376
{

	// Fields
	private OilDrums PBOACHKAIII; // 0x138
	protected BitArrayBoolean PIFFEEMFDCA; // 0x140
	protected uint NBNKKDDCBPG; // 0x148
	protected const uint PFCFNDANIHA = 1;
	protected const uint DCNMDOHCINP = 2;
	private VisualInstanceHolder IGPIHDFNLPM; // 0x150

	// Methods

	// RVA: 0x624FC44 Offset: 0x624FC44 VA: 0x624FC44 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x624FCD0 Offset: 0x624FCD0 VA: 0x624FCD0 Slot: 20
	protected override void OnStart() { }

	// RVA: 0x624FE38 Offset: 0x624FE38 VA: 0x624FE38 Slot: 90
	public virtual int GetMaxDurability() { }

	// RVA: 0x624FEEC Offset: 0x624FEEC VA: 0x624FEEC Slot: 91
	public virtual ResourceID GetModelResourceID() { }

	// RVA: 0x624FF98 Offset: 0x624FF98 VA: 0x624FF98 Slot: 92
	public virtual ResourceID GetDamagedEffect() { }

	// RVA: 0x6250044 Offset: 0x6250044 VA: 0x6250044 Slot: 93
	public virtual ResourceID GetExplodeEffect() { }

	// RVA: 0x62500F0 Offset: 0x62500F0 VA: 0x62500F0 Slot: 94
	public virtual ResourceID GetExplodeSound() { }

	// RVA: 0x625019C Offset: 0x625019C VA: 0x625019C Slot: 95
	public virtual LevelBaseDrum.NKGPBDAPCHL OilDrumType() { }

	// RVA: 0x62501F0 Offset: 0x62501F0 VA: 0x62501F0 Slot: 96
	public virtual float GetEffectTime() { }

	// RVA: 0x6250250 Offset: 0x6250250 VA: 0x6250250 Slot: 97
	public virtual float GetBrokenEffectDurationSecs() { }

	// RVA: 0x62502A8 Offset: 0x62502A8 VA: 0x62502A8 Slot: 98
	public virtual void OnDrumBroken(uint BFGCBBCJIKJ, uint KKFNFJJHPIB = 0) { }

	// RVA: 0x625039C Offset: 0x625039C VA: 0x625039C Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x62503FC Offset: 0x62503FC VA: 0x62503FC Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x6250948 Offset: 0x6250948 VA: 0x6250948
	public float GetRadius() { }

	// RVA: 0x6250A40 Offset: 0x6250A40 VA: 0x6250A40
	private void MHDGLMPGAOJ(float AFLOKFJINHC, float PJNPMDCNNCA) { }

	// RVA: 0x6250ABC Offset: 0x6250ABC VA: 0x6250ABC
	protected void OIHEACFFAKG() { }

	// RVA: 0x6250B8C Offset: 0x6250B8C VA: 0x6250B8C
	public float GetEffectScale() { }

	// RVA: 0x6250C84 Offset: 0x6250C84 VA: 0x6250C84
	public bool SetHP(int HJDJFBHCNLJ) { }

	// RVA: 0x6250ECC Offset: 0x6250ECC VA: 0x6250ECC Slot: 99
	protected virtual void HEDFOENLMIK(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x6250FD0 Offset: 0x6250FD0 VA: 0x6250FD0 Slot: 26
	public override void OnUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x62510EC Offset: 0x62510EC VA: 0x62510EC Slot: 31
	protected override void OnUpdateVisibleStateByStreamer(Vector3 KIEPMOAODDM, Vector3 OBGOPOJPNEJ) { }

	// RVA: 0x6250804 Offset: 0x6250804 VA: 0x6250804
	private void FKNINGFALLL() { }

	// RVA: 0x6251354 Offset: 0x6251354 VA: 0x6251354 Slot: 100
	public virtual void AttachDrumModel() { }

	// RVA: 0x625125C Offset: 0x625125C VA: 0x625125C
	private void KKOADGFHHPN() { }

	// RVA: 0x625168C Offset: 0x625168C VA: 0x625168C Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x6251708 Offset: 0x6251708 VA: 0x6251708
	public void OnModelAttached(GameObject APDNDLCPIGF) { }

	// RVA: 0x6251AA8 Offset: 0x6251AA8 VA: 0x6251AA8
	public void OnModelDetached() { }

	// RVA: 0x6251C68 Offset: 0x6251C68 VA: 0x6251C68
	public bool CanBeUsed() { }

	// RVA: 0x6251D84 Offset: 0x6251D84 VA: 0x6251D84 Slot: 72
	public override void DoAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x625205C Offset: 0x625205C VA: 0x625205C Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x62520EC Offset: 0x62520EC VA: 0x62520EC
	public uint GetLifeTimeMs() { }

	// RVA: 0x625214C Offset: 0x625214C VA: 0x625214C Slot: 101
	public virtual ResourceID GetVFXAutoExplodeResID() { }

	// RVA: 0x62521F8 Offset: 0x62521F8 VA: 0x62521F8 Slot: 102
	public virtual ResourceID GetVFXDyingResID() { }

	// RVA: 0x62522AC Offset: 0x62522AC VA: 0x62522AC Slot: 103
	public virtual float GetDyingTime() { }

	// RVA: 0x625230C Offset: 0x625230C VA: 0x625230C Slot: 104
	public virtual void OnBroken() { }

	// RVA: 0x6252368 Offset: 0x6252368 VA: 0x6252368
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x6252420 Offset: 0x6252420 VA: 0x6252420
	private void EEKOLBICNOJ(GameObject APDNDLCPIGF) { }

	// RVA: 0x6252424 Offset: 0x6252424 VA: 0x6252424
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x625242C Offset: 0x625242C VA: 0x625242C
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x6252434 Offset: 0x6252434 VA: 0x6252434
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x625243C Offset: 0x625243C VA: 0x625243C
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x6252444 Offset: 0x6252444 VA: 0x6252444
	public void <>iFixBaseProxy_OnUpdate(float P0, float P1) { }

	// RVA: 0x625244C Offset: 0x625244C VA: 0x625244C
	public void <>iFixBaseProxy_OnUpdateVisibleStateByStreamer(Vector3 P0, Vector3 P1) { }

	// RVA: 0x6252454 Offset: 0x6252454 VA: 0x6252454
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x625245C Offset: 0x625245C VA: 0x625245C
	public void <>iFixBaseProxy_DoAction(object[] P0) { }

	// RVA: 0x6252464 Offset: 0x6252464 VA: 0x6252464
	public string <>iFixBaseProxy_GetObjectTag() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum NKGPBDAPCHL // TypeDefIndex: 35375
{

	// Fields
	public int value__; // 0x0
	public const LevelBaseDrum.NKGPBDAPCHL None = 0;
	public const LevelBaseDrum.NKGPBDAPCHL OilDrum = 1;
	public const LevelBaseDrum.NKGPBDAPCHL SmokeDrum = 2;
	public const LevelBaseDrum.NKGPBDAPCHL EasterEggDrum = 3;
	public const LevelBaseDrum.NKGPBDAPCHL ShootingTargetDrum = 4;
	public const LevelBaseDrum.NKGPBDAPCHL FloatingLandColorDrum = 5;
	public const LevelBaseDrum.NKGPBDAPCHL CyberMushroom = 6;
}
