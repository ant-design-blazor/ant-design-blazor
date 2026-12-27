using System.Collections.Generic;
using Microsoft.AspNetCore.Components;

namespace AntDesign
{
    internal interface IColumnFilterTemplate
    {
        object GetFieldValue(object item);
        IReadOnlyList<AdvancedFilterOption> GetFilterOptions(IEnumerable<object> items);
        RenderFragment RenderFilterValue(object item, object value);
    }
}
