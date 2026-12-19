// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ObjectPoolRepository : Singleton<ObjectPoolRepository> // TypeDefIndex: 39432
{

	// Fields
	private List<PoolWrapper> mRepositories; // 0x10
	private bool m_EnablePool; // 0x18
	[CompilerGenerated]
	private bool <bRunTime>k__BackingField; // 0x19

	// Properties
	public bool EnablePool { get; }
	public bool bRunTime { get; set; }

	// Methods

	// RVA: 0x7308A64 Offset: 0x7308A64 VA: 0x7308A64
	public bool get_EnablePool() { }

	[CompilerGenerated]
	// RVA: 0x7308A6C Offset: 0x7308A6C VA: 0x7308A6C
	public bool get_bRunTime() { }

	[CompilerGenerated]
	// RVA: 0x7308A74 Offset: 0x7308A74 VA: 0x7308A74
	private void set_bRunTime(bool value) { }

	// RVA: 0x7308A7C Offset: 0x7308A7C VA: 0x7308A7C Slot: 4
	public override void Init() { }

	// RVA: 0x7308D3C Offset: 0x7308D3C VA: 0x7308D3C
	private void InitAllObjectPoolType() { }

	// RVA: -1 Offset: -1
	public void EnsureRegistered<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7976B18 Offset: 0x7976B18 VA: 0x7976B18
	|-ObjectPoolRepository.EnsureRegistered<object>
	*/

	// RVA: 0x730930C Offset: 0x730930C VA: 0x730930C
	public void ClearAll(bool clearRef = true) { }

	// RVA: 0x7309530 Offset: 0x7309530 VA: 0x7309530
	public void ClearUnUsed() { }

	// RVA: 0x7309528 Offset: 0x7309528 VA: 0x7309528
	public void SetRuntimeFlag(bool InbRunTime) { }

	// RVA: 0x7309704 Offset: 0x7309704 VA: 0x7309704
	public IObjectPool GetPool(int InClassID) { }

	// RVA: 0x7309844 Offset: 0x7309844 VA: 0x7309844
	public void .ctor() { }
}
