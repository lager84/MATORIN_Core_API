using HotChocolate;
using MATORIN_Core_API.Models;
using MATORIN_Core_API.Models.V2;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MATORIN_Core_API.GraphQL
{
    public class Query
    {


        public IQueryable<sp_QUICK_API_Get_accural_payments> Get_accural_payments([Service] TestDBContext context, sp_QUICK_API_Get_accural_payments_param param1) =>

          context.sp_QUICK_API_Get_accural_payments.FromSqlRaw("sp_QUICK_API_Get_accural_payments {0} , {1}, {2}, {3}", param1.id, param1.login, param1.month, param1.type);


    }
}
