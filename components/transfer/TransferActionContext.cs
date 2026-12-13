using System;
using System.Threading.Tasks;

namespace AntDesign;

/// <summary>State and move command for one of the Transfer action buttons.</summary>
public sealed record TransferActionContext(TransferDirection Direction, bool Disabled, Func<Task> MoveAsync);
