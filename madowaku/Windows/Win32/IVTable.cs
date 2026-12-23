// Copyright (c) 2025 Jeremy W Kuhne
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information

#if NET

using Windows.Win32.System.Com;

namespace Windows.Win32;

/// <summary>
///  Non-generic interface that allows constraining against a COM wrapper type directly.
/// </summary>
/// <remarks>
///  <para>
///   CsWin32 skips generating this type when it is declared here. The declaration must not be <see langword="partial"/>.
///  </para>
/// </remarks>
public unsafe interface IVTable
{
    /// <summary>
    ///  Gets the shared v-table for the COM interface.
    /// </summary>
    static abstract IUnknown.Vtbl* VTable { get; }
}
#endif
