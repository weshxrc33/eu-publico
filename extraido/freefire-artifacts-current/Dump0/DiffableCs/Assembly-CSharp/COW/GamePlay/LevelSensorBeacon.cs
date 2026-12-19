// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelSensorBeacon : BaseLevelObject // TypeDefIndex: 35840
{

	// Fields
	public Transform ColRoot; // 0x138
	private GameObject PJGADIODANL; // 0x140
	private SensorBeaconModel BACAOLJPCMO; // 0x148
	private Vector3 JNHBGOJJGOM; // 0x150
	private float GMLFFILKDAP; // 0x15C
	public static float LastHintShowTime; // 0x0
	private HashSet<HMGPJFPFGNN> BNDMPNFFIFJ; // 0x160
	private bool GDPJIPDODFI; // 0x168
	private uint IOIAKGJODDG; // 0x16C
	private bool HKMCHKLMBPG; // 0x170

	// Methods

	// RVA: 0x6558590 Offset: 0x6558590 VA: 0x6558590 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x6558618 Offset: 0x6558618 VA: 0x6558618 Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x655883C Offset: 0x655883C VA: 0x655883C Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x655889C Offset: 0x655889C VA: 0x655889C Slot: 81
	protected override void OnModelShowed() { }

	// RVA: 0x6558C40 Offset: 0x6558C40 VA: 0x6558C40
	private void KGJLOKKKJCL(uint EPFIBCFCEIM, uint MIGJDKNOKIF) { }

	// RVA: 0x6558D4C Offset: 0x6558D4C VA: 0x6558D4C
	private void NHJFEGPEJHF(bool EPFIBCFCEIM, bool MIGJDKNOKIF) { }

	// RVA: 0x6558A18 Offset: 0x6558A18 VA: 0x6558A18
	public uint GetState() { }

	// RVA: 0x6558E58 Offset: 0x6558E58 VA: 0x6558E58 Slot: 26
	public override void OnUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6558EE8 Offset: 0x6558EE8 VA: 0x6558EE8
	private void IJNJKECLAPL() { }

	// RVA: 0x6558B2C Offset: 0x6558B2C VA: 0x6558B2C
	public bool IsXRayOn() { }

	// RVA: 0x655940C Offset: 0x655940C VA: 0x655940C Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x65595E4 Offset: 0x65595E4 VA: 0x65595E4
	private void FGBMADLBHDD(CBAGGGDODCG HKFDKOHDDEG) { }

	// RVA: 0x6559C28 Offset: 0x6559C28 VA: 0x6559C28
	private void IOIODEJHOFG() { }

	// RVA: 0x6559C9C Offset: 0x6559C9C VA: 0x6559C9C Slot: 18
	public override bool Recycle() { }

	// RVA: 0x6559DA4 Offset: 0x6559DA4 VA: 0x6559DA4 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x655A01C Offset: 0x655A01C VA: 0x655A01C Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x6559E10 Offset: 0x6559E10 VA: 0x6559E10
	private void IOHEBJIHNHB() { }

	// RVA: 0x655A088 Offset: 0x655A088 VA: 0x655A088
	public Vector3 GetEffectingCenter() { }

	// RVA: 0x655A0F4 Offset: 0x655A0F4 VA: 0x655A0F4
	public float GetEffectingRange() { }

	// RVA: 0x655A154 Offset: 0x655A154 VA: 0x655A154
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x655A1E0 Offset: 0x655A1E0 VA: 0x655A1E0
	private void KPINBFDOCGH() { }

	// RVA: 0x655A1EC Offset: 0x655A1EC VA: 0x655A1EC
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x655A1F4 Offset: 0x655A1F4 VA: 0x655A1F4
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x655A1FC Offset: 0x655A1FC VA: 0x655A1FC
	public void <>iFixBaseProxy_OnModelShowed() { }

	// RVA: 0x655A204 Offset: 0x655A204 VA: 0x655A204
	public void <>iFixBaseProxy_OnUpdate(float P0, float P1) { }

	// RVA: 0x655A20C Offset: 0x655A20C VA: 0x655A20C
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x655A214 Offset: 0x655A214 VA: 0x655A214
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x655A21C Offset: 0x655A21C VA: 0x655A21C
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x655A224 Offset: 0x655A224 VA: 0x655A224
	public void <>iFixBaseProxy_OnOnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum KKGDPGDLKNP // TypeDefIndex: 35839
{

	// Fields
	public int value__; // 0x0
	public const LevelSensorBeacon.KKGDPGDLKNP Create = 0;
	public const LevelSensorBeacon.KKGDPGDLKNP Remove = 1;
}
