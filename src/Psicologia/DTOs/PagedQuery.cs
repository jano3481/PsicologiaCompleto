using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{
    public record PagedQuery(string? Q = null, int Page = 1, int Size = 50);
    public record IdOnly(int Id);
}
