// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class LevelLandmine : BaseLevelObject // TypeDefIndex: 35599
{

	// Fields
	public Landmine m_Landmine; // 0x138
	public ResourceID m_SetStayEffectID; // 0x140
	public GameObject m_SetStayEffect; // 0x148
	public GameObject m_EffectNode; // 0x150
	public GameObject m_StartEffect; // 0x158
	public GameObject m_WarningEffect; // 0x160
	public SphereCollider m_LandmineTrigger; // 0x168
	private JNLANMCGOBI PMABCLMDPNJ; // 0x170
	private INLOKDLLJIC IKKBHMEDBCN; // 0x178
	private float EDJKHMCJABD; // 0x180
	private int GFLLJAAGMCH; // 0x184
	private bool BGDMHKMINOL; // 0x188
	private bool FLPNLDJBBEP; // 0x189
	private GameObject FDGFIBNOABN; // 0x190
	private uint PIBKPDIJNIA; // 0x198
	private Player LLGHANBNDJM; // 0x1A0
	private HMGPJFPFGNN CGHCKFBIJDJ; // 0x1A8
	private float LMLAIIHBMGN; // 0x1C0
	private OMDOLGHHCIC DBAJKPFAMKG; // 0x1C8
	private uint FEJJHGKOJKA; // 0x1D0
	private Coroutine GCPKACPLOMM; // 0x1D8
	private ParticleSystem.MinMaxGradient KKCCBNJFGEC; // 0x1E0
	private ParticleSystem.MinMaxGradient EKMNEAMMMCO; // 0x218
	private ResourceID FIHPANIPBFP; // 0x250
	private ResourceID DJGOONAPOAE; // 0x254

	// Methods

	// RVA: 0x64070FC Offset: 0x64070FC VA: 0x64070FC Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x6407184 Offset: 0x6407184 VA: 0x6407184 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x64071E0 Offset: 0x64071E0 VA: 0x64071E0
	public float GetExplodeRange() { }

	// RVA: 0x6407260 Offset: 0x6407260 VA: 0x6407260
	public void Init(CHJDJHMPOJG CJGHPLOPCFN, uint FOJGBPIKPAM, uint LMNKMMFJEMN, ResourceID BPKHAGEHPGH, object[] MKMFPEHLKJD) { }

	// RVA: 0x6408044 Offset: 0x6408044 VA: 0x6408044
	private bool OAIFCIFLIGP(LLKBKJNHFAO.HFHDDCCPILO NFGODEOKJDM) { }

	// RVA: 0x64080B0 Offset: 0x64080B0 VA: 0x64080B0
	public Player GetOwner() { }

	// RVA: 0x6408108 Offset: 0x6408108 VA: 0x6408108
	public HMGPJFPFGNN GetOwnerID() { }

	// RVA: 0x6408178 Offset: 0x6408178 VA: 0x6408178 Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x6408EC4 Offset: 0x6408EC4 VA: 0x6408EC4
	private void IOCFMBPPAHP() { }

	// RVA: 0x640864C Offset: 0x640864C VA: 0x640864C
	private void FCHOMOLKBJH() { }

	// RVA: 0x6408F88 Offset: 0x6408F88 VA: 0x6408F88 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x6409060 Offset: 0x6409060 VA: 0x6409060 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x64094A8 Offset: 0x64094A8 VA: 0x64094A8
	private void FPDIJLKBFGO() { }

	// RVA: 0x640951C Offset: 0x640951C VA: 0x640951C
	private void FKPBKIFCIIC() { }

	// RVA: 0x640980C Offset: 0x640980C VA: 0x640980C
	private void GOGHNHEGPFH() { }

	// RVA: 0x640969C Offset: 0x640969C VA: 0x640969C
	private void EPOCILLCKHI() { }

	// RVA: 0x6409C2C Offset: 0x6409C2C VA: 0x6409C2C
	private bool FJAHGJMPGCL() { }

	// RVA: 0x64099A8 Offset: 0x64099A8 VA: 0x64099A8
	private bool CIHFCGAFMDA() { }

	// RVA: 0x6408440 Offset: 0x6408440 VA: 0x6408440
	private void FKFFAFEJIIE() { }

	// RVA: 0x6409D60 Offset: 0x6409D60 VA: 0x6409D60
	private void PFKDENOGIOL(uint HKGLBIIKKIG, ResourceID BOCBPFJALOP, GameObject APDNDLCPIGF) { }

	[IteratorStateMachine]
	// RVA: 0x6408598 Offset: 0x6408598 VA: 0x6408598
	private IEnumerator HIHJNOPPBPP() { }

	// RVA: 0x6408A34 Offset: 0x6408A34 VA: 0x6408A34
	private void CMAJKCOAENL(bool APNGKOCEPNG) { }

	// RVA: 0x6409398 Offset: 0x6409398 VA: 0x6409398
	private void PLABBDFHBEO() { }

	// RVA: 0x640A038 Offset: 0x640A038 VA: 0x640A038
	public void OnPlayerEnterTrigger(HMGPJFPFGNN DMCCOJDJCOP) { }

	// RVA: 0x640A4A8 Offset: 0x640A4A8 VA: 0x640A4A8
	public void OnPlayerExitTrigger(HMGPJFPFGNN DMCCOJDJCOP) { }

	// RVA: 0x640A8D8 Offset: 0x640A8D8 VA: 0x640A8D8
	public void EnterTrigger(bool NCCOKFLFINB, bool NKAOAPEBHCK, bool MCEJFNNBHEN) { }

	// RVA: 0x640AA0C Offset: 0x640AA0C VA: 0x640AA0C
	public void ExitTrigger(bool NCCOKFLFINB, bool NKAOAPEBHCK, bool MCEJFNNBHEN) { }

	// RVA: 0x6409BB4 Offset: 0x6409BB4 VA: 0x6409BB4
	private void MKLFNCDPOCM() { }

	// RVA: 0x6407CD4 Offset: 0x6407CD4 VA: 0x6407CD4
	private void MKABGJNOJBP(object[] MKMFPEHLKJD) { }

	// RVA: 0x640762C Offset: 0x640762C VA: 0x640762C
	private void NBNFDCBNMMI(uint LMNKMMFJEMN) { }

	// RVA: 0x640AD04 Offset: 0x640AD04 VA: 0x640AD04 Slot: 61
	public override void OnSyncUGCEntityProperty(long JOIAPKGLDKP, UGCSimpleValue PJNPMDCNNCA) { }

	// RVA: 0x640AB44 Offset: 0x640AB44 VA: 0x640AB44
	protected void ECMDAJFLDGE() { }

	// RVA: 0x640B010 Offset: 0x640B010 VA: 0x640B010 Slot: 32
	public override void RecycleForInGameReload() { }

	// RVA: 0x640B118 Offset: 0x640B118 VA: 0x640B118
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x640B2D0 Offset: 0x640B2D0 VA: 0x640B2D0
	private void KGCMOGHNOBP() { }

	// RVA: 0x640B2F4 Offset: 0x640B2F4 VA: 0x640B2F4
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x640B2FC Offset: 0x640B2FC VA: 0x640B2FC
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x640B304 Offset: 0x640B304 VA: 0x640B304
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x640B30C Offset: 0x640B30C VA: 0x640B30C
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x640B314 Offset: 0x640B314 VA: 0x640B314
	public void <>iFixBaseProxy_OnSyncUGCEntityProperty(long P0, UGCSimpleValue P1) { }

	// RVA: 0x640B31C Offset: 0x640B31C VA: 0x640B31C
	public void <>iFixBaseProxy_RecycleForInGameReload() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class EMOELFJNMDA // TypeDefIndex: 35596
{

	// Fields
	public string GFHPKLKJEJJ; // 0x10
	public LevelLandmine GNOIJAKDDPN; // 0x18

	// Methods

	// RVA: 0x640B324 Offset: 0x640B324 VA: 0x640B324
	public void .ctor() { }

	// RVA: 0x640B32C Offset: 0x640B32C VA: 0x640B32C
	internal void PHNIHPCINNL(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class AMMOAAJDEML // TypeDefIndex: 35597
{

	// Fields
	public string GFHPKLKJEJJ; // 0x10
	public LevelLandmine GNOIJAKDDPN; // 0x18

	// Methods

	// RVA: 0x640B55C Offset: 0x640B55C VA: 0x640B55C
	public void .ctor() { }

	// RVA: 0x640B564 Offset: 0x640B564 VA: 0x640B564
	internal void DBCMNLAJNKB(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class NHBMIDCHPNA : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 35598
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public LevelLandmine GNOIJAKDDPN; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x640B838 Offset: 0x640B838 VA: 0x640B838
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x640B864 Offset: 0x640B864 VA: 0x640B864 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x640B868 Offset: 0x640B868 VA: 0x640B868 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x640BD68 Offset: 0x640BD68 VA: 0x640BD68 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x640BD70 Offset: 0x640BD70 VA: 0x640BD70 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x640BDB0 Offset: 0x640BDB0 VA: 0x640BDB0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
