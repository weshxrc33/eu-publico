// Dll : Assembly-CSharp.dll
// Namespace: COW.DynamicPVS
public class Indexer // TypeDefIndex: 32172
{

	// Fields
	private SerializeData m_SerializeData; // 0x10
	private float m_InvPortalSize; // 0x18
	private List<int> m_TempIndices; // 0x20
	private int m_CurBakerPortalIndex; // 0x28

	// Properties
	public bool IsValid { get; }

	// Methods

	// RVA: 0x5539D5C Offset: 0x5539D5C VA: 0x5539D5C
	public bool get_IsValid() { }

	// RVA: 0x5538A8C Offset: 0x5538A8C VA: 0x5538A8C
	public void Init() { }

	// RVA: 0x553A288 Offset: 0x553A288 VA: 0x553A288
	public void Clear() { }

	// RVA: 0x5539658 Offset: 0x5539658 VA: 0x5539658
	public void SetSerializeData(SerializeData serializeData) { }

	// RVA: 0x553A334 Offset: 0x553A334 VA: 0x553A334
	public bool QueryPortalIndices(Vector3 boundsCenter, float boundsSize, int maxYCount, Bounds aabbBounds, ref List<int> indices, float minGrundHeight = -340282350000000000000000000000000000000, float maxGrundHeight = -340282350000000000000000000000000000000) { }

	// RVA: 0x553A734 Offset: 0x553A734 VA: 0x553A734
	public bool QueryPortalIndex(Vector3 boundsCenter, float boundsSize, int maxYCount, Vector3 position, out int index, float grundHeight = -340282350000000000000000000000000000000) { }

	// RVA: 0x553A9A8 Offset: 0x553A9A8 VA: 0x553A9A8
	public bool QueryGroundHeight(Vector3 portalCenter, out float groundHeight) { }

	// RVA: 0x553AB58 Offset: 0x553AB58 VA: 0x553AB58
	public bool QueryPortalVisibilities(int bakerPortalIndex, int targetPortalIndex) { }

	// RVA: 0x5539BE0 Offset: 0x5539BE0 VA: 0x5539BE0
	public bool UpdateCameraPosition(Vector3 cameraPosition) { }

	[IDTag(0)]
	// RVA: 0x5539DC4 Offset: 0x5539DC4 VA: 0x5539DC4
	public bool QueryVisible(Vector3 targetPosition) { }

	[IDTag(1)]
	// RVA: 0x5539EF4 Offset: 0x5539EF4 VA: 0x5539EF4
	public bool QueryVisible(Bounds aabbBounds, float ignoreGroundHeight = 0) { }

	// RVA: 0x5538A7C Offset: 0x5538A7C VA: 0x5538A7C
	public void .ctor() { }
}
