// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BRMatchReviewMapObjectRenderer // TypeDefIndex: 16061
{

	// Fields
	private Transform m_MapPanel; // 0x10
	private Transform m_Container; // 0x18
	private GameObject m_IconPrefab; // 0x20
	private UIMapUtil.MapOffsetContext m_MapOffsetContext; // 0x28
	private bool m_Initialized; // 0x30
	private readonly List<BRMatchReviewMapObjectRenderer.IconEntry> m_AllIcons; // 0x38
	private readonly Dictionary<uint, bool> m_LegendOnState; // 0x40
	private long m_LastUpdateMs; // 0x48
	private Vector3 m_IconScale; // 0x50
	private float m_BaseScale; // 0x5C

	// Methods

	// RVA: 0x1BFC620 Offset: 0x1BFC620 VA: 0x1BFC620
	public void Init(Transform mapPanel, UIMapUtil.MapOffsetContext mapOffsetContext, GameObject iconPrefab) { }

	// RVA: 0x1BFCB44 Offset: 0x1BFCB44 VA: 0x1BFCB44
	public void SetData(List<JOMMKIDBGDJ> allMapObjects, HashSet<uint> myTeamPlayerIds) { }

	// RVA: 0x1BFD644 Offset: 0x1BFD644 VA: 0x1BFD644
	public void UpdateToTime(float currentTimeMs) { }

	// RVA: 0x1BFD86C Offset: 0x1BFD86C VA: 0x1BFD86C
	public void SetIconScale(Vector3 scale) { }

	// RVA: 0x1BFDABC Offset: 0x1BFDABC VA: 0x1BFDABC
	public void SetBaseScale(float baseScale) { }

	// RVA: 0x1BFD8FC Offset: 0x1BFD8FC VA: 0x1BFD8FC
	private void ApplyScaleToAllIcons() { }

	// RVA: 0x1BFDB44 Offset: 0x1BFDB44 VA: 0x1BFDB44
	private Vector3 GetFinalIconScale() { }

	// RVA: 0x1BFDBAC Offset: 0x1BFDBAC VA: 0x1BFDBAC
	public void SetTypeVisible(EBRMatchReviewLegendType type, bool legendOn) { }

	// RVA: 0x1BFDD88 Offset: 0x1BFDD88 VA: 0x1BFDD88
	public void Reset() { }

	// RVA: 0x1BFC9EC Offset: 0x1BFC9EC VA: 0x1BFC9EC
	private void DestroyContainer() { }

	// RVA: 0x1BFCF8C Offset: 0x1BFCF8C VA: 0x1BFCF8C
	public void ClearAll() { }

	// RVA: 0x1BFD1BC Offset: 0x1BFD1BC VA: 0x1BFD1BC
	private static long ComputeFirstTeamInteractionMs(List<LPICNMIHAOM> interactions, HashSet<uint> myTeamPlayerIds) { }

	// RVA: 0x1BFD318 Offset: 0x1BFD318 VA: 0x1BFD318
	private GameObject InstantiateIcon(JOMMKIDBGDJ mapObj, EBRMatchReviewLegendType legendType) { }

	// RVA: 0x1BFD158 Offset: 0x1BFD158 VA: 0x1BFD158
	private static EBRMatchReviewLegendType MapObjectTypeToLegendType(PMOLPJDDPOF objType) { }

	// RVA: 0x1BFDE80 Offset: 0x1BFDE80 VA: 0x1BFDE80
	private static string GetIconSpriteName(EBRMatchReviewLegendType type) { }

	// RVA: 0x1BFDFB8 Offset: 0x1BFDFB8 VA: 0x1BFDFB8
	private Vector2 WorldIntToLocalPos(int worldIntX, int worldIntZ) { }

	// RVA: 0x1BFE124 Offset: 0x1BFE124 VA: 0x1BFE124
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class IconEntry // TypeDefIndex: 16060
{

	// Fields
	public GameObject Go; // 0x10
	public EBRMatchReviewLegendType LegendType; // 0x18
	public long FirstTeamInteractedMs; // 0x20

	// Methods

	// RVA: 0x1BFD63C Offset: 0x1BFD63C VA: 0x1BFD63C
	public void .ctor() { }
}
