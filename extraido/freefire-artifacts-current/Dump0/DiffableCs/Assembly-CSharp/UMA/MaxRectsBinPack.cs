// Dll : Assembly-CSharp.dll
// Namespace: UMA
public class MaxRectsBinPack // TypeDefIndex: 1088
{

	// Fields
	public int binWidth; // 0x10
	public int binHeight; // 0x14
	public bool allowRotations; // 0x18
	public List<Rect> usedRectangles; // 0x20
	public List<Rect> freeRectangles; // 0x28

	// Methods

	// RVA: 0x18B5F20 Offset: 0x18B5F20 VA: 0x18B5F20
	public void .ctor(int width, int height, bool rotations) { }

	// RVA: 0x18B6000 Offset: 0x18B6000 VA: 0x18B6000
	public void Init(int width, int height, bool rotations) { }

	// RVA: 0x18B61DC Offset: 0x18B61DC VA: 0x18B61DC
	public Rect Insert(int width, int height, MaxRectsBinPack.FreeRectChoiceHeuristic method) { }

	// RVA: 0x18B7B38 Offset: 0x18B7B38 VA: 0x18B7B38
	public void Insert(List<Rect> rects, List<Rect> dst, MaxRectsBinPack.FreeRectChoiceHeuristic method) { }

	// RVA: 0x18B7EE4 Offset: 0x18B7EE4 VA: 0x18B7EE4
	private void PlaceRect(Rect node) { }

	// RVA: 0x18B7DE8 Offset: 0x18B7DE8 VA: 0x18B7DE8
	private Rect ScoreRect(int width, int height, MaxRectsBinPack.FreeRectChoiceHeuristic method, ref int score1, ref int score2) { }

	// RVA: 0x18B80A4 Offset: 0x18B80A4 VA: 0x18B80A4
	public float Occupancy() { }

	// RVA: 0x18B68D0 Offset: 0x18B68D0 VA: 0x18B68D0
	private Rect FindPositionForNewNodeBottomLeft(int width, int height, ref int bestY, ref int bestX) { }

	// RVA: 0x18B64B0 Offset: 0x18B64B0 VA: 0x18B64B0
	private Rect FindPositionForNewNodeBestShortSideFit(int width, int height, ref int bestShortSideFit, ref int bestLongSideFit) { }

	// RVA: 0x18B6ECC Offset: 0x18B6ECC VA: 0x18B6ECC
	private Rect FindPositionForNewNodeBestLongSideFit(int width, int height, ref int bestShortSideFit, ref int bestLongSideFit) { }

	// RVA: 0x18B72EC Offset: 0x18B72EC VA: 0x18B72EC
	private Rect FindPositionForNewNodeBestAreaFit(int width, int height, ref int bestAreaFit, ref int bestShortSideFit) { }

	// RVA: 0x18B8194 Offset: 0x18B8194 VA: 0x18B8194
	private int CommonIntervalLength(int i1start, int i1end, int i2start, int i2end) { }

	// RVA: 0x18B81BC Offset: 0x18B81BC VA: 0x18B81BC
	private int ContactPointScoreNode(int x, int y, int width, int height) { }

	// RVA: 0x18B6BCC Offset: 0x18B6BCC VA: 0x18B6BCC
	private Rect FindPositionForNewNodeContactPoint(int width, int height, ref int bestContactScore) { }

	// RVA: 0x18B77B4 Offset: 0x18B77B4 VA: 0x18B77B4
	private bool SplitFreeNode(Rect freeNode, ref Rect usedNode) { }

	// RVA: 0x18B797C Offset: 0x18B797C VA: 0x18B797C
	private void PruneFreeList() { }

	// RVA: 0x18B84B8 Offset: 0x18B84B8 VA: 0x18B84B8
	private bool IsContainedIn(Rect a, Rect b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum FreeRectChoiceHeuristic // TypeDefIndex: 1087
{

	// Fields
	public int value__; // 0x0
	public const MaxRectsBinPack.FreeRectChoiceHeuristic RectBestShortSideFit = 0;
	public const MaxRectsBinPack.FreeRectChoiceHeuristic RectBestLongSideFit = 1;
	public const MaxRectsBinPack.FreeRectChoiceHeuristic RectBestAreaFit = 2;
	public const MaxRectsBinPack.FreeRectChoiceHeuristic RectBottomLeftRule = 3;
	public const MaxRectsBinPack.FreeRectChoiceHeuristic RectContactPointRule = 4;
}
