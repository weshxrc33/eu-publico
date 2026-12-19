// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SceneEditSlotUnlockManager : SingletonModule<SceneEditSlotUnlockManager> // TypeDefIndex: 11864
{

	// Fields
	private Dictionary<uint, SceneEditSlotUnlockConfigData> m_SlotUnlockDic; // 0x18
	private uint m_MaxSlotID; // 0x20

	// Methods

	// RVA: 0x500F634 Offset: 0x500F634 VA: 0x500F634 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x500F8B8 Offset: 0x500F8B8 VA: 0x500F8B8
	public uint GetMaxSlotCnt() { }

	// RVA: 0x500F910 Offset: 0x500F910 VA: 0x500F910
	public SceneEditSlotUnlockConfigData GetSlotUnlcokDataBySlotID(uint slotID) { }

	// RVA: 0x500F9D4 Offset: 0x500F9D4 VA: 0x500F9D4 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x500FA5C Offset: 0x500FA5C VA: 0x500FA5C
	public void .ctor() { }
}
