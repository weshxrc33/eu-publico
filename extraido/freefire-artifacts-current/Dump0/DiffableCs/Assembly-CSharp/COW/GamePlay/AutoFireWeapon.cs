// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class AutoFireWeapon : Entity // TypeDefIndex: 35245
{

	// Fields
	private AutoFireWeaponData CPCMHOOEHPD; // 0x68
	private GameObject BACAOLJPCMO; // 0x70
	public Transform FirePointTF; // 0x78
	private bool HAJELJGKIMF; // 0x80
	private ResourceID NHANOAMMAIJ; // 0x84
	private float LJCFJFIPGAP; // 0x88

	// Methods

	// RVA: 0x61E47D8 Offset: 0x61E47D8 VA: 0x61E47D8 Slot: 20
	protected override void OnStart() { }

	// RVA: 0x61E4D94 Offset: 0x61E4D94 VA: 0x61E4D94 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x61E4EA0 Offset: 0x61E4EA0 VA: 0x61E4EA0
	private void OnEnable() { }

	[IteratorStateMachine]
	// RVA: 0x61E4F28 Offset: 0x61E4F28 VA: 0x61E4F28
	private IEnumerator POIAJMPDKCL() { }

	// RVA: 0x61E5004 Offset: 0x61E5004 VA: 0x61E5004
	private void CEDEMFIHLBM(Vector3 KKHOIHAMJDL) { }

	// RVA: 0x61E5200 Offset: 0x61E5200 VA: 0x61E5200
	private void GBOMNDBAAIE(GameObject HKBMIODMIJF, Vector3 KBCGOIADFAF, Vector3 OCNLEDJNJAE) { }

	// RVA: 0x61E549C Offset: 0x61E549C VA: 0x61E549C
	private void GKANDOPPLJN(ref RaycastHit KGJPNLJMKJA, JNHPMNJDKEN IEFKFCPGDGH) { }

	// RVA: 0x61E55D8 Offset: 0x61E55D8 VA: 0x61E55D8
	private void MMEPDPINDDH(Vector3 KBCGOIADFAF, Player OABMMPHJHLI) { }

	// RVA: 0x61E5B98 Offset: 0x61E5B98 VA: 0x61E5B98
	public AutoFireWeaponData GetData() { }

	// RVA: 0x61E5BF8 Offset: 0x61E5BF8 VA: 0x61E5BF8
	public void SetGameStart(bool JBIJFIGOFMH) { }

	// RVA: 0x61E5C60 Offset: 0x61E5C60 VA: 0x61E5C60
	public void .ctor() { }

	// RVA: 0x61E5CF8 Offset: 0x61E5CF8 VA: 0x61E5CF8
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x61E5D00 Offset: 0x61E5D00 VA: 0x61E5D00
	public void <>iFixBaseProxy_OnOnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class NCFOLNELFDN : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 35244
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public AutoFireWeapon GNOIJAKDDPN; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x61E4FD8 Offset: 0x61E4FD8 VA: 0x61E4FD8
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x61E5D08 Offset: 0x61E5D08 VA: 0x61E5D08 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x61E5D0C Offset: 0x61E5D0C VA: 0x61E5D0C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x61E5EF8 Offset: 0x61E5EF8 VA: 0x61E5EF8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x61E5F00 Offset: 0x61E5F00 VA: 0x61E5F00 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x61E5F40 Offset: 0x61E5F40 VA: 0x61E5F40 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
