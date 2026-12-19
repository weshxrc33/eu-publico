// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MiniMapPermanentScan // TypeDefIndex: 24469
{

	// Fields
	private Transform m_MapContainer; // 0x10
	private UISprite m_Point; // 0x18
	private List<MiniMapPermanentScan.ScanPoint> m_ScanPoints; // 0x20
	private float m_EndTime; // 0x28
	private int m_PointCnt; // 0x2C
	private UIMapUtil.MapOffsetContext m_MapOffsetContext; // 0x30
	private FHNNLIEOIIP m_ScanData; // 0x38

	// Methods

	// RVA: 0x43CFE3C Offset: 0x43CFE3C VA: 0x43CFE3C
	public void SetMapOffsetContext(UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43CFEAC Offset: 0x43CFEAC VA: 0x43CFEAC
	public void OnUIInit(Transform container, UISprite point) { }

	// RVA: 0x43CFF68 Offset: 0x43CFF68 VA: 0x43CFF68
	public void OnUIDestroy() { }

	// RVA: 0x43D0164 Offset: 0x43D0164 VA: 0x43D0164
	public void OnScan(GEvent data) { }

	// RVA: 0x43D0754 Offset: 0x43D0754 VA: 0x43D0754
	private void ShowPoints() { }

	// RVA: 0x43D0858 Offset: 0x43D0858 VA: 0x43D0858
	public void OnScanUpdate() { }

	// RVA: 0x43D0A80 Offset: 0x43D0A80 VA: 0x43D0A80
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ScanPoint // TypeDefIndex: 24468
{

	// Fields
	public UISprite Sprite; // 0x10
	public TweenAlpha TweenAlpha; // 0x18
	public Transform SpriteTrans; // 0x20

	// Methods

	// RVA: 0x43D074C Offset: 0x43D074C VA: 0x43D074C
	public void .ctor() { }
}
