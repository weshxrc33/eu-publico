// Dll : Assembly-CSharp.dll
// Namespace: COW
internal sealed class UIHudTweenTipsData // TypeDefIndex: 22186
{

	// Fields
	public UIHudTweenTipsData.MessageKind Kind; // 0x10
	public string Message; // 0x18
	public string BroadcastKey; // 0x20
	public float Duration; // 0x28
	public InGameEventTipsType TipsType; // 0x2C
	public int Offset; // 0x30
	public ResourceID IconRes; // 0x34
	public string IconName; // 0x38
	public string Background; // 0x40
	public string BackgroundAnchor; // 0x48
	public Color TextColor; // 0x50
	public Color IconColor; // 0x60
	public bool UseShadow; // 0x70
	public bool DisableAnimation; // 0x71
	public ResourceID BackgroundEffect; // 0x74
	public float BackgroundEffectDuration; // 0x78
	public UIHudTweenTipsState State; // 0x80

	// Properties
	public float PlaybackDuration { get; }

	// Methods

	// RVA: 0x399EE68 Offset: 0x399EE68 VA: 0x399EE68
	public float get_PlaybackDuration() { }

	// RVA: 0x399EED0 Offset: 0x399EED0 VA: 0x399EED0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MessageKind // TypeDefIndex: 22185
{

	// Fields
	public int value__; // 0x0
	public const UIHudTweenTipsData.MessageKind Text = 0;
	public const UIHudTweenTipsData.MessageKind Icon = 1;
	public const UIHudTweenTipsData.MessageKind IconAndBackground = 2;
}
