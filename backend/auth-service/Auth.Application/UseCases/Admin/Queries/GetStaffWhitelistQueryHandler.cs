using Auth.Application.DTOs;
using Auth.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auth.Application.UseCases.Admin.Queries;

public class GetStaffWhitelistQueryHandler
    : IRequestHandler<GetStaffWhitelistQuery, IReadOnlyList<StaffWhitelistItemDto>>
{
    private readonly IStaffWhitelistRepository _whitelist;

    public GetStaffWhitelistQueryHandler(IStaffWhitelistRepository whitelist)
    {
        _whitelist = whitelist;
    }

    public async Task<IReadOnlyList<StaffWhitelistItemDto>> Handle(
        GetStaffWhitelistQuery request,
        CancellationToken ct)
    {
        var entries = await _whitelist.GetAllAsync(ct);

        return entries
            .Select(x => new StaffWhitelistItemDto(
                x.Id,
                x.Email,
                x.Role.Name,
                x.CreatedAt))
            .ToList();
    }
}
