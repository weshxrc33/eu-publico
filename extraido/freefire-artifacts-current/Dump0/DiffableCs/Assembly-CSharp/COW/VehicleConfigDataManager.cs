// Dll : Assembly-CSharp.dll
// Namespace: COW
public class VehicleConfigDataManager : SingletonModule<VehicleConfigDataManager> // TypeDefIndex: 12013
{

	// Fields
	public const bool CacheConfigs = true;
	private Dictionary<uint, VehicleConfigDataMap> m_Dic; // 0x18
	private uint m_CurrentDataId; // 0x20
	private VehicleConfigDataMap m_CurrentData; // 0x28
	private VehicleConfigDataMap m_DefaultData; // 0x30

	// Methods

	[IDTag(1)]
	// RVA: 0x50E2F14 Offset: 0x50E2F14 VA: 0x50E2F14
	public VehicleConfigData GetConfigData(uint mapId, uint modeId, int vehId) { }

	[IDTag(0)]
	// RVA: 0x50E3030 Offset: 0x50E3030 VA: 0x50E3030
	internal VehicleConfigDataMap GetConfigData(uint mapId, uint modeId) { }

	[IDTag(1)]
	// RVA: 0x50E3154 Offset: 0x50E3154 VA: 0x50E3154
	private VehicleConfigDataMap LoadAndStoreConfigData(uint id) { }

	// RVA: 0x50E33FC Offset: 0x50E33FC VA: 0x50E33FC
	private VehicleConfigDataMap LoadAndStoreDefaultConfigData() { }

	[IDTag(0)]
	// RVA: 0x50E34DC Offset: 0x50E34DC VA: 0x50E34DC
	private VehicleConfigDataMap LoadAndStoreConfigData(ResourceID resID) { }

	// RVA: 0x50E3984 Offset: 0x50E3984 VA: 0x50E3984
	public void Clear() { }

	// RVA: 0x50E3A08 Offset: 0x50E3A08 VA: 0x50E3A08 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x50E3A5C Offset: 0x50E3A5C VA: 0x50E3A5C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x50E3AB4 Offset: 0x50E3AB4 VA: 0x50E3AB4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 12012
{

	// Fields
	public static readonly VehicleConfigDataManager.<>c <>9; // 0x0
	public static ImporterFunc<double, float> <>9__9_0; // 0x8
	public static ImporterFunc<string, BoxCollider> <>9__9_1; // 0x10
	public static ImporterFunc<string, Vector3> <>9__9_2; // 0x18

	// Methods

	// RVA: 0x50E3B0C Offset: 0x50E3B0C VA: 0x50E3B0C
	private static void .cctor() { }

	// RVA: 0x50E3B70 Offset: 0x50E3B70 VA: 0x50E3B70
	public void .ctor() { }

	// RVA: 0x50E3B78 Offset: 0x50E3B78 VA: 0x50E3B78
	internal float <LoadAndStoreConfigData>b__9_0(double input) { }

	// RVA: 0x50E3C00 Offset: 0x50E3C00 VA: 0x50E3C00
	internal BoxCollider <LoadAndStoreConfigData>b__9_1(string input) { }

	// RVA: 0x50E3C08 Offset: 0x50E3C08 VA: 0x50E3C08
	internal Vector3 <LoadAndStoreConfigData>b__9_2(string input) { }
}
