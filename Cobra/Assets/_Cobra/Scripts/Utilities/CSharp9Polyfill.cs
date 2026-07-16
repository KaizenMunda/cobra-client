// Polyfill for C# 9.0 init-only properties support
// This file provides the IsExternalInit attribute required for init-only properties

namespace System.Runtime.CompilerServices
{
    using System.ComponentModel;

    [EditorBrowsable(EditorBrowsableState.Never)]
    public static class IsExternalInit { }
}
