// Copyright (c) 2025 Jeremy W Kuhne
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information

#if NET

using Windows.Win32.System.Com;

namespace Windows.Win32;

/// <summary>
///  Provides the v-table for a COM struct wrapper.
/// </summary>
/// <typeparam name="TComInterface">The COM struct wrapper.</typeparam>
/// <typeparam name="TVTable">The v-table struct for the COM interface.</typeparam>
/// <remarks>
///  <para>
///   Declared here because the CsWin32 template makes <see cref="PopulateVTable"/> <see langword="private protected"/>,
///   which other assemblies cannot implement.
///  </para>
/// </remarks>
public unsafe interface IVTable<TComInterface, TVTable> : IVTable
    where TVTable : unmanaged
    where TComInterface : unmanaged, IVTable<TComInterface, TVTable>
{
    /// <summary>
    ///  Fills in the interface-specific entries of the v-table.
    /// </summary>
    /// <param name="vtable">The v-table to populate.</param>
    protected static abstract void PopulateVTable(TVTable* vtable);

    static IUnknown.Vtbl* IVTable.VTable { get; } = (IUnknown.Vtbl*)CreateVTable();

    private static TVTable* CreateVTable()
    {
        TVTable* vtable = (TVTable*)RuntimeHelpers.AllocateTypeAssociatedMemory(typeof(TVTable), sizeof(TVTable));
        ComHelpers.PopulateIUnknown<TComInterface>((IUnknown.Vtbl*)vtable);
        TComInterface.PopulateVTable(vtable);
        return vtable;
    }
}
#endif
