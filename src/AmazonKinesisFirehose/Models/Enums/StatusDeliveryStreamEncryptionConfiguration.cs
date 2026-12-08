using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// This is the server-side encryption (SSE) status for the Firehose stream. For a full description of the different values of this status, see StartDeliveryStreamEncryption and StopDeliveryStreamEncryption. If this status is ENABLING_FAILED or DISABLING_FAILED, it is the status of the most recent attempt to enable or disable SSE, respectively.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDeliveryStreamEncryptionConfiguration>))]
public sealed class StatusDeliveryStreamEncryptionConfiguration : OpenStringEnum<StatusDeliveryStreamEncryptionConfiguration>
{
    private StatusDeliveryStreamEncryptionConfiguration(string value) : base(value)
    {
    }

    public static readonly StatusDeliveryStreamEncryptionConfiguration Enabled = new("ENABLED");

    public static readonly StatusDeliveryStreamEncryptionConfiguration Enabling = new("ENABLING");

    public static readonly StatusDeliveryStreamEncryptionConfiguration EnablingFailed = new("ENABLING_FAILED");

    public static readonly StatusDeliveryStreamEncryptionConfiguration Disabled = new("DISABLED");

    public static readonly StatusDeliveryStreamEncryptionConfiguration Disabling = new("DISABLING");

    public static readonly StatusDeliveryStreamEncryptionConfiguration DisablingFailed = new("DISABLING_FAILED");

    public TResult Match<TResult>(Func<TResult> onEnabled,
        Func<TResult> onEnabling,
        Func<TResult> onEnablingFailed,
        Func<TResult> onDisabled,
        Func<TResult> onDisabling,
        Func<TResult> onDisablingFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Enabling => onEnabling(),
            _ when this == EnablingFailed => onEnablingFailed(),
            _ when this == Disabled => onDisabled(),
            _ when this == Disabling => onDisabling(),
            _ when this == DisablingFailed => onDisablingFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled,
        Action onEnabling,
        Action onEnablingFailed,
        Action onDisabled,
        Action onDisabling,
        Action onDisablingFailed,
        Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Enabling) onEnabling();
        else if (this == EnablingFailed) onEnablingFailed();
        else if (this == Disabled) onDisabled();
        else if (this == Disabling) onDisabling();
        else if (this == DisablingFailed) onDisablingFailed();
        else otherwise(Value);
    }
}
