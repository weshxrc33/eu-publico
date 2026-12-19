// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine.Utility
public class HeadingTracker // TypeDefIndex: 1517
{

	// Fields
	private HeadingTracker.Item[] mHistory; // 0x10
	private int mTop; // 0x18
	private int mBottom; // 0x1C
	private int mCount; // 0x20
	private Vector3 mHeadingSum; // 0x24
	private float mWeightSum; // 0x30
	private float mWeightTime; // 0x34
	private Vector3 mLastGoodHeading; // 0x38
	private static float mDecayExponent; // 0x0

	// Properties
	public int FilterSize { get; }

	// Methods

	// RVA: 0x20FFC08 Offset: 0x20FFC08 VA: 0x20FFC08
	public void .ctor(int filterSize) { }

	// RVA: 0x20FFDB8 Offset: 0x20FFDB8 VA: 0x20FFDB8
	public int get_FilterSize() { }

	// RVA: 0x20FFD48 Offset: 0x20FFD48 VA: 0x20FFD48
	private void ClearHistory() { }

	// RVA: 0x20FFDD4 Offset: 0x20FFDD4 VA: 0x20FFDD4
	private static float Decay(float time) { }

	// RVA: 0x20FFE30 Offset: 0x20FFE30 VA: 0x20FFE30
	public void Add(Vector3 velocity) { }

	// RVA: 0x2100084 Offset: 0x2100084 VA: 0x2100084
	private void PopBottom() { }

	// RVA: 0x2100200 Offset: 0x2100200 VA: 0x2100200
	public void DecayHistory() { }

	// RVA: 0x2100314 Offset: 0x2100314 VA: 0x2100314
	public Vector3 GetReliableHeading() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class Item // TypeDefIndex: 1516
{

	// Fields
	public Vector3 velocity; // 0x10
	public float weight; // 0x1C
	public float time; // 0x20

	// Methods

	// RVA: 0x210007C Offset: 0x210007C VA: 0x210007C
	public void .ctor() { }
}
