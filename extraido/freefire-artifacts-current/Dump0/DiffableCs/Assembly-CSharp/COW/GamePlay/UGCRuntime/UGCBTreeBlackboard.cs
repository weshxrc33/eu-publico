// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCBTreeBlackboard : TBTWorkingData, IUGCBTreeBlackboard // TypeDefIndex: 38434
{

	// Fields
	private readonly UGCRuntime m_UGCRuntime; // 0x18
	private readonly Dictionary<string, UGCSimpleValue> m_Values; // 0x20
	private string m_TreeAttachableEntityID; // 0x28

	// Methods

	// RVA: 0x6FE0500 Offset: 0x6FE0500 VA: 0x6FE0500
	public void .ctor(UGCRuntime runtime) { }

	// RVA: 0x6FE0658 Offset: 0x6FE0658 VA: 0x6FE0658
	public UGCRuntime GetUGCRuntime() { }

	// RVA: 0x6FE05A8 Offset: 0x6FE05A8 VA: 0x6FE05A8 Slot: 4
	public void SetTreeAttachableEntityID(string entityID) { }

	// RVA: 0x6FDFE24 Offset: 0x6FDFE24 VA: 0x6FDFE24 Slot: 5
	public void SetValue(string key, object value) { }

	// RVA: 0x6FE0034 Offset: 0x6FE0034 VA: 0x6FE0034 Slot: 6
	public IUGCValue GetValue(string key) { }

	// RVA: 0x6FE06B8 Offset: 0x6FE06B8 VA: 0x6FE06B8
	public string GetTreeAttachableEntityID() { }
}
