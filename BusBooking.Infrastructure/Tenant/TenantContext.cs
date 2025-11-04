using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusBooking.Infrastructure.Tenant
{
    public static class TenantContext
    {
        [ThreadStatic]
        private static Guid? _companyId;


        public static Guid? CompanyId
        {
            get => _companyId;
            set => _companyId = value;
        }


        public static void Clear() => _companyId = null;
    }
}
