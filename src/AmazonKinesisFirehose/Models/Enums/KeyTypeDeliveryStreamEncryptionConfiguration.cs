using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// Indicates the type of customer master key (CMK) that is used for encryption. The default setting is Amazon Web Services_OWNED_CMK. For more information about CMKs, see Customer Master Keys (CMKs).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<KeyTypeDeliveryStreamEncryptionConfiguration>))]
public sealed class KeyTypeDeliveryStreamEncryptionConfiguration : OpenStringEnum<KeyTypeDeliveryStreamEncryptionConfiguration>
{
    private KeyTypeDeliveryStreamEncryptionConfiguration(string value) : base(value)
    {
    }

    public static readonly KeyTypeDeliveryStreamEncryptionConfiguration AwsOwnedCmk = new("AWS_OWNED_CMK");

    public static readonly KeyTypeDeliveryStreamEncryptionConfiguration CustomerManagedCmk = new(
        "CUSTOMER_MANAGED_CMK");

    public TResult Match<TResult>(Func<TResult> onAwsOwnedCmk,
        Func<TResult> onCustomerManagedCmk,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOwnedCmk => onAwsOwnedCmk(),
            _ when this == CustomerManagedCmk => onCustomerManagedCmk(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOwnedCmk, Action onCustomerManagedCmk, Action<string> otherwise)
    {
        if (this == AwsOwnedCmk) onAwsOwnedCmk();
        else if (this == CustomerManagedCmk) onCustomerManagedCmk();
        else otherwise(Value);
    }
}
