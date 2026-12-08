using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// Indicates the type of customer master key (CMK) to use for encryption. The default setting is Amazon Web Services_OWNED_CMK. For more information about CMKs, see Customer Master Keys (CMKs). When you invoke CreateDeliveryStream or StartDeliveryStreamEncryption with KeyType set to CUSTOMER_MANAGED_CMK, Firehose invokes the Amazon KMS operation CreateGrant to create a grant that allows the Firehose service to use the customer managed CMK to perform encryption and decryption. Firehose manages that grant. When you invoke StartDeliveryStreamEncryption to change the CMK for a Firehose stream that is
/// </summary>
[JsonConverter(typeof(StringEnumConverter<KeyType>))]
public sealed class KeyType : OpenStringEnum<KeyType>
{
    private KeyType(string value) : base(value)
    {
    }

    public static readonly KeyType AwsOwnedCmk = new("AWS_OWNED_CMK");

    public static readonly KeyType CustomerManagedCmk = new("CUSTOMER_MANAGED_CMK");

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
