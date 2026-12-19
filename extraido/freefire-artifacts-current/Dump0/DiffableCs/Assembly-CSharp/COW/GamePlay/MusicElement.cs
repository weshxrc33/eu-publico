// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class MusicElement : BaseAutoGenIDLevelObject // TypeDefIndex: 36035
{

	// Fields
	public uint m_ID; // 0x138
	private float LEEICCFICOF; // 0x13C
	private float MFIIFCLJJMH; // 0x140
	public string m_ResourceStr; // 0x148
	public string m_VFX_ResourceStr; // 0x150
	private ResourceID IIKJKIFHAKK; // 0x158
	private ResourceID KHMPDJDKFKH; // 0x15C
	private GameObject GCNEPAHKNNH; // 0x160
	private bool AANMAJCDNFK; // 0x168
	private bool GDDMNPJNBNA; // 0x169
	private MusicElement.IBJKJAGEPEF GOJKIKHCGAG; // 0x16C
	private uint BICJEPCJGAO; // 0x170
	private UGCMusicElementRepItem EMHNEJJJOMK; // 0x178

	// Methods

	// RVA: 0x661CA24 Offset: 0x661CA24 VA: 0x661CA24 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x661CAAC Offset: 0x661CAAC VA: 0x661CAAC Slot: 20
	protected override void OnStart() { }

	// RVA: 0x661CE44 Offset: 0x661CE44 VA: 0x661CE44
	public void OnResourceIDChange(int PJNPMDCNNCA) { }

	// RVA: 0x661D08C Offset: 0x661D08C VA: 0x661D08C Slot: 64
	public override bool CreateDynamicallyForUGC(string GFHCKJJNHMI) { }

	// RVA: 0x661CEB0 Offset: 0x661CEB0 VA: 0x661CEB0
	public void SetUGCResourceID(int DIBIACEOBOA) { }

	// RVA: 0x661D114 Offset: 0x661D114 VA: 0x661D114 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x661D460 Offset: 0x661D460 VA: 0x661D460 Slot: 57
	public override void OnUGCEntityCreated(string GFHCKJJNHMI, string NNKBJEOGBEO) { }

	// RVA: 0x661D5F0 Offset: 0x661D5F0 VA: 0x661D5F0
	public void OnPlayerEnter() { }

	// RVA: 0x661D750 Offset: 0x661D750 VA: 0x661D750
	public void OnPlayerExit() { }

	// RVA: 0x661D284 Offset: 0x661D284 VA: 0x661D284
	public void AutoPlayVFX(bool NKJBGGDEANL) { }

	// RVA: 0x661D7AC Offset: 0x661D7AC VA: 0x661D7AC Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x661D808 Offset: 0x661D808 VA: 0x661D808 Slot: 79
	public override void TakeDamage(HMGPJFPFGNN FOJGBPIKPAM, Vector3 LGBGNCDABPC) { }

	// RVA: 0x661D8C4 Offset: 0x661D8C4 VA: 0x661D8C4
	public void SendPlayingVoice() { }

	// RVA: 0x661D658 Offset: 0x661D658 VA: 0x661D658
	private void KPHAKACGGLI() { }

	// RVA: 0x661DAA4 Offset: 0x661DAA4 VA: 0x661DAA4
	public void PlaySoundAndEffect(bool APHOMDOGEME = true) { }

	// RVA: 0x661D9A0 Offset: 0x661D9A0 VA: 0x661D9A0
	private bool MLCKLPCKPLB() { }

	// RVA: 0x661DF40 Offset: 0x661DF40 VA: 0x661DF40
	private void OCHHEHLKNDO(uint MGLNGCPFCNP) { }

	// RVA: 0x661DDC4 Offset: 0x661DDC4 VA: 0x661DDC4
	private bool GMIPGBEAIFG() { }

	// RVA: 0x661E024 Offset: 0x661E024 VA: 0x661E024
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x661E108 Offset: 0x661E108 VA: 0x661E108
	private void PLNDPOGNCGB() { }

	// RVA: 0x661E2EC Offset: 0x661E2EC VA: 0x661E2EC
	public string <>iFixBaseProxy_GetObjectTag() { }

	// RVA: 0x661E2F4 Offset: 0x661E2F4 VA: 0x661E2F4
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x661E2FC Offset: 0x661E2FC VA: 0x661E2FC
	public bool <>iFixBaseProxy_CreateDynamicallyForUGC(string P0) { }

	// RVA: 0x661E304 Offset: 0x661E304 VA: 0x661E304
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x661E30C Offset: 0x661E30C VA: 0x661E30C
	public void <>iFixBaseProxy_OnUGCEntityCreated(string P0, string P1) { }

	// RVA: 0x661E314 Offset: 0x661E314 VA: 0x661E314
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x661E31C Offset: 0x661E31C VA: 0x661E31C
	public void <>iFixBaseProxy_TakeDamage(HMGPJFPFGNN P0, Vector3 P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum IBJKJAGEPEF // TypeDefIndex: 36034
{

	// Fields
	public int value__; // 0x0
	public const MusicElement.IBJKJAGEPEF Hit = 0;
	public const MusicElement.IBJKJAGEPEF PlayerEnter = 1;
}
