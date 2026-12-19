// Dll : Assembly-CSharp.dll
// Namespace: COW
public class KMeansClustering // TypeDefIndex: 24359
{

	// Fields
	private int m_MaxIterations; // 0x10
	private float m_ConvergenceThreshold; // 0x14

	// Methods

	// RVA: 0x4377A20 Offset: 0x4377A20 VA: 0x4377A20
	public void SetMaxIterations(int maxIterations) { }

	// RVA: 0x4377A90 Offset: 0x4377A90 VA: 0x4377A90
	public void SetConvergenceThreshold(float threshold) { }

	// RVA: 0x4377B18 Offset: 0x4377B18 VA: 0x4377B18
	public KMeansClustering.ClusterResult Cluster(List<Vector2> points, int k) { }

	// RVA: 0x437B3F0 Offset: 0x437B3F0 VA: 0x437B3F0
	private void InitializeCentersKMeansPlusPlus(List<Vector2> points, Vector2[] centers) { }

	// RVA: 0x437B740 Offset: 0x437B740 VA: 0x437B740
	private int FindNearestCenter(Vector2 point, Vector2[] centers) { }

	// RVA: 0x437B908 Offset: 0x437B908 VA: 0x437B908
	private void UpdateCenters(List<Vector2> points, int[] assignments, Vector2[] centers) { }

	// RVA: 0x4377A08 Offset: 0x4377A08 VA: 0x4377A08
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ClusterResult // TypeDefIndex: 24358
{

	// Fields
	public Vector2[] centers; // 0x10
	public int[] assignments; // 0x18
	public int iterations; // 0x20
	public bool converged; // 0x24

	// Methods

	// RVA: 0x4379300 Offset: 0x4379300 VA: 0x4379300
	public void .ctor() { }
}
