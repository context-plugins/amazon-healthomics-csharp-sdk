using System;
using System.Text.Json.Serialization;
using AmazonHealthomics.Core.Enum;

namespace AmazonHealthomics.Models.Enums;

/// <summary>
/// The type of store associated with the access point.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StoreType>))]
public sealed class StoreType : OpenStringEnum<StoreType>
{
    private StoreType(string value) : base(value)
    {
    }

    public static readonly StoreType SequenceStore = new("SEQUENCE_STORE");

    public static readonly StoreType ReferenceStore = new("REFERENCE_STORE");

    public TResult Match<TResult>(Func<TResult> onSequenceStore,
        Func<TResult> onReferenceStore,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SequenceStore => onSequenceStore(),
            _ when this == ReferenceStore => onReferenceStore(),
            _ => otherwise(Value)
        };

    public void Match(Action onSequenceStore, Action onReferenceStore, Action<string> otherwise)
    {
        if (this == SequenceStore) onSequenceStore();
        else if (this == ReferenceStore) onReferenceStore();
        else otherwise(Value);
    }
}
