using System.Collections.Generic;

namespace AntDesign
{
    /// <summary>Provides the changed row and current selection after a row checkbox changes.</summary>
    public sealed class TableRowSelectionEventArgs
    {
        /// <summary>The row record whose selection changed.</summary>
        public object Record { get; }

        /// <summary>Whether the row is selected after the change.</summary>
        public bool Selected { get; }

        /// <summary>All currently selected row records.</summary>
        public IReadOnlyList<object> SelectedRows { get; }

        internal TableRowSelectionEventArgs(object record, bool selected, IReadOnlyList<object> selectedRows)
        {
            Record = record;
            Selected = selected;
            SelectedRows = selectedRows;
        }
    }
}
