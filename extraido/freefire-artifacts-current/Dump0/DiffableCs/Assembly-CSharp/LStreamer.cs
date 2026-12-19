// Dll : Assembly-CSharp.dll
// Namespace: 
[DefaultMember("Item")]
public class LStreamer // TypeDefIndex: 693
{

	// Fields
	public const int TileRangeY = 5000;
	public const int InValidTile = -1;
	public int TileExtend; // 0x10
	public int MapHeight; // 0x14
	public int MapWidth; // 0x18
	public int TileSizeX; // 0x1C
	public int TileSizeY; // 0x20
	public int TileSizeZ; // 0x24
	public int TileIndexMax_X; // 0x28
	public int TileIndexMax_Y; // 0x2C
	public int TileIndexMax_Z; // 0x30
	public int TileCountX; // 0x34
	public int TileCountY; // 0x38
	public int TileCountZ; // 0x3C
	public Vector3 TileOrigin; // 0x40
	public LStreamer.Tile[] Tiles; // 0x50
	public StreamerType StreamerType; // 0x58
	private LStreamer.Coordinate m_LastCoord; // 0x5C
	public List<LEntity> DynamicLEntitys; // 0x68
	private int m_DynamicCallBackCount; // 0x70
	private int m_StaticCallBackCount; // 0x74
	private HashSet<LStreamer.Tile> m_LastTiles; // 0x78
	private HashSet<LStreamer.Tile> m_LastSmallTiles; // 0x80
	private HashSet<LStreamer.Tile> m_CurTiles; // 0x88
	private HashSet<LStreamer.Tile> m_CurSmallTiles; // 0x90
	private HashSet<LStreamer.Tile> m_ProcessTiles; // 0x98
	private IEnumerator m_StaticFCO; // 0xA0
	private Vector3 m_StaticMin; // 0xA8
	private Vector3 m_StaticMax; // 0xB4
	private FTimer m_Timer; // 0xC0

	// Properties
	public LStreamer.Tile Item { get; }

	// Methods

	// RVA: 0x62B7DA0 Offset: 0x62B7DA0 VA: 0x62B7DA0
	public LStreamer.Tile get_Item(int tileIndex) { }

	// RVA: 0x62B7EB8 Offset: 0x62B7EB8 VA: 0x62B7EB8
	public void InitLStreamer(StreamerType streamerType, Vector3 tileOrigin, Vector3 mapSize, int _TileSizeX, int _TileSizeZ) { }

	// RVA: 0x62B8100 Offset: 0x62B8100 VA: 0x62B8100
	public void Attach(LEntity lEntity, bool isDynamic) { }

	// RVA: 0x62B86A8 Offset: 0x62B86A8 VA: 0x62B86A8
	public void Detach(LEntity lEntity, bool isDynamic) { }

	// RVA: 0x62B8350 Offset: 0x62B8350 VA: 0x62B8350
	private void AddToTile(LEntity lEntity, bool isDynamic, ref LStreamer.Coordinate coord) { }

	// RVA: 0x62B87DC Offset: 0x62B87DC VA: 0x62B87DC
	private void RemoveFromTile(LEntity lEntity, bool isDynamic, ref LStreamer.Coordinate coord) { }

	// RVA: 0x62B82A0 Offset: 0x62B82A0 VA: 0x62B82A0
	public void GetCoord(ref LStreamer.Coordinate coord, LTransform ltransform) { }

	// RVA: 0x62B8A80 Offset: 0x62B8A80 VA: 0x62B8A80
	public void GetCoord(ref LStreamer.Coordinate coord, Vector3 origin) { }

	// RVA: 0x62B8B14 Offset: 0x62B8B14 VA: 0x62B8B14
	public Vector3 GetCoordMin(int X, int Z) { }

	// RVA: 0x62B8B94 Offset: 0x62B8B94 VA: 0x62B8B94
	public Vector3 GetCoordMax(int X, int Z) { }

	// RVA: 0x62B8B00 Offset: 0x62B8B00 VA: 0x62B8B00
	public static int Clamp(int value, int min, int max) { }

	// RVA: 0x62B8C14 Offset: 0x62B8C14 VA: 0x62B8C14
	public void GetInRangeTile(ref LStreamer.Coordinate coord, HashSet<LStreamer.Tile> tiles, HashSet<LStreamer.Tile> tilesSmall, HashSet<LStreamer.Tile> allTiles) { }

	// RVA: 0x62B8EBC Offset: 0x62B8EBC VA: 0x62B8EBC
	public void CheckPosition(Vector3 pos, bool forceUpdate = false) { }

	// RVA: 0x62B90F4 Offset: 0x62B90F4 VA: 0x62B90F4
	public void DispatchAllDynamic(ref LStreamer.Coordinate lastCoord, ref LStreamer.Coordinate coord, Vector3 min, Vector3 max) { }

	// RVA: 0x62B96D8 Offset: 0x62B96D8 VA: 0x62B96D8
	public void SetLastCordInvalid() { }

	// RVA: 0x62B9268 Offset: 0x62B9268 VA: 0x62B9268
	public void DispatchAllTileStatic(ref LStreamer.Coordinate lastCoord, ref LStreamer.Coordinate coord, Vector3 min, Vector3 max) { }

	[IteratorStateMachine]
	// RVA: 0x62B96EC Offset: 0x62B96EC VA: 0x62B96EC
	public IEnumerator ProcessStaticEntityCo() { }

	// RVA: 0x62B9790 Offset: 0x62B9790 VA: 0x62B9790
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct Coordinate // TypeDefIndex: 690
{

	// Fields
	public int X; // 0x0
	public int Y; // 0x4
	public int Z; // 0x8

	// Methods

	// RVA: 0x62B8A44 Offset: 0x62B8A44 VA: 0x62B8A44
	public bool Equals(ref LStreamer.Coordinate r) { }

	// RVA: 0x62B991C Offset: 0x62B991C VA: 0x62B991C Slot: 3
	public override string ToString() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Tile // TypeDefIndex: 691
{

	// Fields
	public LStreamer.Coordinate Coord; // 0x10
	public List<LEntity> DynamicLEntitys; // 0x20
	public List<LEntity> StaticLEntitys; // 0x28

	// Methods

	// RVA: 0x62B99F0 Offset: 0x62B99F0 VA: 0x62B99F0
	public int ProcessDynamicEntity(Vector3 min, Vector3 max) { }

	// RVA: 0x62B9B7C Offset: 0x62B9B7C VA: 0x62B9B7C
	public int ProcessStaticEntity(Vector3 min, Vector3 max) { }

	// RVA: 0x62B9460 Offset: 0x62B9460 VA: 0x62B9460
	public static void ProcessEntity(LEntity lEntity, Vector3 min, Vector3 max) { }

	// RVA: 0x62B7EA0 Offset: 0x62B7EA0 VA: 0x62B7EA0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ProcessStaticEntityCo>d__49 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 692
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LStreamer <>4__this; // 0x20
	private HashSet.Enumerator<LStreamer.Tile> <>7__wrap1; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x62B9764 Offset: 0x62B9764 VA: 0x62B9764
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x62B9D08 Offset: 0x62B9D08 VA: 0x62B9D08 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x62B9D80 Offset: 0x62B9D80 VA: 0x62B9D80 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x62BA018 Offset: 0x62BA018 VA: 0x62BA018
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x62BA0A8 Offset: 0x62BA0A8 VA: 0x62BA0A8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x62BA0B0 Offset: 0x62BA0B0 VA: 0x62BA0B0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x62BA0F0 Offset: 0x62BA0F0 VA: 0x62BA0F0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
