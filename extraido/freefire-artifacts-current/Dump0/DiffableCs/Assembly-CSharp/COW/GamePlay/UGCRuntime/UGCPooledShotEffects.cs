// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
internal sealed class UGCPooledShotEffects // TypeDefIndex: 38550
{

	// Fields
	private readonly Dictionary<UGCReusableEntityPoolAutoRelease, int> m_Leases; // 0x10
	private readonly Action<UGCReusableEntityPoolAutoRelease> m_ForgetLease; // 0x18
	[CompilerGenerated]
	private int <RequestVersion>k__BackingField; // 0x20

	// Properties
	public int RequestVersion { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x707908C Offset: 0x707908C VA: 0x707908C
	public int get_RequestVersion() { }

	[CompilerGenerated]
	// RVA: 0x7079094 Offset: 0x7079094 VA: 0x7079094
	private void set_RequestVersion(int value) { }

	// RVA: 0x707909C Offset: 0x707909C VA: 0x707909C
	public void .ctor() { }

	// RVA: 0x7079184 Offset: 0x7079184 VA: 0x7079184
	public void PlayAndTrack(UGCReusableEntityPoolManger pool, UGCReusableEntityPoolKey key, string entityID, GameObject instance, float lifetime, int requestVersion) { }

	// RVA: 0x7079450 Offset: 0x7079450 VA: 0x7079450
	public void Track(UGCReusableEntityPoolAutoRelease instance, UGCReusableEntityPoolManger pool, UGCReusableEntityPoolKey key, string entityID, float lifetime) { }

	// RVA: 0x7079798 Offset: 0x7079798 VA: 0x7079798
	public void Clear() { }

	// RVA: 0x7079ACC Offset: 0x7079ACC VA: 0x7079ACC
	private void ForgetLease(UGCReusableEntityPoolAutoRelease instance) { }
}
