// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public sealed class UGCReusableEntityPoolAutoRelease : MonoBehaviour // TypeDefIndex: 38552
{

	// Fields
	private UGCReusableEntityPoolManger m_PoolManager; // 0x20
	private UGCReusableEntityPoolKey m_Key; // 0x28
	private string m_EntityID; // 0x38
	private int m_LeaseVersion; // 0x40
	private Vector3 m_DefaultLocalScale; // 0x44
	private bool m_HasDefaultLocalScale; // 0x50
	private Action<UGCReusableEntityPoolAutoRelease> m_OnReleased; // 0x58
	private BaseGame m_ReleaseGame; // 0x60
	private uint m_ReleaseCallID; // 0x68

	// Methods

	// RVA: 0x7079B74 Offset: 0x7079B74 VA: 0x7079B74
	public void CaptureDefaultLocalScaleOnce() { }

	// RVA: 0x7079C74 Offset: 0x7079C74 VA: 0x7079C74
	private void CaptureDefaultLocalScale(Vector3 localScale) { }

	// RVA: 0x7079D18 Offset: 0x7079D18 VA: 0x7079D18
	public void RestoreDefaultLocalScale() { }

	// RVA: 0x7079DA8 Offset: 0x7079DA8 VA: 0x7079DA8
	public void PrepareTransformForPlayback(UGCLogicEntity entity, Transform parent, Vector3 position, Quaternion rotation) { }

	// RVA: 0x707956C Offset: 0x707956C VA: 0x707956C
	internal int Schedule(UGCReusableEntityPoolManger poolManager, UGCReusableEntityPoolKey key, string entityID, float delay, Action<UGCReusableEntityPoolAutoRelease> onReleased) { }

	// RVA: 0x70799D0 Offset: 0x70799D0 VA: 0x70799D0
	internal void TryRelease(int leaseVersion) { }

	// RVA: 0x7076A2C Offset: 0x7076A2C VA: 0x7076A2C
	internal void CancelLease() { }

	// RVA: 0x707A0A0 Offset: 0x707A0A0 VA: 0x707A0A0
	private void CancelScheduledRelease() { }

	// RVA: 0x707A11C Offset: 0x707A11C VA: 0x707A11C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass13_0 // TypeDefIndex: 38551
{

	// Fields
	public UGCReusableEntityPoolAutoRelease <>4__this; // 0x10
	public int version; // 0x18

	// Methods

	// RVA: 0x707A098 Offset: 0x707A098 VA: 0x707A098
	public void .ctor() { }

	// RVA: 0x707A18C Offset: 0x707A18C VA: 0x707A18C
	internal void <Schedule>b__0() { }
}
