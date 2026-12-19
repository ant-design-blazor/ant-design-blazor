// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Diagnostics.CodeAnalysis;

namespace AntDesign
{
#if NETCOREAPP3_1_OR_GREATER
    public class QuickTable<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TItem> : Table<TItem>
#else
    public class QuickTable<TItem> : Table<TItem>
#endif
    {
        public QuickTable()
        {
            Quick = true;
        }
    }
}
