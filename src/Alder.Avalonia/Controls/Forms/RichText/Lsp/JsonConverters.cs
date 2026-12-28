using System.Text.Json;
using System.Text.Json.Serialization;
using OneOf;

namespace Alder.Editor.Lsp;

internal abstract class LspUnionJsonConverter<T> : JsonConverter<T>
    where T : IOneOf
{
    protected abstract T Deserialize(JsonElement element, JsonSerializerOptions options);

    public sealed override T Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        using var document = JsonDocument.ParseValue(ref reader);

        return Deserialize(document.RootElement, options);
    }

    public sealed override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
    {
        var inner = ((IOneOf)value).Value;

        JsonSerializer.Serialize(writer, inner, inner.GetType(), options);
    }

    protected static TValue ReadValue<TValue>(JsonElement element, JsonSerializerOptions options)
    {
        return element.Deserialize<TValue>(options)
            ?? throw new JsonException($"Unable to deserialize {typeof(TValue).Name}.");
    }

    protected static bool HasProperty(JsonElement element, string name)
    {
        return element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out _);
    }
}

internal sealed class DocumentationJsonConverter : LspUnionJsonConverter<Documentation>
{
    protected override Documentation Deserialize(JsonElement element, JsonSerializerOptions options)
    {
        return element.ValueKind switch
        {
            JsonValueKind.String => ReadValue<string>(element, options),
            JsonValueKind.Object => ReadValue<Markup>(element, options),
            _ => throw new JsonException("Invalid documentation."),
        };
    }
}

internal sealed class DiagnosticCodeJsonConverter : LspUnionJsonConverter<DiagnosticCode>
{
    protected override DiagnosticCode Deserialize(
        JsonElement element,
        JsonSerializerOptions options
    )
    {
        return element.ValueKind switch
        {
            JsonValueKind.Number => ReadValue<long>(element, options),
            JsonValueKind.String => ReadValue<string>(element, options),
            _ => throw new JsonException("Invalid diagnostic code."),
        };
    }
}

internal sealed class CompletionEditJsonConverter : LspUnionJsonConverter<CompletionEdit>
{
    protected override CompletionEdit Deserialize(
        JsonElement element,
        JsonSerializerOptions options
    )
    {
        if (HasProperty(element, "range"))
            return ReadValue<Replacement>(element, options);

        if (HasProperty(element, "insert"))
            return ReadValue<InsertReplace>(element, options);

        throw new JsonException("Invalid completion edit.");
    }
}

internal sealed class CompletionResponseJsonConverter : LspUnionJsonConverter<CompletionResponse>
{
    protected override CompletionResponse Deserialize(
        JsonElement element,
        JsonSerializerOptions options
    )
    {
        return element.ValueKind switch
        {
            JsonValueKind.Array => ReadValue<Completion[]>(element, options),

            JsonValueKind.Object => ReadValue<CompletionList>(element, options),

            _ => throw new JsonException("Invalid completion response."),
        };
    }
}

internal sealed class HoverPartJsonConverter : LspUnionJsonConverter<HoverPart>
{
    protected override HoverPart Deserialize(JsonElement element, JsonSerializerOptions options)
    {
        if (element.ValueKind == JsonValueKind.String)
            return ReadValue<string>(element, options);

        if (HasProperty(element, "language"))
            return ReadValue<CodeSample>(element, options);

        if (element.ValueKind == JsonValueKind.Object)
            return ReadValue<Markup>(element, options);

        throw new JsonException("Invalid hover part.");
    }
}

internal sealed class HoverContentsJsonConverter : LspUnionJsonConverter<HoverContents>
{
    protected override HoverContents Deserialize(JsonElement element, JsonSerializerOptions options)
    {
        if (element.ValueKind == JsonValueKind.Array)
            return ReadValue<HoverPart[]>(element, options);

        if (element.ValueKind == JsonValueKind.String)
            return ReadValue<string>(element, options);

        if (HasProperty(element, "language"))
            return ReadValue<CodeSample>(element, options);

        if (element.ValueKind == JsonValueKind.Object)
            return ReadValue<Markup>(element, options);

        throw new JsonException("Invalid hover contents.");
    }
}

internal sealed class SymbolJsonConverter : LspUnionJsonConverter<Symbol>
{
    protected override Symbol Deserialize(JsonElement element, JsonSerializerOptions options)
    {
        if (HasProperty(element, "location"))
            return ReadValue<SymbolInformation>(element, options);

        if (element.ValueKind == JsonValueKind.Object)
            return ReadValue<DocumentSymbol>(element, options);

        throw new JsonException("Invalid document symbol.");
    }
}

internal sealed class InlayLabelJsonConverter : LspUnionJsonConverter<InlayLabel>
{
    protected override InlayLabel Deserialize(JsonElement element, JsonSerializerOptions options)
    {
        return element.ValueKind switch
        {
            JsonValueKind.String => ReadValue<string>(element, options),

            JsonValueKind.Array => ReadValue<LabelPart[]>(element, options),

            _ => throw new JsonException("Invalid inlay label."),
        };
    }
}

internal sealed class DocumentSyncJsonConverter : LspUnionJsonConverter<DocumentSync>
{
    protected override DocumentSync Deserialize(JsonElement element, JsonSerializerOptions options)
    {
        return element.ValueKind switch
        {
            JsonValueKind.Number => ReadValue<int>(element, options),

            JsonValueKind.Object => ReadValue<SyncOptions>(element, options),

            _ => throw new JsonException("Invalid document sync."),
        };
    }
}

internal sealed class MessageIdJsonConverter : LspUnionJsonConverter<MessageId>
{
    protected override MessageId Deserialize(JsonElement element, JsonSerializerOptions options)
    {
        return element.ValueKind switch
        {
            JsonValueKind.Number => ReadValue<long>(element, options),

            JsonValueKind.String => ReadValue<string>(element, options),

            _ => throw new JsonException("Invalid message ID."),
        };
    }
}
