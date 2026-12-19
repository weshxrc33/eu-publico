// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelLuckyDrawBox : BaseLevelObject, IPVSItemActive, IEventContext // TypeDefIndex: 35612
{

	// Fields
	private Transform PKDAHNHOKNK; // 0x138
	public Collider Trigger; // 0x140
	public GameObject Model; // 0x148
	public GameObject UsingEffect; // 0x150
	public Transform LevelEffect; // 0x158
	private GameObject EPHLGJBHIFA; // 0x160
	private bool IOJPJCGKHFD; // 0x168
	private uint JMFMGNFABHK; // 0x16C
	private ResourceID PJDDLNCMKJF; // 0x170
	private ResourceID LFPMNMGOKGE; // 0x174
	protected EntityVisualEffectManager DLMIOJOPPGI; // 0x178
	private uint MCANBDFHGMI; // 0x180
	private uint FGBIKCMGDJC; // 0x184
	protected bool LCKEJOBIMNF; // 0x188
	protected bool NCMBPJCNLOE; // 0x189
	protected List<Renderer> DJMJECPPMIF; // 0x190
	protected List<ParticleSystem> FDKAOBGDHEA; // 0x198
	protected uint PGIGIMFBHMN; // 0x1A0
	private bool PMJEGGMBGJI; // 0x1A4
	protected bool LLJEONAIHFF; // 0x1A5
	protected List<AEKNNDBHFCF> NECMGLPBABB; // 0x1A8
	protected uint NKMGNMCPDJA; // 0x1B0
	[CompilerGenerated]
	private bool <BFDOFAACLCN>k__BackingField; // 0x1B4
	protected int NGGFJIKBDHO; // 0x1B8
	private Coroutine JDJJPPIMKBD; // 0x1C0
	private HMGPJFPFGNN APHCKJEAOHA; // 0x1C8

	// Properties
	public bool OIIEHBANAPJ { get; }
	public bool BHOCLFLPDFD { get; set; }
	protected override Transform JKBJKAJFIOM { get; }

	// Methods

	// RVA: 0x6411B1C Offset: 0x6411B1C VA: 0x6411B1C
	public bool get_IsLocalPlayerEnter() { }

	[CompilerGenerated]
	// RVA: 0x6411B74 Offset: 0x6411B74 VA: 0x6411B74
	public bool get_NeedShowUpdateRefresh() { }

	[CompilerGenerated]
	// RVA: 0x6411B7C Offset: 0x6411B7C VA: 0x6411B7C
	public void set_NeedShowUpdateRefresh(bool JMBIHKHIHFF) { }

	// RVA: 0x6411B84 Offset: 0x6411B84 VA: 0x6411B84 Slot: 54
	protected override Transform NNMKLHOHPGF() { }

	// RVA: 0x6411BEC Offset: 0x6411BEC VA: 0x6411BEC Slot: 90
	public virtual List<AEKNNDBHFCF> GetCurrentBoxItems() { }

	// RVA: 0x6411C44 Offset: 0x6411C44 VA: 0x6411C44 Slot: 91
	public virtual uint GetCurrentLevel() { }

	// RVA: 0x6411C9C Offset: 0x6411C9C VA: 0x6411C9C Slot: 92
	public virtual uint GetBuyCount() { }

	// RVA: 0x6411CF4 Offset: 0x6411CF4 VA: 0x6411CF4 Slot: 93
	public virtual int GetNextLevelUpTimeMs() { }

	// RVA: 0x6411D54 Offset: 0x6411D54 VA: 0x6411D54 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x6411DDC Offset: 0x6411DDC VA: 0x6411DDC Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x6411EB4 Offset: 0x6411EB4 VA: 0x6411EB4 Slot: 94
	protected virtual void MKEIDECFHMC() { }

	// RVA: 0x6411F68 Offset: 0x6411F68 VA: 0x6411F68 Slot: 85
	protected override void AGEONHFILAB(bool GPIGNFPBCEJ) { }

	// RVA: 0x6412190 Offset: 0x6412190 VA: 0x6412190 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x6412210 Offset: 0x6412210 VA: 0x6412210 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x64123E4 Offset: 0x64123E4 VA: 0x64123E4 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x64124D8 Offset: 0x64124D8 VA: 0x64124D8 Slot: 95
	protected virtual ResourceID BJFGMHBOGJO() { }

	// RVA: 0x6412594 Offset: 0x6412594 VA: 0x6412594 Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x64127B8 Offset: 0x64127B8 VA: 0x64127B8
	private void OOEHCIBCGJC(uint EPECAJIDFMG, uint BIMNBPDIDFC) { }

	// RVA: 0x6412CC0 Offset: 0x6412CC0 VA: 0x6412CC0 Slot: 96
	public virtual bool IsUseByOtherPlayer() { }

	// RVA: 0x6412E68 Offset: 0x6412E68 VA: 0x6412E68
	private bool KOIPPKBLCDB(Player EBJFCDMDKEM) { }

	// RVA: 0x64128E4 Offset: 0x64128E4 VA: 0x64128E4
	private void IMIMDFICANP() { }

	// RVA: 0x6413074 Offset: 0x6413074 VA: 0x6413074 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x64130D4 Offset: 0x64130D4 VA: 0x64130D4
	private void BGCBLHLOPND(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x64132C8 Offset: 0x64132C8 VA: 0x64132C8
	private void CAFHEJHFDPJ(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x6413774 Offset: 0x6413774 VA: 0x6413774
	private void IABPGBDGDAM(uint EIECGJDANGA, bool HMEIHEOKNPL, Object APLOHOJKLAG) { }

	// RVA: 0x64138E8 Offset: 0x64138E8 VA: 0x64138E8
	private void JIIFNJJOJPG(bool MAGJCCJHJMK) { }

	// RVA: 0x6414238 Offset: 0x6414238 VA: 0x6414238 Slot: 83
	protected override void KFOLBPICLED() { }

	// RVA: 0x641429C Offset: 0x641429C VA: 0x641429C Slot: 84
	protected override void GHOPLIBIMKP() { }

	// RVA: 0x641435C Offset: 0x641435C VA: 0x641435C Slot: 97
	protected virtual bool JBHGEBKOCHB() { }

	// RVA: 0x6413360 Offset: 0x6413360 VA: 0x6413360
	private void JGIJCMPHJCD(bool MAGJCCJHJMK) { }

	[IteratorStateMachine]
	// RVA: 0x6413C30 Offset: 0x6413C30 VA: 0x6413C30
	private IEnumerator BFALIIOEDFB(Animator MMJINPKFLFA) { }

	[IteratorStateMachine]
	// RVA: 0x6413CF4 Offset: 0x6413CF4 VA: 0x6413CF4
	private IEnumerator GKNKKCMPEAI(Animator MMJINPKFLFA, AnimationClip GHEGOIDHCGI) { }

	// RVA: 0x6414414 Offset: 0x6414414 VA: 0x6414414 Slot: 81
	protected override void OnModelShowed() { }

	// RVA: 0x6414998 Offset: 0x6414998 VA: 0x6414998 Slot: 82
	protected override void JJLPGKAAMEI() { }

	// RVA: 0x6414BFC Offset: 0x6414BFC VA: 0x6414BFC
	private void ENFIDHNCDFP(bool EFOAPKBHKGO) { }

	// RVA: 0x6414538 Offset: 0x6414538 VA: 0x6414538
	protected void IJADCOHKFPI() { }

	// RVA: 0x6413DD0 Offset: 0x6413DD0 VA: 0x6413DD0
	protected void CKIAAJGFOKL() { }

	// RVA: 0x6414D10 Offset: 0x6414D10 VA: 0x6414D10 Slot: 89
	public void SetRenderersActive(bool PBBCLKAALFD) { }

	// RVA: 0x6413FA0 Offset: 0x6413FA0 VA: 0x6413FA0
	private void OKEFIEJAFJJ(bool PBBCLKAALFD) { }

	// RVA: 0x6414F64 Offset: 0x6414F64 VA: 0x6414F64 Slot: 72
	public override void DoAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x64152F0 Offset: 0x64152F0 VA: 0x64152F0 Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x64157C0 Offset: 0x64157C0 VA: 0x64157C0
	private void MCFOHBBCONL(List<GAKHBNAJFNI> JJJGHNECHOJ) { }

	// RVA: 0x641315C Offset: 0x641315C VA: 0x641315C
	private void DPAJPDLMNPG() { }

	// RVA: 0x6415290 Offset: 0x6415290 VA: 0x6415290
	public bool IsSomeoneUsing() { }

	// RVA: 0x6415C14 Offset: 0x6415C14 VA: 0x6415C14 Slot: 98
	public virtual void OnLocalPlayerEnter() { }

	// RVA: 0x6415D3C Offset: 0x6415D3C VA: 0x6415D3C Slot: 99
	public virtual void OnLocalPlayerExit() { }

	// RVA: 0x6415E3C Offset: 0x6415E3C VA: 0x6415E3C Slot: 100
	public virtual void StopUse() { }

	// RVA: 0x641471C Offset: 0x641471C VA: 0x641471C
	private void KGIMBOCONHA() { }

	// RVA: 0x6415AE8 Offset: 0x6415AE8 VA: 0x6415AE8
	private void MFHCGHMLJJE() { }

	// RVA: 0x6412AB4 Offset: 0x6412AB4 VA: 0x6412AB4
	private void DGDDLFLNMDD() { }

	// RVA: 0x641605C Offset: 0x641605C VA: 0x641605C
	public void .ctor() { }

	// RVA: 0x64161F8 Offset: 0x64161F8 VA: 0x64161F8
	public Transform <>iFixBaseProxy_NNMKLHOHPGF() { }

	// RVA: 0x6416200 Offset: 0x6416200 VA: 0x6416200
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x6416208 Offset: 0x6416208 VA: 0x6416208
	public void <>iFixBaseProxy_AGEONHFILAB(bool P0) { }

	// RVA: 0x6416210 Offset: 0x6416210 VA: 0x6416210
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x6416218 Offset: 0x6416218 VA: 0x6416218
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x6416220 Offset: 0x6416220 VA: 0x6416220
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x6416228 Offset: 0x6416228 VA: 0x6416228
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x6416230 Offset: 0x6416230 VA: 0x6416230
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x6416238 Offset: 0x6416238 VA: 0x6416238
	public void <>iFixBaseProxy_KFOLBPICLED() { }

	// RVA: 0x6416240 Offset: 0x6416240 VA: 0x6416240
	public void <>iFixBaseProxy_GHOPLIBIMKP() { }

	// RVA: 0x6416248 Offset: 0x6416248 VA: 0x6416248
	public void <>iFixBaseProxy_OnModelShowed() { }

	// RVA: 0x6416250 Offset: 0x6416250 VA: 0x6416250
	public void <>iFixBaseProxy_JJLPGKAAMEI() { }

	// RVA: 0x6416258 Offset: 0x6416258 VA: 0x6416258
	public void <>iFixBaseProxy_DoAction(object[] P0) { }

	// RVA: 0x6416260 Offset: 0x6416260 VA: 0x6416260
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LOMAILOAHPP // TypeDefIndex: 35609
{

	// Fields
	public int value__; // 0x0
	public const LevelLuckyDrawBox.LOMAILOAHPP ADD = 0;
	public const LevelLuckyDrawBox.LOMAILOAHPP REFRESH = 1;
	public const LevelLuckyDrawBox.LOMAILOAHPP LEVELUP = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class LBMNELHHMHB : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 35610
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public Animator MMJINPKFLFA; // 0x20
	public AnimationClip GHEGOIDHCGI; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x64143E8 Offset: 0x64143E8 VA: 0x64143E8
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x6416268 Offset: 0x6416268 VA: 0x6416268 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x641626C Offset: 0x641626C VA: 0x641626C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6416310 Offset: 0x6416310 VA: 0x6416310 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6416318 Offset: 0x6416318 VA: 0x6416318 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6416358 Offset: 0x6416358 VA: 0x6416358 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class DMAAJEGLFKM : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 35611
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public Animator MMJINPKFLFA; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x64143BC Offset: 0x64143BC VA: 0x64143BC
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x6416360 Offset: 0x6416360 VA: 0x6416360 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6416364 Offset: 0x6416364 VA: 0x6416364 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6416414 Offset: 0x6416414 VA: 0x6416414 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x641641C Offset: 0x641641C VA: 0x641641C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x641645C Offset: 0x641645C VA: 0x641645C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
