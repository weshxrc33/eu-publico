// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ESubscription // TypeDefIndex: 6911
{

	// Methods

	// RVA: 0x3A89734 Offset: 0x3A89734 VA: 0x3A89734
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SubscribeType // TypeDefIndex: 6908
{

	// Fields
	public int value__; // 0x0
	public const ESubscription.SubscribeType SubscribeType_NONE = 0;
	public const ESubscription.SubscribeType SubscribeType_REBATE = 1;
	public const ESubscription.SubscribeType SubscribeType_EP = 2;
	public const ESubscription.SubscribeType SubscribeType_BUNDLE = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PriceType // TypeDefIndex: 6909
{

	// Fields
	public int value__; // 0x0
	public const ESubscription.PriceType PriceType_NONE = 0;
	public const ESubscription.PriceType PriceType_WEEK = 1;
	public const ESubscription.PriceType PriceType_MONTH = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TagType // TypeDefIndex: 6910
{

	// Fields
	public int value__; // 0x0
	public const ESubscription.TagType TagType_NONE = 0;
	public const ESubscription.TagType TagType_LIMITEDTIME = 1;
	public const ESubscription.TagType TagType_NEW = 2;
}
