// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class UGCSubLevelStreamingControl : MonoBehaviour // TypeDefIndex: 37879
{

	// Fields
	private static UGCSubLevelStreamingControl LDPKNOHAMLH; // 0x0
	private List<EJFKEKKNFBP> JOGNCLAPEEH; // 0x20
	private readonly Dictionary<JPDBJFHNJFB, EJFKEKKNFBP> HCHKBCGFDFE; // 0x28
	private readonly List<KeyValuePair<JPDBJFHNJFB, EJFKEKKNFBP>> KBGBPGMOALM; // 0x30
	private readonly KHLKEDMCOPM KLEECAHIMHL; // 0x38
	private bool OEDACCMKJBB; // 0x40
	private Coroutine EDKPKJFANKN; // 0x48
	private float ECIOBHENBOI; // 0x50
	private AsyncOperation AOGOCCLJFHE; // 0x58
	public bool IsUseSelfPosition; // 0x60

	// Methods

	// RVA: 0x6DBDAF0 Offset: 0x6DBDAF0 VA: 0x6DBDAF0
	public static UGCSubLevelStreamingControl Instance() { }

	// RVA: 0x6DBDCC0 Offset: 0x6DBDCC0 VA: 0x6DBDCC0
	private void OnEnable() { }

	// RVA: 0x6DBDE08 Offset: 0x6DBDE08 VA: 0x6DBDE08
	private void OnDisable() { }

	// RVA: 0x6DBDF50 Offset: 0x6DBDF50 VA: 0x6DBDF50
	private void OnDestroy() { }

	// RVA: 0x6DBE100 Offset: 0x6DBE100 VA: 0x6DBE100
	private void BJFJCNCPFEB(bool LECGLOKJGPI) { }

	// RVA: 0x6DBDEC0 Offset: 0x6DBDEC0 VA: 0x6DBDEC0
	private void GJOOHFHKCCI() { }

	// RVA: 0x6DBE280 Offset: 0x6DBE280 VA: 0x6DBE280
	public void AddUnloadCandidate(JPDBJFHNJFB IKICKEOGEHA, EJFKEKKNFBP DPIJCJGHMAE) { }

	// RVA: 0x6DBE49C Offset: 0x6DBE49C VA: 0x6DBE49C
	public static void RemoveUnloadCandidate(JPDBJFHNJFB IKICKEOGEHA) { }

	// RVA: 0x6DBE5C0 Offset: 0x6DBE5C0 VA: 0x6DBE5C0
	public void AddSubLevel(EJFKEKKNFBP DPIJCJGHMAE) { }

	// RVA: 0x6DBE704 Offset: 0x6DBE704 VA: 0x6DBE704
	public void RemoveSubLevel(EJFKEKKNFBP DPIJCJGHMAE) { }

	// RVA: 0x6DBEB98 Offset: 0x6DBEB98 VA: 0x6DBEB98
	private void Update() { }

	[IteratorStateMachine]
	// RVA: 0x6DBDD58 Offset: 0x6DBDD58 VA: 0x6DBDD58
	private IEnumerator PPLBBFEILBH() { }

	// RVA: 0x6DBEE90 Offset: 0x6DBEE90 VA: 0x6DBEE90
	private void NDJAFEPNFOL(MHJIIPOPKNI JPLPLLNOKHL, float JLGMIJBCINM, int NCLKNFFPJKJ) { }

	// RVA: 0x6DBF51C Offset: 0x6DBF51C VA: 0x6DBF51C
	private bool MHNOLHKAFGM(float JLGMIJBCINM, int NCLKNFFPJKJ) { }

	// RVA: 0x6DBF058 Offset: 0x6DBF058 VA: 0x6DBF058
	public int DestroyUnloadCandidates() { }

	// RVA: 0x6DBF8C4 Offset: 0x6DBF8C4 VA: 0x6DBF8C4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class CBKCAMLJFIE : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 37878
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public UGCSubLevelStreamingControl GNOIJAKDDPN; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x6DBEE64 Offset: 0x6DBEE64 VA: 0x6DBEE64
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x6DBFA40 Offset: 0x6DBFA40 VA: 0x6DBFA40 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6DBFA44 Offset: 0x6DBFA44 VA: 0x6DBFA44 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6DBFC40 Offset: 0x6DBFC40 VA: 0x6DBFC40 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6DBFC48 Offset: 0x6DBFC48 VA: 0x6DBFC48 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6DBFC88 Offset: 0x6DBFC88 VA: 0x6DBFC88 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
