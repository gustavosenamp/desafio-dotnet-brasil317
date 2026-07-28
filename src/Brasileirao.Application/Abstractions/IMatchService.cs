using Brasileirao.Application.DTOs;
using Brasileirao.Domain.Common;

namespace Brasileirao.Application.Abstractions;

public interface IMatchService
{
    Task<Result> RegisterAsync(
        RegisterMatchDto request,
        CancellationToken cancellationToken);
}
