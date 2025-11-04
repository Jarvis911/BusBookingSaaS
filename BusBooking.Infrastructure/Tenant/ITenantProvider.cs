using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusBooking.Infrastructure.Tenant
{
    internal class ITenantProvider
    {
        Guid? GetCompanyId();
        bool IsSuperAdminContext();
    }
}
