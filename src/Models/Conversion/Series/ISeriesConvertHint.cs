namespace Werecodent.JitterbugMusicSuite.Models.Conversion.Series;

/// <inheritdoc cref="IConvertHint{T}"/>
public interface ISeriesConvertHint<in T> : IConvertHint<T>
{
    /// <summary>Sets the property value with recorded values.</summary>
    /// <param name="instance">Instance currently being deserialized.</param>
    void FinalizeRecording(T instance);
}
