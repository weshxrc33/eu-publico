// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
internal class TimeFieldAttribute : PropertyAttribute // TypeDefIndex: 43672
{

	// Fields
	[CompilerGenerated]
	private readonly TimeFieldAttribute.UseEditMode <useEditMode>k__BackingField; // 0x10

	// Properties
	public TimeFieldAttribute.UseEditMode useEditMode { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x8CFFFEC Offset: 0x8CFFFEC VA: 0x8CFFFEC
	public TimeFieldAttribute.UseEditMode get_useEditMode() { }

	// RVA: 0x8CFFFF4 Offset: 0x8CFFFF4 VA: 0x8CFFFF4
	public void .ctor(TimeFieldAttribute.UseEditMode useEditMode = 1) { }
}

// Dll : Unity.Timeline.dll
// Namespace: 
public enum UseEditMode // TypeDefIndex: 43671
{

	// Fields
	public int value__; // 0x0
	public const TimeFieldAttribute.UseEditMode None = 0;
	public const TimeFieldAttribute.UseEditMode ApplyEditMode = 1;
}
