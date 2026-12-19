// Dll : Assembly-CSharp.dll
// Namespace: 
public class SampleCachedPointsData : ScriptableObject // TypeDefIndex: 757
{

	// Fields
	public SampleCachedPointsData.PointInfo[] Points; // 0x18
	[HideInInspector]
	public int Num; // 0x20

	// Methods

	// RVA: 0x6FAFB00 Offset: 0x6FAFB00 VA: 0x6FAFB00
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public struct PointInfo // TypeDefIndex: 756
{

	// Fields
	public Vector3 Pos; // 0x0
	public Vector3 Normal; // 0xC
}
