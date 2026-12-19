// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudMapContentAreaNamesView : MonoBehaviour // TypeDefIndex: 31955
{

	// Fields
	[SerializeField]
	private List<MapContentAreaNameItem> AreaNameItems; // 0x20
	private Nullable<uint> m_ZoneTimeSpan; // 0x28
	private Nullable<int> m_ZoneStageID; // 0x30
	private Nullable<Vector3> m_SafeZoneCenter; // 0x38
	private Nullable<float> m_SafeZoneRadius; // 0x48
	private Nullable<bool> m_ShowingRectSafeZone; // 0x50
	private Nullable<float> m_SafeZoneLength; // 0x54
	private Nullable<float> m_SafeZoneWidth; // 0x5C
	private Nullable<Vector3> m_SafeZoneForward; // 0x64
	private Nullable<Vector4> m_MapOffset; // 0x74
	private UIMapUtil.MapOffsetContext m_MapOffsetContext; // 0x88
	private bool m_AllowDisplayInfo; // 0x90
	private uint m_POIDisplayInfoHideDelayCallID; // 0x94

	// Methods

	// RVA: 0x549040C Offset: 0x549040C VA: 0x549040C
	public void Init(UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x5490770 Offset: 0x5490770 VA: 0x5490770
	private void OnDestroy() { }

	// RVA: 0x5490884 Offset: 0x5490884 VA: 0x5490884
	public void SetAllowPOIDisplayInfo(bool allowDisplayInfo) { }

	// RVA: 0x54908F0 Offset: 0x54908F0 VA: 0x54908F0
	public void RefreshPOIDisplayInfo() { }

	// RVA: 0x54909C0 Offset: 0x54909C0 VA: 0x54909C0
	public bool CanShowPOIDisplayInfo() { }

	// RVA: 0x5490598 Offset: 0x5490598 VA: 0x5490598
	private void TryStartPOIDisplayInfoHideDelayCall() { }

	// RVA: 0x54907D0 Offset: 0x54907D0 VA: 0x54907D0
	private void CancelPOIDisplayInfoHideDelayCall() { }

	// RVA: 0x5490530 Offset: 0x5490530 VA: 0x5490530
	private void SetMapOffsetContext(UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x5490BA0 Offset: 0x5490BA0 VA: 0x5490BA0
	public Vector3 MapLocalPositionToWorldPosition(Vector3 mapLocalPosition) { }

	// RVA: 0x5490C78 Offset: 0x5490C78 VA: 0x5490C78
	public void SetFontColorBySafeZone(SafeZone safeZone) { }

	// RVA: 0x549135C Offset: 0x549135C VA: 0x549135C
	public void .ctor() { }
}
