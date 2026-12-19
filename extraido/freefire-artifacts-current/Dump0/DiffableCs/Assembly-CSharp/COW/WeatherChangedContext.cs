// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class WeatherChangedContext : IEventContext // TypeDefIndex: 12767
{

	// Fields
	public readonly byte WeatherIndex; // 0x10
	public readonly float Duration; // 0x14
	public readonly uint DayCount; // 0x18
	public readonly uint EndTime; // 0x1C

	// Methods

	// RVA: 0x54FDF88 Offset: 0x54FDF88 VA: 0x54FDF88
	public void .ctor() { }

	// RVA: 0x54FDFB8 Offset: 0x54FDFB8 VA: 0x54FDFB8
	public void .ctor(byte weatherIndex) { }

	// RVA: 0x54FDFEC Offset: 0x54FDFEC VA: 0x54FDFEC
	public void .ctor(byte weatherIndex, float duration) { }

	// RVA: 0x54FE02C Offset: 0x54FE02C VA: 0x54FE02C
	public void .ctor(byte weatherIndex, float duration, uint dayCount) { }

	// RVA: 0x54FE078 Offset: 0x54FE078 VA: 0x54FE078
	public void .ctor(byte weatherIndex, float duration, uint dayCount, uint endTime) { }
}
