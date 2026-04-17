using Microsoft.CodeAnalysis;

namespace GBX.NET.Generators.Serialization;

internal readonly record struct MethodPair(
    IMethodSymbol ReaderMethod,
    IMethodSymbol WriterMethod,
    bool IsNamed);
