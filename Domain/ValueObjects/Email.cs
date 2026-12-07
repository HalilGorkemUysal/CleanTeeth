using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ValueObjects
{
    public record Email //record şunu söyler: "İçerikleri aynıysa bunlar aynı şeydir."
    {                         //Değer aynıysa nesne de aynıdır.
        public string Value { get; } = null!;//Bu değer okunabilir ama değiştirilemez.
                                             //Yalnızca nesne oluşturulurken bir kere atanır.

        public Email() { }
        public Email(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new BusinessRuleException($"The {nameof(email)} is required");
            }
            if (!email.Contains("@"))
            {
                throw new BusinessRuleException($"The {nameof(email)} is not valid");
            }

            Value = email;
        }
    }
}
