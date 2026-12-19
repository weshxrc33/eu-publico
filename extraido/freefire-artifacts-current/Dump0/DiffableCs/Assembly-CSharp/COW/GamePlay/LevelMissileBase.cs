// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal abstract class LevelMissileBase : BaseLevelObject, LGNIHIKMCBM // TypeDefIndex: 35637
{

	// Fields
	[CompilerGenerated]
	private FPBKNPIKBCA <LJINGGLOBIC>k__BackingField; // 0x138
	protected KLPIDNACCOF HDDNCJFBJIP; // 0x140
	public HMGPJFPFGNN FirePlayerID; // 0x148
	public bool FiredByLocalPlayer; // 0x160
	[CompilerGenerated]
	private bool <KHGGKFOKFHK>k__BackingField; // 0x161
	private OMDOLGHHCIC DBAJKPFAMKG; // 0x168
	protected const byte MALLNNPLOPP = 128;
	protected LevelMissileBase.FNIOKOCMLBN IDAGHNBHDMD; // 0x170
	protected uint AILBGIAMODD; // 0x178
	protected bool GJIHLNDJJGG; // 0x17C
	protected bool NMEPBOONACF; // 0x17D
	public const int TimeoutFrameCount = 200;
	[CompilerGenerated]
	private AttackableEntity <AONJLAGHOAJ>k__BackingField; // 0x180
	protected ResourceID OJDNKPLMJPM; // 0x188
	protected bool OFFHBDMMNEK; // 0x18C

	// Properties
	public FPBKNPIKBCA BKEKGJDLIEP { get; set; }
	public float BINNBKPNMKJ { get; }
	public bool LNFMBBJFNIK { get; set; }
	public AttackableEntity HHDPEGGJEBA { get; set; }

	// Methods

	// RVA: 0x6425DE4 Offset: 0x6425DE4 VA: 0x6425DE4 Slot: 68
	protected override string GetObjectTag() { }

	[CompilerGenerated]
	// RVA: 0x6425E6C Offset: 0x6425E6C VA: 0x6425E6C
	public FPBKNPIKBCA get_Param() { }

	[CompilerGenerated]
	// RVA: 0x6425E74 Offset: 0x6425E74 VA: 0x6425E74
	public void set_Param(FPBKNPIKBCA JMBIHKHIHFF) { }

	// RVA: 0x6425E80 Offset: 0x6425E80 VA: 0x6425E80
	public float get_DetectRange() { }

	[CompilerGenerated]
	// RVA: 0x6425EE8 Offset: 0x6425EE8 VA: 0x6425EE8 Slot: 89
	public bool get_PopPreCreatedObjectOnRecycle() { }

	[CompilerGenerated]
	// RVA: 0x6425EF0 Offset: 0x6425EF0 VA: 0x6425EF0 Slot: 90
	public void set_PopPreCreatedObjectOnRecycle(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6425EF8 Offset: 0x6425EF8 VA: 0x6425EF8
	public AttackableEntity get_CurrentTarget() { }

	[CompilerGenerated]
	// RVA: 0x6425F00 Offset: 0x6425F00 VA: 0x6425F00
	protected void JMNNIKEIMLE(AttackableEntity JMBIHKHIHFF) { }

	// RVA: 0x6425F0C Offset: 0x6425F0C VA: 0x6425F0C
	protected void BFMFAPCBIHC(AttackableEntity COAEPCNOMMO) { }

	// RVA: 0x64260C8 Offset: 0x64260C8 VA: 0x64260C8 Slot: 91
	public virtual void Init(ResourceID BPKHAGEHPGH, FPBKNPIKBCA MKMFPEHLKJD) { }

	// RVA: 0x6426160 Offset: 0x6426160 VA: 0x6426160
	protected void FHHOFDBPFDN() { }

	// RVA: 0x6426234 Offset: 0x6426234 VA: 0x6426234 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x6426424 Offset: 0x6426424 VA: 0x6426424 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x6426490 Offset: 0x6426490 VA: 0x6426490 Slot: 92
	public virtual void Fire(KLPIDNACCOF GMDLNNBJEIN) { }

	// RVA: 0x6426564 Offset: 0x6426564 VA: 0x6426564 Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x642680C Offset: 0x642680C VA: 0x642680C Slot: 93
	protected virtual void HGMLOMIDIJF(BBDDPCBENIH HKFDKOHDDEG, uint OPDKCEKJAFJ) { }

	// RVA: 0x6426980 Offset: 0x6426980 VA: 0x6426980
	protected void JIJCPCMOMOK(BBDDPCBENIH HKFDKOHDDEG) { }

	// RVA: 0x6426DB0 Offset: 0x6426DB0 VA: 0x6426DB0 Slot: 94
	protected virtual void BMGGDINLHLJ(AttackableEntity IPJBPIMGDOO, AttackableEntity FDCDDBCEDBC) { }

	// RVA: 0x6426B28 Offset: 0x6426B28 VA: 0x6426B28
	internal void EDGLFCOJMMJ(BBDDPCBENIH HKFDKOHDDEG, uint OPDKCEKJAFJ, uint JMOPPPLOFCB) { }

	// RVA: 0x6426E28 Offset: 0x6426E28 VA: 0x6426E28 Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6426EF0 Offset: 0x6426EF0 VA: 0x6426EF0 Slot: 95
	protected virtual void IMDAMLKGEMG(bool LNNELHKPJFC, KLPIDNACCOF GMDLNNBJEIN) { }

	// RVA: 0x6426F90 Offset: 0x6426F90 VA: 0x6426F90 Slot: 96
	protected virtual void AHIKFMABELK(bool LNNELHKPJFC, float JFNNEFJACOK) { }

	// RVA: 0x642709C Offset: 0x642709C VA: 0x642709C Slot: 97
	protected virtual void IHJNOPKHMCI(float JFNNEFJACOK) { }

	// RVA: 0x6427984 Offset: 0x6427984 VA: 0x6427984 Slot: 98
	protected virtual void HOCKHFPMBCK(float JFNNEFJACOK) { }

	// RVA: 0x6427A18 Offset: 0x6427A18 VA: 0x6427A18 Slot: 99
	protected virtual void OKKJDPLGNMB(float JFNNEFJACOK) { }

	// RVA: 0x6427140 Offset: 0x6427140 VA: 0x6427140
	protected bool NHAJAPFLLMM(bool MGMDDPHBCOO, float JFNNEFJACOK = 0, float KJFCIJHFHHM = 0, float HNBMHINBJPL = 0, bool DOFHJLFLCEL = false) { }

	// RVA: 0x6427C64 Offset: 0x6427C64 VA: 0x6427C64 Slot: 100
	public virtual void Explode(Vector3 NAMFLEDCGNB, bool KJGEEEOKBHH) { }

	[IteratorStateMachine]
	// RVA: 0x6427F7C Offset: 0x6427F7C VA: 0x6427F7C
	private IEnumerator CGBGPPDNJLH(Vector3 NAMFLEDCGNB, bool KJGEEEOKBHH) { }

	// RVA: 0x64280A8 Offset: 0x64280A8 VA: 0x64280A8 Slot: 101
	protected virtual void DFBOKKJIHNL(Vector3 NAMFLEDCGNB, bool KJGEEEOKBHH) { }

	// RVA: 0x64283F0 Offset: 0x64283F0 VA: 0x64283F0 Slot: 102
	protected virtual void NOHEMAGBFOE(Vector3 NAMFLEDCGNB) { }

	// RVA: 0x64285B0 Offset: 0x64285B0 VA: 0x64285B0 Slot: 103
	protected virtual void POCKEDDBKIA() { }

	// RVA: 0x64268D8 Offset: 0x64268D8 VA: 0x64268D8
	protected void AAGIKIGAKLN(bool PKDCMPPAHPC) { }

	// RVA: 0x64286C0 Offset: 0x64286C0 VA: 0x64286C0
	protected void .ctor() { }

	// RVA: 0x6428778 Offset: 0x6428778 VA: 0x6428778
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x6428780 Offset: 0x6428780 VA: 0x6428780
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x6428788 Offset: 0x6428788 VA: 0x6428788
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x6428790 Offset: 0x6428790 VA: 0x6428790
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class FNIOKOCMLBN // TypeDefIndex: 35634
{

	// Fields
	public int FHCLEIIMIJL; // 0x10
	public float IAFOIGPBJJF; // 0x14
	public uint AIOKFMMNEEB; // 0x18
	public uint CDIJKJLDHLO; // 0x1C
	public Vector3 ANAIGJIFOAK; // 0x20
	public Quaternion EENNOFPPBCF; // 0x2C
	public uint BNGPLLNLPIE; // 0x3C
	public uint BANHGCOFJFJ; // 0x40
	public Vector3 NKJJDGNCAMB; // 0x44
	public Quaternion NAOHCOCPGBI; // 0x50
	public Vector3 CIIBADFCFHN; // 0x60

	// Properties
	public float HLBBNEKPHJI { get; }

	// Methods

	// RVA: 0x6428798 Offset: 0x6428798 VA: 0x6428798
	public bool ECDHELOOCAA() { }

	// RVA: 0x6427A88 Offset: 0x6427A88 VA: 0x6427A88
	public float OMNMFJAFOLL() { }

	// RVA: 0x6427B18 Offset: 0x6427B18 VA: 0x6427B18
	public Vector3 OHMBEJAEHFG(float BBPCBKGLLGJ) { }

	// RVA: 0x6427BCC Offset: 0x6427BCC VA: 0x6427BCC
	public Quaternion JFNGFEIJOGO(float BBPCBKGLLGJ) { }

	// RVA: 0x6428770 Offset: 0x6428770 VA: 0x6428770
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class CEJMMLINHKI // TypeDefIndex: 35635
{

	// Fields
	public LevelMissileBase GNOIJAKDDPN; // 0x10
	public string GFHPKLKJEJJ; // 0x18
	public Vector3 NAMFLEDCGNB; // 0x20
	public float GFOGPPLNHCH; // 0x2C

	// Methods

	// RVA: 0x64283E8 Offset: 0x64283E8 VA: 0x64283E8
	public void .ctor() { }

	// RVA: 0x6428818 Offset: 0x6428818 VA: 0x6428818
	internal void DCIMDAKNIKB(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class NNDBBKHCCKI : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 35636
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public LevelMissileBase GNOIJAKDDPN; // 0x20
	public Vector3 NAMFLEDCGNB; // 0x28
	public bool KJGEEEOKBHH; // 0x34

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x642807C Offset: 0x642807C VA: 0x642807C
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x6428ABC Offset: 0x6428ABC VA: 0x6428ABC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6428AC0 Offset: 0x6428AC0 VA: 0x6428AC0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6428BE4 Offset: 0x6428BE4 VA: 0x6428BE4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6428BEC Offset: 0x6428BEC VA: 0x6428BEC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6428C2C Offset: 0x6428C2C VA: 0x6428C2C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
