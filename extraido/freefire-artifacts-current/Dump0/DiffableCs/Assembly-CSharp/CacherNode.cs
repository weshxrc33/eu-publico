// Dll : Assembly-CSharp.dll
// Namespace: 
public class CacherNode // TypeDefIndex: 45
{

	// Fields
	public ResourceID m_Rid; // 0x10
	public ResourceManager.LoadPriority m_Priority; // 0x14
	public uint m_Ticket; // 0x18
	public bool m_Preload; // 0x1C
	public int m_InstCount; // 0x20
	public List<int> m_Referencer; // 0x28

	// Methods

	// RVA: 0x153EFEC Offset: 0x153EFEC VA: 0x153EFEC
	public void Reset() { }

	// RVA: 0x153F094 Offset: 0x153F094 VA: 0x153F094
	public void AddReferencer(int insId) { }

	// RVA: 0x153F188 Offset: 0x153F188 VA: 0x153F188
	public void RemoveReferencer(int insId) { }

	// RVA: 0x153F1EC Offset: 0x153F1EC VA: 0x153F1EC
	public bool IsReferenced() { }

	// RVA: 0x153F240 Offset: 0x153F240 VA: 0x153F240
	public void .ctor() { }
}
