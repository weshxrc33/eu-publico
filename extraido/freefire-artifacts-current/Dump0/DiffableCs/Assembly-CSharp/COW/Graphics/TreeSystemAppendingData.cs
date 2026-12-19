// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class TreeSystemAppendingData // TypeDefIndex: 32640
{

	// Fields
	private static int _TreeDataId; // 0x0
	public int m_treeDataId; // 0x10
	public string Name; // 0x18
	public List<TreeSystem.DistributionData> m_treeDistributionDataList; // 0x20
	public List<TreeSystem.DistributionData> m_shrubDistributionDataList; // 0x28
	public List<TreeSystem.DistributionData> m_distributionDataList; // 0x30
	public List<int> m_potentVisTreeList; // 0x38
	public List<int> m_foundPotentialGridList; // 0x40
	public Dictionary<int, TreeSystem.VegetationGridData> m_disGridTreeIDDict; // 0x48
	public List<int> m_potentVisShadowTreeList; // 0x50
	public List<int> m_visTreeGroupLOD0List; // 0x58
	public List<int> m_visTreeGroupLOD1List; // 0x60
	public List<int> m_visTreeGroupShadowList; // 0x68
	public List<int> m_visTreeGroupFarList; // 0x70
	public Dictionary<int, List<int>> m_treeGroupLOD0Dict; // 0x78
	public Dictionary<int, List<int>> m_treeGroupLOD1Dict; // 0x80
	public Dictionary<int, List<int>> m_treeGroupShadowDict; // 0x88
	public List<TreeSystem.SimulationData> m_simulationDataList; // 0x90
	public List<TreeSystem.BushGroupInfo> m_visBushGroupLOD0List; // 0x98
	public List<TreeSystem.BushGroupInfo> m_visBushGroupLOD1List; // 0xA0
	public List<TreeSystem.TreeGroupData> m_visibleTreeGroupList; // 0xA8
	public List<TreeSystem.TreeGroupData> m_visibleShadowTreeGroupList; // 0xB0
	public List<TreeSystem.BushGroupInfo> m_freeGroupInoList; // 0xB8
	public List<TreeSystem.BushGroupInfo> m_usedGroupInoList; // 0xC0
	public const int m_treeGroupMax = 7000;
	public int m_treeGroupLowTotal; // 0xC8
	public List<short> m_newTreeList; // 0xD0
	public short[] m_allTreeArray; // 0xD8
	public object[] m_visTreePosID; // 0xE0
	public List<Vector3> m_treeGroupLowVertsTmp; // 0xE8
	public List<Vector3> m_treeGroupLowPSVertsTmp; // 0xF0
	public List<Vector2> m_treeGroupLowUVsTmp; // 0xF8
	public List<Vector2> m_treeGroupLowPSUVsTmp; // 0x100
	public Mesh m_treeGroupLowMesh; // 0x108
	public Mesh m_treeGroupLowPSMesh; // 0x110
	public int[] m_treeGroupLowIndices; // 0x118
	public int[] m_treeGroupLowPSIndices; // 0x120
	public int m_curTreeGroupNum; // 0x128
	public int m_curShadowTreeGroupNum; // 0x12C
	public int m_curTreeInstancingNum; // 0x130
	public int m_curShadowTreeInstancingNum; // 0x134
	public int m_curBillboardTreeInstancingNum; // 0x138
	public int m_curPSBillboardTreeInstancingNum; // 0x13C
	public List<TreeSystem.TreeInstanceData> m_visibleTreeInstanceList; // 0x140
	public List<TreeSystem.TreeInstanceData> m_visibleShadowTreeInstanceList; // 0x148
	public int m_tmpVisCount; // 0x150
	public int m_tmpVisTreeID; // 0x154
	public int m_treeTypeBias; // 0x158
	public bool m_isRecalculateBound; // 0x15C
	public bool m_HasShrub; // 0x15D
	public bool m_HasTree; // 0x15E

	// Methods

	// RVA: 0x56B0D04 Offset: 0x56B0D04 VA: 0x56B0D04
	public void .ctor(string name) { }

	// RVA: 0x56B13BC Offset: 0x56B13BC VA: 0x56B13BC
	public void ReleaseData() { }

	// RVA: 0x56B17E8 Offset: 0x56B17E8 VA: 0x56B17E8
	public void CleanTree() { }

	// RVA: 0x56B1890 Offset: 0x56B1890 VA: 0x56B1890
	public void CleanShrub() { }

	// RVA: 0x56B1938 Offset: 0x56B1938 VA: 0x56B1938
	public void AddTree(TreeSystem.DistributionData tree) { }

	// RVA: 0x56B1A40 Offset: 0x56B1A40 VA: 0x56B1A40
	public void AddShrub(TreeSystem.DistributionData shrub) { }

	// RVA: 0x56B1B5C Offset: 0x56B1B5C VA: 0x56B1B5C
	public void RefreshData() { }
}
