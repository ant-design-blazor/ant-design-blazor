using System.Diagnostics.CodeAnalysis;
using AntDesign.TableModels;
using Microsoft.AspNetCore.Components;

namespace AntDesign.Internal;

#if NETCOREAPP3_1_OR_GREATER
public partial class TableRowWrapper<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TItem>
#else
public partial class TableRowWrapper<TItem>
#endif
{
    [Parameter]
    public RowData<TItem> RowData { get; set; }

    [Parameter]
    public RenderFragment ChildContent { get; set; }
}
