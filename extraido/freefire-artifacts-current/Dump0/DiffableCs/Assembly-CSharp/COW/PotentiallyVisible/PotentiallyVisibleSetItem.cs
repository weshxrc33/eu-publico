// Dll : Assembly-CSharp.dll
// Namespace: COW.PotentiallyVisible
public class PotentiallyVisibleSetItem : MonoBehaviour // TypeDefIndex: 32166
{

	// Fields
	public ushort RootIndex; // 0x20
	public MapItemSize size; // 0x24
	public List<ushort> ownerCellIdList; // 0x28
	public MapItemType occlusionType; // 0x30
	private bool setvisible; // 0x34
	private bool visible; // 0x35
	private GameObject go; // 0x38
	private bool active; // 0x40
	private Renderer[] renders; // 0x48
	private IPVSItemActive itemActive; // 0x50

	// Methods

	// RVA: 0x55351E0 Offset: 0x55351E0 VA: 0x55351E0
	private void Awake() { }

	// RVA: 0x5535458 Offset: 0x5535458 VA: 0x5535458
	private void OnDestroy() { }

	// RVA: 0x5534BB8 Offset: 0x5534BB8 VA: 0x5534BB8
	public void InitActive() { }

	// RVA: 0x5535590 Offset: 0x5535590 VA: 0x5535590
	public bool IsPVSItemActive() { }

	// RVA: 0x55355F0 Offset: 0x55355F0 VA: 0x55355F0
	public void SetPVSItemActive(IPVSItemActive item) { }

	// RVA: 0x5535658 Offset: 0x5535658 VA: 0x5535658
	private bool IsStaticItems() { }

	// RVA: 0x55356C4 Offset: 0x55356C4 VA: 0x55356C4
	private void InitRenders() { }

	// RVA: 0x5535788 Offset: 0x5535788 VA: 0x5535788
	private void SetRendersActive(bool bVisible) { }

	// RVA: 0x55358AC Offset: 0x55358AC VA: 0x55358AC
	public int GetRendersCount() { }

	// RVA: 0x5535360 Offset: 0x5535360 VA: 0x5535360
	public void SetActive(bool value) { }

	// RVA: 0x5534CA8 Offset: 0x5534CA8 VA: 0x5534CA8
	public bool IsActive() { }

	// RVA: 0x5535924 Offset: 0x5535924 VA: 0x5535924
	public bool NeedRefresh() { }

	// RVA: 0x5535988 Offset: 0x5535988 VA: 0x5535988
	public bool GetRefreshVisible() { }

	// RVA: 0x55359E0 Offset: 0x55359E0 VA: 0x55359E0
	public void SetRefreshVisible(bool value) { }

	// RVA: 0x5535A4C Offset: 0x5535A4C VA: 0x5535A4C
	public void RefreshVisible() { }

	// RVA: 0x5535AA8 Offset: 0x5535AA8 VA: 0x5535AA8
	public void SetVisible(bool value) { }

	// RVA: 0x5535CEC Offset: 0x5535CEC VA: 0x5535CEC
	public bool IsVisible() { }

	// RVA: 0x5535D4C Offset: 0x5535D4C VA: 0x5535D4C
	public void .ctor() { }
}
