// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudMapCatapultLaunchLineView : MonoBehaviour // TypeDefIndex: 18018
{

	// Fields
	public GameObject MapCatapultEnd; // 0x20
	public LineRenderer MapCatapultLine; // 0x28
	private const float POINT_INTERVAL_METERS = 30;
	private UIMapUtil.MapOffsetContext m_MapOffsetContext; // 0x30

	// Methods

	// RVA: 0x25FE734 Offset: 0x25FE734 VA: 0x25FE734
	public void SetActive(bool isShow) { }

	// RVA: 0x25FE7B0 Offset: 0x25FE7B0 VA: 0x25FE7B0
	public void SetView(Vector3 playerPos, Vector3 endPos, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x25FEA3C Offset: 0x25FEA3C VA: 0x25FEA3C
	private void SetLineWithIntervalPoints(Vector3 worldPlayerPos, Vector3 worldEndPos, Vector2 playerMapPos, Vector2 endMapPos) { }

	// RVA: 0x25FED14 Offset: 0x25FED14 VA: 0x25FED14
	public void .ctor() { }
}
