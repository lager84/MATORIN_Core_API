using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MATORIN_Core_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MATORIN_Core_API.Controllers.v2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class InsertNotGilController : Controller
    {
        private readonly KvorumContext _context;

        public InsertNotGilController(KvorumContext context)
        {
            _context = context;
        }
        
        [HttpPost]
        public async Task<ActionResult<Root_InsertNotGil>> Post_InsertNotGil()
        {
            var typeRoom = new int[] {12}; //6,7,9,10,11,15,18,20,21,30,35,//37, //180

            var obj = await _context.OBJECT.AsNoTracking().ToListAsync();

            //obj.RemoveAll(c => c.OBJECT_ID <= 318);

            //foreach (var t in typeRoom)
            //{


            //    foreach (var o in obj)
            //    {
            //        try
            //        {
            //            var guid = Guid.NewGuid().ToString();

            //            var room = await _context.Insert_Room.FromSqlRaw("Insert_Room {0},{1},{2},{3},{4},{5},{6},{7},{8}", o.OBJECT_ID, "1", "1", "1", "2", t, "0", "0", "0").AsNoTracking().ToListAsync();



            //            var fls = await _context.INSERT_PER_SCORE_test.FromSqlRaw("INSERT_PER_SCORE_test {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12}", guid, guid, room[0].ROOM_ID, "0", "0", "0", "0", "2", Guid.NewGuid().ToString(), "", o.OBJECT_ID, "tex@tex.ru", "_ТехПомещение_").AsNoTracking().ToListAsync();



            //            var ind = await _context.UPDATE_OR_INSERT_INDIVIDUAL.FromSqlRaw("UPDATE_OR_INSERT_INDIVIDUAL {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10}", "_ТехПомещение_", "tex@tex.ru", "(222) 222-22-50", "0", "0", fls[0].ID, 2, "", o.OBJECT_ID, guid, 0).AsNoTracking().ToListAsync();

            //            var bitr = await _context.sp_CreateBitrixAccount.FromSqlRaw("sp_CreateBitrixAccount {0}", guid).AsNoTracking().ToListAsync();
            //        }
            //        catch (Exception e)
            //        {

            //        }
            //    }
            //}

            Root_InsertNotGil rm = new Root_InsertNotGil();
            rm.Result = "ok";

            return rm;

        }
    }

    public class Root_InsertNotGil
    {
        public string Result { get; set; }
    }
}