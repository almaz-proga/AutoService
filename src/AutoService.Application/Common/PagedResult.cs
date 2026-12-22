using System;
using System.Collections.Generic;
using System.Text;

namespace AutoService.Application.Common;

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
