// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class MaterialRef : ScriptableObject // TypeDefIndex: 808
{

	// Fields
	[HideInInspector]
	public List<MaterialRef.PropertyRecorder> propertyRecorders; // 0x18
	[HideInInspector]
	public List<MaterialRef.UVPlayerRecorder> UVPlayerRecorders; // 0x20
	[CompilerGenerated]
	private string <LogRecordForEditor>k__BackingField; // 0x28

	// Properties
	public string LogRecordForEditor { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FB9C54 Offset: 0x6FB9C54 VA: 0x6FB9C54
	public string get_LogRecordForEditor() { }

	[CompilerGenerated]
	// RVA: 0x6FB9C5C Offset: 0x6FB9C5C VA: 0x6FB9C5C
	private void set_LogRecordForEditor(string value) { }

	// RVA: 0x6FB9C64 Offset: 0x6FB9C64 VA: 0x6FB9C64
	public bool CopyPublicTweenerToRecorder(UITweener target, MaterialRef.TweenerRecorder tr) { }

	// RVA: 0x6FB9CCC Offset: 0x6FB9CCC VA: 0x6FB9CCC
	public bool CopyTargetToRecorder(UVSeqPlayer tar, MaterialRef.UVPlayerRecorder recorder) { }

	// RVA: 0x6FB9E8C Offset: 0x6FB9E8C VA: 0x6FB9E8C
	public bool CopyTargetToRecorder(TweenProperty tar, MaterialRef.PropertyRecorder recorder) { }

	// RVA: 0x6FBA110 Offset: 0x6FBA110 VA: 0x6FBA110
	public void UpdateComponents(GameObject root) { }

	// RVA: 0x6FBA620 Offset: 0x6FBA620 VA: 0x6FBA620
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class TweenerRecorder // TypeDefIndex: 800
{

	// Fields
	public UITweener.Method method; // 0x10
	public UITweener.Style style; // 0x14
	public AnimationCurve animationCurve; // 0x18
	public bool ignoreTimeScale; // 0x20
	public float delay; // 0x24
	public float duration; // 0x28
	public bool steeperCurves; // 0x2C
	public int tweenGroup; // 0x30

	// Methods

	// RVA: 0x6FBA628 Offset: 0x6FBA628 VA: 0x6FBA628
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class RecorderBase // TypeDefIndex: 801
{

	// Fields
	public string shaderName; // 0x10
	public string textureName; // 0x18

	// Methods

	// RVA: 0x6FBA77C Offset: 0x6FBA77C VA: 0x6FBA77C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class PositionRecorder // TypeDefIndex: 802
{

	// Methods

	// RVA: 0x6FBA784 Offset: 0x6FBA784 VA: 0x6FBA784
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class UVPlayerRecorder : MaterialRef.RecorderBase // TypeDefIndex: 803
{

	// Fields
	public int[] columnRow; // 0x20
	public float playVelocity; // 0x28
	public float startIndex; // 0x2C
	public bool useInterval; // 0x30
	public List<UVSeqPlayer.Interval> intervals; // 0x38
	public List<string> propertyNames; // 0x40
	public List<Vector2> propertyScale; // 0x48
	public UVSeqPlayer.PlayType playType; // 0x50

	// Methods

	// RVA: 0x6FBA618 Offset: 0x6FBA618 VA: 0x6FBA618
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class PropertyRecorder : MaterialRef.RecorderBase // TypeDefIndex: 804
{

	// Fields
	public int propertyIndex; // 0x20
	public string propertyName; // 0x28
	public TweenPropertyAlpha tweenPropertyAlpha; // 0x30
	public int propType; // 0x38
	public float fromFloat; // 0x3C
	public float toFloat; // 0x40
	public int vec4Idx; // 0x44
	public bool colorHDR; // 0x48
	public Gradient fromToColor; // 0x50
	public MaterialRef.TweenerRecorder tweenerRecorder; // 0x58

	// Methods

	// RVA: 0x6FBA540 Offset: 0x6FBA540 VA: 0x6FBA540
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class RotationRecorder // TypeDefIndex: 805
{

	// Methods

	// RVA: 0x6FBA78C Offset: 0x6FBA78C VA: 0x6FBA78C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ScaleRecorder // TypeDefIndex: 806
{

	// Methods

	// RVA: 0x6FBA794 Offset: 0x6FBA794 VA: 0x6FBA794
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TransformRecorder // TypeDefIndex: 807
{

	// Methods

	// RVA: 0x6FBA79C Offset: 0x6FBA79C VA: 0x6FBA79C
	public void .ctor() { }
}
