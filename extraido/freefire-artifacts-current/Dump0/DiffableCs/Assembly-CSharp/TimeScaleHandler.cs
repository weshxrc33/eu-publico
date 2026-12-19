// Dll : Assembly-CSharp.dll
// Namespace: 
public class TimeScaleHandler // TypeDefIndex: 483
{

	// Fields
	private float pixelsPerSecond; // 0x10
	private float zoomFactor; // 0x14
	private float minScale; // 0x18
	private float maxScale; // 0x1C
	private float zoomSpeed; // 0x20
	private float basePixelsPerSecond; // 0x24

	// Methods

	// RVA: 0x3F9BFA0 Offset: 0x3F9BFA0 VA: 0x3F9BFA0
	public void .ctor() { }

	// RVA: 0x3F9C2AC Offset: 0x3F9C2AC VA: 0x3F9C2AC
	public void AdjustTimeScale(float scrollDelta) { }

	// RVA: 0x3F9B330 Offset: 0x3F9B330 VA: 0x3F9B330
	public float GetBestTickInterval() { }

	// RVA: 0x3F9B524 Offset: 0x3F9B524 VA: 0x3F9B524
	public float TimeToPixel(float time) { }

	// RVA: 0x3F9B56C Offset: 0x3F9B56C VA: 0x3F9B56C
	public float PixelToTime(float pixelX) { }

	// RVA: 0x3F9CBEC Offset: 0x3F9CBEC VA: 0x3F9CBEC
	public float GetZoomFactor() { }
}
