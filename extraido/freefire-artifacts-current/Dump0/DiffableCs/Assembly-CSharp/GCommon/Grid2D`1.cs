// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class Grid2D<T> // TypeDefIndex: 38790
{

	// Fields
	private Rectangle2D m_Shape; // 0x0
	private float m_HalfLength; // 0x0
	private float m_HalfWidth; // 0x0
	private int m_ColumnCount; // 0x0
	private int m_RowCount; // 0x0
	private Dictionary<int, T> m_Values; // 0x0
	private int m_GridCount; // 0x0
	private Vector2 m_GridSize; // 0x0

	// Properties
	public int ColumnCount { get; }
	public int RowCount { get; }

	// Methods

	// RVA: -1 Offset: -1
	public int get_ColumnCount() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CAC0C Offset: 0x80CAC0C VA: 0x80CAC0C
	|-Grid2D<object>.get_ColumnCount
	*/

	// RVA: -1 Offset: -1
	public int get_RowCount() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CAC14 Offset: 0x80CAC14 VA: 0x80CAC14
	|-Grid2D<object>.get_RowCount
	*/

	// RVA: -1 Offset: -1
	public void .ctor(Vector3 pos, float length, float width, float grid_length_size, float grid_width_size) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CAC1C Offset: 0x80CAC1C VA: 0x80CAC1C
	|-Grid2D<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(Vector3 leftBottom, Vector3 rightTop, float grid_length_size, float grid_width_size) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CADD8 Offset: 0x80CADD8 VA: 0x80CADD8
	|-Grid2D<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public T GetValue(Vector3 pos) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CAFA4 Offset: 0x80CAFA4 VA: 0x80CAFA4
	|-Grid2D<object>.GetValue
	*/

	// RVA: -1 Offset: -1
	public List<T> GetValusArroundPosition(Vector3 pos, int radius, List<T> resultList) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CB054 Offset: 0x80CB054 VA: 0x80CB054
	|-Grid2D<object>.GetValusArroundPosition
	*/

	// RVA: -1 Offset: -1
	public List<T> GetValuesArroundIndex(int index, int radius, List<T> resultList) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CB11C Offset: 0x80CB11C VA: 0x80CB11C
	|-Grid2D<object>.GetValuesArroundIndex
	*/

	// RVA: -1 Offset: -1
	public Vector3 GetGridCoordinateByIndex(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CB378 Offset: 0x80CB378 VA: 0x80CB378
	|-Grid2D<object>.GetGridCoordinateByIndex
	*/

	// RVA: -1 Offset: -1
	public void SetValue(Vector3 pos, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CB394 Offset: 0x80CB394 VA: 0x80CB394
	|-Grid2D<object>.SetValue
	*/

	// RVA: -1 Offset: -1
	public T GetValue(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CB49C Offset: 0x80CB49C VA: 0x80CB49C
	|-Grid2D<object>.GetValue
	*/

	// RVA: -1 Offset: -1
	public void SetValue(int index, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CB61C Offset: 0x80CB61C VA: 0x80CB61C
	|-Grid2D<object>.SetValue
	*/

	// RVA: -1 Offset: -1
	public bool IsPointInside(Vector3 pos, float margin = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CB698 Offset: 0x80CB698 VA: 0x80CB698
	|-Grid2D<object>.IsPointInside
	*/

	// RVA: -1 Offset: -1
	public Vector3 GetGridCoordinate(Vector3 pos) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CB6B4 Offset: 0x80CB6B4 VA: 0x80CB6B4
	|-Grid2D<object>.GetGridCoordinate
	*/

	// RVA: -1 Offset: -1
	private int GetIndexByXZ(Vector3 pos) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CB758 Offset: 0x80CB758 VA: 0x80CB758
	|-Grid2D<object>.GetIndexByXZ
	*/

	// RVA: -1 Offset: -1
	public void ClearAllValues() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CB884 Offset: 0x80CB884 VA: 0x80CB884
	|-Grid2D<object>.ClearAllValues
	*/

	// RVA: -1 Offset: -1
	public void Destroy() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CB8D0 Offset: 0x80CB8D0 VA: 0x80CB8D0
	|-Grid2D<object>.Destroy
	*/
}
