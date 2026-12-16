using System;
using System.Collections.Generic;
using System.Text;

namespace AutoService.Domain.Common
{
    public static class Guard
    {
        public static string NotEmpty(string? value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new DomainException($"Поле «{fieldName}» обязательно для заполнения.");
            }
            return value.Trim();
        }
    }

}
