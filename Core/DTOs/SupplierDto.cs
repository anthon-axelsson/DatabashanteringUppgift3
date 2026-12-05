using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public record SupplierDto(
    int SupplierId,
    string Name,
    string Address,
    string ContactPerson,
    string Phone,
    string Email
);
}