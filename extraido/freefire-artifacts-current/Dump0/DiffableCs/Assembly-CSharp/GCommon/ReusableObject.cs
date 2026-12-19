// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ReusableObject : MonoBehaviour // TypeDefIndex: 39278
{

	// Fields
	private ResourceID _ResID; // 0x20
	private uint m_DelayCallTicket; // 0x24
	private Action m_DoRecycle; // 0x28
	[CompilerGenerated]
	private IReusableObjectOwner <OwnerEntity>k__BackingField; // 0x30
	private bool m_IsInPool; // 0x38
	private Action m_ReleaseSuccess; // 0x40

	// Properties
	public ResourceID ResID { get; set; }
	public IReusableObjectOwner OwnerEntity { get; set; }
	public bool IsInPool { get; }

	// Methods

	// RVA: 0x72A5244 Offset: 0x72A5244 VA: 0x72A5244
	public ResourceID get_ResID() { }

	// RVA: 0x72A524C Offset: 0x72A524C VA: 0x72A524C
	public void set_ResID(ResourceID value) { }

	[CompilerGenerated]
	// RVA: 0x72A5254 Offset: 0x72A5254 VA: 0x72A5254
	public IReusableObjectOwner get_OwnerEntity() { }

	[CompilerGenerated]
	// RVA: 0x72A525C Offset: 0x72A525C VA: 0x72A525C
	public void set_OwnerEntity(IReusableObjectOwner value) { }

	// RVA: 0x72A5264 Offset: 0x72A5264 VA: 0x72A5264
	public bool get_IsInPool() { }

	// RVA: 0x72A526C Offset: 0x72A526C VA: 0x72A526C Slot: 3
	public override string ToString() { }

	// RVA: 0x72A53D4 Offset: 0x72A53D4 VA: 0x72A53D4 Slot: 4
	public virtual void Prepare() { }

	// RVA: 0x72A53DC Offset: 0x72A53DC VA: 0x72A53DC
	public void Recycle(float delayTime = 0) { }

	// RVA: 0x72A5634 Offset: 0x72A5634 VA: 0x72A5634
	public void TemporyStopUsing() { }

	// RVA: 0x72A5868 Offset: 0x72A5868 VA: 0x72A5868
	public void OnDestroy() { }

	// RVA: 0x72A595C Offset: 0x72A595C VA: 0x72A595C Slot: 5
	protected virtual void DoRecycle() { }

	// RVA: 0x72A5C80 Offset: 0x72A5C80 VA: 0x72A5C80
	public void BindReleaseSuccessCallback(Action recycleSuccess) { }

	// RVA: 0x72A5DAC Offset: 0x72A5DAC VA: 0x72A5DAC
	public void AddReleaseSuccessCallback(Action recycleSuccess) { }

	// RVA: 0x72A5E7C Offset: 0x72A5E7C VA: 0x72A5E7C
	public void UnbindReleaseSuccessCallback() { }

	// RVA: 0x72A581C Offset: 0x72A581C VA: 0x72A581C
	private void NotifyReleaseSuccess() { }

	// RVA: 0x72A5E88 Offset: 0x72A5E88 VA: 0x72A5E88
	public void .ctor() { }
}
