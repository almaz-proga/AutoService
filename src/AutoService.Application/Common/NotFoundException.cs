using System;
using System.Collections.Generic;
using System.Text;

namespace AutoService.Application.Common;

public class NotFoundException(string entityName, object key)
    : Exception($"{entityName} с идентификатором {key} не найден.");

