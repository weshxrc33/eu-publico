// Dll : Assembly-CSharp.dll
// Namespace: COW
public class EvoGunUpgradeCostData // TypeDefIndex: 25151
{

	// Fields
	public EvoGunUpgradeCostState State; // 0x10
	public uint RequiredCount; // 0x14
	public uint DedicatedTokenItemId; // 0x18
	public uint GeneralTokenItemId; // 0x1C
	public ulong DedicatedTokenCount; // 0x20
	public ulong GeneralTokenCount; // 0x28
	public ulong TotalTokenCount; // 0x30
	public ResourceID DedicatedTokenIcon; // 0x38
	public ResourceID GeneralTokenIcon; // 0x3C

	// Properties
	public bool IsValid { get; }
	public bool IsMaxLevel { get; }
	public bool HasEnough { get; }
	public bool HasGeneralToken { get; }

	// Methods

	// RVA: 0x45C3EB8 Offset: 0x45C3EB8 VA: 0x45C3EB8
	public bool get_IsValid() { }

	// RVA: 0x45C3F20 Offset: 0x45C3F20 VA: 0x45C3F20
	public bool get_IsMaxLevel() { }

	// RVA: 0x45C3F88 Offset: 0x45C3F88 VA: 0x45C3F88
	public bool get_HasEnough() { }

	// RVA: 0x45C3FFC Offset: 0x45C3FFC VA: 0x45C3FFC
	public bool get_HasGeneralToken() { }

	// RVA: 0x45C4064 Offset: 0x45C4064 VA: 0x45C4064
	public void .ctor() { }
}
