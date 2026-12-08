using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKinesisFirehose.Core.Extensions;
using AmazonKinesisFirehose.Core.Models;
using AmazonKinesisFirehose.Models.Enums;

namespace AmazonKinesisFirehose.Models;

public record OrcSerDe
{
    /// <summary>
    /// The number of bytes in each stripe. The default is 64 MiB and the minimum is 8 MiB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StripeSizeBytes")]
    public int? StripeSizeBytes { get; init; }

    /// <summary>
    /// The Hadoop Distributed File System (HDFS) block size. This is useful if you intend to copy the data from Amazon S3 to HDFS before querying. The default is 256 MiB and the minimum is 64 MiB. Firehose uses this value for padding calculations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockSizeBytes")]
    public int? BlockSizeBytes { get; init; }

    /// <summary>
    /// The number of rows between index entries. The default is 10,000 and the minimum is 1,000.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RowIndexStride")]
    public int? RowIndexStride { get; init; }

    /// <summary>
    /// Set this to true to indicate that you want stripes to be padded to the HDFS block boundaries. This is useful if you intend to copy the data from Amazon S3 to HDFS before querying. The default is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnablePadding")]
    public bool? EnablePadding { get; init; }

    /// <summary>
    /// A number between 0 and 1 that defines the tolerance for block padding as a decimal fraction of stripe size. The default value is 0.05, which means 5 percent of stripe size. For the default values of 64 MiB ORC stripes and 256 MiB HDFS blocks, the default block padding tolerance of 5 percent reserves a maximum of 3.2 MiB for padding within the 256 MiB block. In such a case, if the available size within the block is more than 3.2 MiB, a new, smaller stripe is inserted to fit within that space. This ensures that no stripe crosses block boundaries and causes remote reads within a node-local task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaddingTolerance")]
    public double? PaddingTolerance { get; init; }

    /// <summary>
    /// The compression code to use over data blocks. The default is SNAPPY.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Compression")]
    public CompressionOrcSerDe? Compression { get; init; }

    /// <summary>
    /// The column names for which you want Firehose to create bloom filters. The default is null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BloomFilterColumns")]
    public IReadOnlyList<string>? BloomFilterColumns { get; init; }

    /// <summary>
    /// The Bloom filter false positive probability (FPP). The lower the FPP, the bigger the Bloom filter. The default value is 0.05, the minimum is 0, and the maximum is 1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BloomFilterFalsePositiveProbability")]
    public double? BloomFilterFalsePositiveProbability { get; init; }

    /// <summary>
    /// Represents the fraction of the total number of non-null rows. To turn off dictionary encoding, set this fraction to a number that is less than the number of distinct keys in a dictionary. To always use dictionary encoding, set this threshold to 1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DictionaryKeyThreshold")]
    public double? DictionaryKeyThreshold { get; init; }

    /// <summary>
    /// The version of the file to write. The possible values are V0_11 and V0_12. The default is V0_12.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FormatVersion")]
    public FormatVersion? FormatVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OrcSerDe? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StripeSizeBytes.ValueEquals(other.StripeSizeBytes)
            && BlockSizeBytes.ValueEquals(other.BlockSizeBytes)
            && RowIndexStride.ValueEquals(other.RowIndexStride)
            && EnablePadding.ValueEquals(other.EnablePadding)
            && PaddingTolerance.ValueEquals(other.PaddingTolerance)
            && Compression.ValueEquals(other.Compression)
            && BloomFilterColumns.ValueEquals(other.BloomFilterColumns)
            && BloomFilterFalsePositiveProbability.ValueEquals(other.BloomFilterFalsePositiveProbability)
            && DictionaryKeyThreshold.ValueEquals(other.DictionaryKeyThreshold)
            && FormatVersion.ValueEquals(other.FormatVersion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StripeSizeBytes);
        hash.AddValue(BlockSizeBytes);
        hash.AddValue(RowIndexStride);
        hash.AddValue(EnablePadding);
        hash.AddValue(PaddingTolerance);
        hash.AddValue(Compression);
        hash.AddValue(BloomFilterColumns);
        hash.AddValue(BloomFilterFalsePositiveProbability);
        hash.AddValue(DictionaryKeyThreshold);
        hash.AddValue(FormatVersion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
