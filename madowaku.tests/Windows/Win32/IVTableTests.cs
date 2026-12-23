// Copyright (c) 2025 Jeremy W Kuhne
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information

#if NET
using System.Runtime.InteropServices;
using Windows.Win32.System.Com;

namespace Windows.Win32;

[TestClass]
public unsafe class IVTableTests
{
    [TestMethod]
    public void VTable_ImplementedInAnotherAssembly_PopulatesAllSlots()
    {
        nint* slots = (nint*)GetVTable<TestInterface>();

        // The first three slots are the IUnknown methods, which Madowaku fills in.
        slots[0].Should().NotBe(0);
        slots[1].Should().NotBe(0);
        slots[2].Should().NotBe(0);
        slots[3].Should().Be(42);
    }

    [TestMethod]
    public void VTable_AccessedTwice_ReturnsSameTable()
    {
        nint first = (nint)GetVTable<TestInterface>();
        nint second = (nint)GetVTable<TestInterface>();

        second.Should().Be(first);
    }

    private static IUnknown.Vtbl* GetVTable<T>() where T : unmanaged, IVTable => T.VTable;

    /// <summary>
    ///  Stands in for a COM struct that CsWin32 generates in an assembly that references Madowaku.
    /// </summary>
    private struct TestInterface : IVTable<TestInterface, TestInterface.Vtbl>
    {
        public static void PopulateVTable(Vtbl* vtable) => vtable->Method = 42;

        [StructLayout(LayoutKind.Sequential)]
        public struct Vtbl
        {
            public IUnknown.Vtbl IUnknown;
            public nint Method;
        }
    }
}
#endif
