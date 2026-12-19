// Dll : Assembly-CSharp.dll
// Namespace: 
[RequireComponent]
public class LevelPickupSupply : MonoBehaviour // TypeDefIndex: 164
{

	// Fields
	public uint m_RoundID; // 0x20
	public uint m_SubRoundID; // 0x24
	public List<LevelPickupSupply.SupplyInfo> m_SupplyInfos; // 0x28

	// Methods

	// RVA: 0x15579BC Offset: 0x15579BC VA: 0x15579BC
	private void Start() { }

	// RVA: 0x15579E4 Offset: 0x15579E4 VA: 0x15579E4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class SupplyInfo // TypeDefIndex: 163
{

	// Fields
	public uint m_ItemID; // 0x10
	public uint m_ItemNum; // 0x14

	// Methods

	// RVA: 0x15579EC Offset: 0x15579EC VA: 0x15579EC
	public void .ctor() { }
}
