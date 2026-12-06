using System.Diagnostics.CodeAnalysis;

namespace AntDesign.Internal;

#if NETCOREAPP3_1_OR_GREATER
public partial class TableRowWrapper<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TItem>
#else
public partial class TableRowWrapper<TItem>
#endif
{
}
