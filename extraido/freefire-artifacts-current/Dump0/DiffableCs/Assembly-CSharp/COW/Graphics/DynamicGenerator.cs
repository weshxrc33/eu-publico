// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class DynamicGenerator : MonoBehaviour // TypeDefIndex: 32548
{

	// Fields
	public DynamicGenerator.GeneratorType m_type; // 0x20
	public bool m_streamCollider; // 0x24
	public bool m_isExclude; // 0x25

	// Methods

	// RVA: 0x5638598 Offset: 0x5638598 VA: 0x5638598
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum GeneratorType // TypeDefIndex: 32547
{

	// Fields
	public int value__; // 0x0
	public const DynamicGenerator.GeneratorType Type_Generic = 0;
	public const DynamicGenerator.GeneratorType Type_Grass = 1;
	public const DynamicGenerator.GeneratorType Type_Tree = 2;
	public const DynamicGenerator.GeneratorType Type_Stone = 3;
	public const DynamicGenerator.GeneratorType Type_Billboard = 4;
	public const DynamicGenerator.GeneratorType Type_StaticEnv = 5;
	public const DynamicGenerator.GeneratorType Type_Pumpkin = 6;
	public const DynamicGenerator.GeneratorType Type_Total = 7;
}
