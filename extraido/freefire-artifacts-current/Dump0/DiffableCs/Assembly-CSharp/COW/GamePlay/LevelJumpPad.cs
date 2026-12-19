// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class LevelJumpPad : BaseLevelObject // TypeDefIndex: 35587
{

	// Fields
	private CHJDJHMPOJG JKEICBPCDBJ; // 0x138
	private NKPLDFIDMPG FGBIKCMGDJC; // 0x140
	private SphereCollider ONFJBODGCCO; // 0x148
	private float IJGPBJDAAGL; // 0x150
	private GameObject FOOFFAODNDE; // 0x158
	private uint NGCBFNIJNOG; // 0x160
	public JumpPadModel m_JumpPadModel; // 0x168
	private INLOKDLLJIC.FIHOJDDHNIG LJNJCAMKEAL; // 0x170
	private float DLKFJBBFNBH; // 0x178
	private bool GPMHOPFDJDN; // 0x17C
	private bool GKNCJMEMBID; // 0x17D
	private Coroutine GCPKACPLOMM; // 0x180
	private Coroutine FCNJJDNGKFA; // 0x188

	// Properties
	public bool IDANNHIAPJF { get; set; }
	private bool KGGGGGMGPAB { get; }
	private bool LPLEGHLBPHM { get; }
	public bool ACACMFLFFHD { get; }
	public CLHJNMJLGOP LOGFGFINODL { get; }
	public INLOKDLLJIC.FIHOJDDHNIG PPONHIKGADB { get; }

	// Methods

	// RVA: 0x63FCC78 Offset: 0x63FCC78 VA: 0x63FCC78
	public bool get_SceneStatic() { }

	// RVA: 0x63FCCD8 Offset: 0x63FCCD8 VA: 0x63FCCD8
	public void set_SceneStatic(bool JMBIHKHIHFF) { }

	// RVA: 0x63FCD38 Offset: 0x63FCD38 VA: 0x63FCD38 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x63FCDC0 Offset: 0x63FCDC0 VA: 0x63FCDC0 Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x63FD09C Offset: 0x63FD09C VA: 0x63FD09C
	private bool FANFPDPOFMF() { }

	// RVA: 0x63FD0F4 Offset: 0x63FD0F4 VA: 0x63FD0F4
	private bool NNGDPOBBCIK() { }

	// RVA: 0x63FD208 Offset: 0x63FD208 VA: 0x63FD208
	private void MEKMAGJJCGK(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x63FD4D8 Offset: 0x63FD4D8 VA: 0x63FD4D8
	private void ANAOJPIGJJH(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x63FD63C Offset: 0x63FD63C VA: 0x63FD63C
	public void SetInitialActive(bool LECGLOKJGPI) { }

	// RVA: 0x63FD7F4 Offset: 0x63FD7F4 VA: 0x63FD7F4
	public bool get_EffectActive() { }

	// RVA: 0x63FD860 Offset: 0x63FD860 VA: 0x63FD860
	public CLHJNMJLGOP get_EffectActiveState() { }

	// RVA: 0x63FD96C Offset: 0x63FD96C VA: 0x63FD96C
	private void FEMHJPHHILA(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x63FDBFC Offset: 0x63FDBFC VA: 0x63FDBFC
	private void FGDEKBJEDNB() { }

	// RVA: 0x63FDB38 Offset: 0x63FDB38 VA: 0x63FDB38
	private void JPOOLGELABC() { }

	// RVA: 0x63FD324 Offset: 0x63FD324 VA: 0x63FD324
	private void GFMEBBFCHKH() { }

	// RVA: 0x63FDA10 Offset: 0x63FDA10 VA: 0x63FDA10
	private void EGLMGLDNGJF() { }

	// RVA: 0x63FD554 Offset: 0x63FD554 VA: 0x63FD554
	private void FINMDEBIHPH() { }

	// RVA: 0x63FDDB4 Offset: 0x63FDDB4 VA: 0x63FDDB4 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x63FDE14 Offset: 0x63FDE14 VA: 0x63FDE14
	public INLOKDLLJIC.FIHOJDDHNIG get_JumpPadData() { }

	[IDTag(0)]
	// RVA: 0x63FDE6C Offset: 0x63FDE6C VA: 0x63FDE6C
	public void Init(string PDPGGMLBMHH, ResourceID IJNPKCNDFGJ) { }

	[IDTag(1)]
	// RVA: 0x63FE000 Offset: 0x63FE000 VA: 0x63FE000
	public void Init(CHJDJHMPOJG CJGHPLOPCFN) { }

	// RVA: 0x63FE270 Offset: 0x63FE270 VA: 0x63FE270
	public bool CheckValid(Vector3 FAPKNIHHJEK) { }

	// RVA: 0x63FE3F8 Offset: 0x63FE3F8 VA: 0x63FE3F8
	private NKPLDFIDMPG BLOBGCOGPKN(byte HKFDKOHDDEG) { }

	// RVA: 0x63FE470 Offset: 0x63FE470 VA: 0x63FE470 Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x63FF1D4 Offset: 0x63FF1D4 VA: 0x63FF1D4 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x63FF2DC Offset: 0x63FF2DC VA: 0x63FF2DC Slot: 22
	public override void OnRecycle() { }

	[IteratorStateMachine]
	// RVA: 0x63FEF94 Offset: 0x63FEF94 VA: 0x63FEF94
	private IEnumerator KIGACJDCOAO() { }

	[IteratorStateMachine]
	// RVA: 0x63FEBE8 Offset: 0x63FEBE8 VA: 0x63FEBE8
	private IEnumerator HIHJNOPPBPP() { }

	// RVA: 0x63FF51C Offset: 0x63FF51C VA: 0x63FF51C
	public INLOKDLLJIC GetGrenadeData() { }

	// RVA: 0x63FE914 Offset: 0x63FE914 VA: 0x63FE914
	private void AMBDPKNLBEP() { }

	// RVA: 0x63FEC98 Offset: 0x63FEC98 VA: 0x63FEC98
	private void FKPBKIFCIIC() { }

	// RVA: 0x63FF044 Offset: 0x63FF044 VA: 0x63FF044
	private void JKLENDKBNEM() { }

	// RVA: 0x63FF58C Offset: 0x63FF58C VA: 0x63FF58C
	public ResourceID GetJumpSoundResID() { }

	// RVA: 0x63FF6DC Offset: 0x63FF6DC VA: 0x63FF6DC
	public void PlayerJump() { }

	// RVA: 0x63FF830 Offset: 0x63FF830 VA: 0x63FF830
	private ResourceID KNLLEEPBJFH() { }

	// RVA: 0x63FF96C Offset: 0x63FF96C VA: 0x63FF96C
	public ResourceID GetJumpTrailResID() { }

	// RVA: 0x63FFAA8 Offset: 0x63FFAA8 VA: 0x63FFAA8
	public Vector3 GetVelocity(Vector3 FBFNACCAKEP, Vector3 JPOBDNLOPBC) { }

	// RVA: 0x63FFCB4 Offset: 0x63FFCB4 VA: 0x63FFCB4 Slot: 81
	protected override void OnModelShowed() { }

	// RVA: 0x63FFD20 Offset: 0x63FFD20 VA: 0x63FFD20
	private void FHOJFONFJDM() { }

	// RVA: 0x63FFE7C Offset: 0x63FFE7C VA: 0x63FFE7C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x63FFE8C Offset: 0x63FFE8C VA: 0x63FFE8C
	private void GCFKNHMCPCC() { }

	// RVA: 0x63FFEC0 Offset: 0x63FFEC0 VA: 0x63FFEC0
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x63FFEC8 Offset: 0x63FFEC8 VA: 0x63FFEC8
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x63FFED0 Offset: 0x63FFED0 VA: 0x63FFED0
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x63FFED8 Offset: 0x63FFED8 VA: 0x63FFED8
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x63FFEE0 Offset: 0x63FFEE0 VA: 0x63FFEE0
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x63FFEE8 Offset: 0x63FFEE8 VA: 0x63FFEE8
	public void <>iFixBaseProxy_OnModelShowed() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class IOBDNHHLNMK : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 35585
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public LevelJumpPad GNOIJAKDDPN; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x63FF4C4 Offset: 0x63FF4C4 VA: 0x63FF4C4
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x63FFEF0 Offset: 0x63FFEF0 VA: 0x63FFEF0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x63FFEF4 Offset: 0x63FFEF4 VA: 0x63FFEF4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x63FFFD4 Offset: 0x63FFFD4 VA: 0x63FFFD4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x63FFFDC Offset: 0x63FFFDC VA: 0x63FFFDC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x640001C Offset: 0x640001C VA: 0x640001C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class JIJBNIPPPBG : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 35586
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public LevelJumpPad GNOIJAKDDPN; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x63FF4F0 Offset: 0x63FF4F0 VA: 0x63FF4F0
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x6400024 Offset: 0x6400024 VA: 0x6400024 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6400028 Offset: 0x6400028 VA: 0x6400028 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x64000F8 Offset: 0x64000F8 VA: 0x64000F8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6400100 Offset: 0x6400100 VA: 0x6400100 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6400140 Offset: 0x6400140 VA: 0x6400140 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
