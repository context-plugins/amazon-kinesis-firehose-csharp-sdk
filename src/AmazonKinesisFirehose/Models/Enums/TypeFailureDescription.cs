using System;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Enum;

namespace AmazonKinesisFirehose.Models.Enums;

/// <summary>
/// The type of error that caused the failure.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeFailureDescription>))]
public sealed class TypeFailureDescription : OpenStringEnum<TypeFailureDescription>
{
    private TypeFailureDescription(string value) : base(value)
    {
    }

    public static readonly TypeFailureDescription VpcEndpointServiceNameNotFound = new(
        "VPC_ENDPOINT_SERVICE_NAME_NOT_FOUND");

    public static readonly TypeFailureDescription VpcInterfaceEndpointServiceAccessDenied = new(
        "VPC_INTERFACE_ENDPOINT_SERVICE_ACCESS_DENIED");

    public static readonly TypeFailureDescription RetireKmsGrantFailed = new("RETIRE_KMS_GRANT_FAILED");

    public static readonly TypeFailureDescription CreateKmsGrantFailed = new("CREATE_KMS_GRANT_FAILED");

    public static readonly TypeFailureDescription KmsAccessDenied = new("KMS_ACCESS_DENIED");

    public static readonly TypeFailureDescription DisabledKmsKey = new("DISABLED_KMS_KEY");

    public static readonly TypeFailureDescription InvalidKmsKey = new("INVALID_KMS_KEY");

    public static readonly TypeFailureDescription KmsKeyNotFound = new("KMS_KEY_NOT_FOUND");

    public static readonly TypeFailureDescription KmsOptInRequired = new("KMS_OPT_IN_REQUIRED");

    public static readonly TypeFailureDescription CreateEniFailed = new("CREATE_ENI_FAILED");

    public static readonly TypeFailureDescription DeleteEniFailed = new("DELETE_ENI_FAILED");

    public static readonly TypeFailureDescription SubnetNotFound = new("SUBNET_NOT_FOUND");

    public static readonly TypeFailureDescription SecurityGroupNotFound = new("SECURITY_GROUP_NOT_FOUND");

    public static readonly TypeFailureDescription EniAccessDenied = new("ENI_ACCESS_DENIED");

    public static readonly TypeFailureDescription SubnetAccessDenied = new("SUBNET_ACCESS_DENIED");

    public static readonly TypeFailureDescription SecurityGroupAccessDenied = new("SECURITY_GROUP_ACCESS_DENIED");

    public static readonly TypeFailureDescription UnknownError = new("UNKNOWN_ERROR");

    public TResult Match<TResult>(Func<TResult> onVpcEndpointServiceNameNotFound,
        Func<TResult> onVpcInterfaceEndpointServiceAccessDenied,
        Func<TResult> onRetireKmsGrantFailed,
        Func<TResult> onCreateKmsGrantFailed,
        Func<TResult> onKmsAccessDenied,
        Func<TResult> onDisabledKmsKey,
        Func<TResult> onInvalidKmsKey,
        Func<TResult> onKmsKeyNotFound,
        Func<TResult> onKmsOptInRequired,
        Func<TResult> onCreateEniFailed,
        Func<TResult> onDeleteEniFailed,
        Func<TResult> onSubnetNotFound,
        Func<TResult> onSecurityGroupNotFound,
        Func<TResult> onEniAccessDenied,
        Func<TResult> onSubnetAccessDenied,
        Func<TResult> onSecurityGroupAccessDenied,
        Func<TResult> onUnknownError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VpcEndpointServiceNameNotFound => onVpcEndpointServiceNameNotFound(),
            _ when this == VpcInterfaceEndpointServiceAccessDenied => onVpcInterfaceEndpointServiceAccessDenied(),
            _ when this == RetireKmsGrantFailed => onRetireKmsGrantFailed(),
            _ when this == CreateKmsGrantFailed => onCreateKmsGrantFailed(),
            _ when this == KmsAccessDenied => onKmsAccessDenied(),
            _ when this == DisabledKmsKey => onDisabledKmsKey(),
            _ when this == InvalidKmsKey => onInvalidKmsKey(),
            _ when this == KmsKeyNotFound => onKmsKeyNotFound(),
            _ when this == KmsOptInRequired => onKmsOptInRequired(),
            _ when this == CreateEniFailed => onCreateEniFailed(),
            _ when this == DeleteEniFailed => onDeleteEniFailed(),
            _ when this == SubnetNotFound => onSubnetNotFound(),
            _ when this == SecurityGroupNotFound => onSecurityGroupNotFound(),
            _ when this == EniAccessDenied => onEniAccessDenied(),
            _ when this == SubnetAccessDenied => onSubnetAccessDenied(),
            _ when this == SecurityGroupAccessDenied => onSecurityGroupAccessDenied(),
            _ when this == UnknownError => onUnknownError(),
            _ => otherwise(Value)
        };

    public void Match(Action onVpcEndpointServiceNameNotFound,
        Action onVpcInterfaceEndpointServiceAccessDenied,
        Action onRetireKmsGrantFailed,
        Action onCreateKmsGrantFailed,
        Action onKmsAccessDenied,
        Action onDisabledKmsKey,
        Action onInvalidKmsKey,
        Action onKmsKeyNotFound,
        Action onKmsOptInRequired,
        Action onCreateEniFailed,
        Action onDeleteEniFailed,
        Action onSubnetNotFound,
        Action onSecurityGroupNotFound,
        Action onEniAccessDenied,
        Action onSubnetAccessDenied,
        Action onSecurityGroupAccessDenied,
        Action onUnknownError,
        Action<string> otherwise)
    {
        if (this == VpcEndpointServiceNameNotFound) onVpcEndpointServiceNameNotFound();
        else if (this == VpcInterfaceEndpointServiceAccessDenied) onVpcInterfaceEndpointServiceAccessDenied();
        else if (this == RetireKmsGrantFailed) onRetireKmsGrantFailed();
        else if (this == CreateKmsGrantFailed) onCreateKmsGrantFailed();
        else if (this == KmsAccessDenied) onKmsAccessDenied();
        else if (this == DisabledKmsKey) onDisabledKmsKey();
        else if (this == InvalidKmsKey) onInvalidKmsKey();
        else if (this == KmsKeyNotFound) onKmsKeyNotFound();
        else if (this == KmsOptInRequired) onKmsOptInRequired();
        else if (this == CreateEniFailed) onCreateEniFailed();
        else if (this == DeleteEniFailed) onDeleteEniFailed();
        else if (this == SubnetNotFound) onSubnetNotFound();
        else if (this == SecurityGroupNotFound) onSecurityGroupNotFound();
        else if (this == EniAccessDenied) onEniAccessDenied();
        else if (this == SubnetAccessDenied) onSubnetAccessDenied();
        else if (this == SecurityGroupAccessDenied) onSecurityGroupAccessDenied();
        else if (this == UnknownError) onUnknownError();
        else otherwise(Value);
    }
}
