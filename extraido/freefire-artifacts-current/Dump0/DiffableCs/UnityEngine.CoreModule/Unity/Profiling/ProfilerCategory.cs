// Dll : UnityEngine.CoreModule.dll
// Namespace: Unity.Profiling
[IsReadOnly]
[UsedByNativeCode]
public struct ProfilerCategory // TypeDefIndex: 42138
{

	// Fields
	private readonly ushort m_CategoryId; // 0x0

	// Properties
	public string Name { get; }
	public static ProfilerCategory Render { get; }
	public static ProfilerCategory Physics { get; }

	// Methods

	// RVA: 0x8D3BD18 Offset: 0x8D3BD18 VA: 0x8D3BD18
	internal void .ctor(ushort category) { }

	// RVA: 0x8D3BD28 Offset: 0x8D3BD28 VA: 0x8D3BD28
	public string get_Name() { }

	// RVA: 0x8D3BFF0 Offset: 0x8D3BFF0 VA: 0x8D3BFF0 Slot: 3
	public override string ToString() { }

	// RVA: 0x8D3C110 Offset: 0x8D3C110 VA: 0x8D3C110
	public static ProfilerCategory get_Render() { }

	// RVA: 0x8D3C118 Offset: 0x8D3C118 VA: 0x8D3C118
	public static ProfilerCategory get_Physics() { }
}
