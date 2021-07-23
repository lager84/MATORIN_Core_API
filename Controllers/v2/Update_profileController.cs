using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using IdentityModel;
using MATORIN_Core_API.Models.V2;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MATORIN_Core_API.Models.v2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class Update_profileController : Controller
    {
        private readonly TestDBContext _context;
        private readonly ApplicationDbContext _contextappdb;
        private readonly UserManager<ApplicationUser> _userManager;

        public Update_profileController(TestDBContext context , ApplicationDbContext contextappdb , UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _contextappdb = contextappdb;
            _userManager = userManager;
        }

        /// <summary>
        /// Обновление профиля
        /// </summary>
        /// <remarks>
        /// Тестовый запрос:
        ///
        ///     POST /Update_profile
        ///     
        /// {
        /// 
        ///  "email":"test@test.ru",
        ///  
        ///  "family_name":"Пупкин",
        ///  
        ///  "name":"Василий",
        ///  
        ///  "given_name":"Васильевич",
        ///  
        ///  "picture":"http://upravbot.ru/files/img1.jpg",
        ///  
        ///
        /// }
        /// 
        /// </remarks>
        // POST api/<controller>
        [HttpPost]
        public async Task<ActionResult<Rootobject_sp_QUICK_API_update_profile>> Post_Update_profile([FromBody] sp_QUICK_API_update_profile_param param)
        {
            Rootobject_sp_QUICK_API_update_profile erp = new Rootobject_sp_QUICK_API_update_profile();

            try
            {

                var user = await _userManager.FindByNameAsync(param.email);

            if(user == null)
            {
                erp = new Rootobject_sp_QUICK_API_update_profile
                {
                    ResultData = new Resultdata_sp_QUICK_API_update_profile
                    {
                        Result = "Fail",
                        ErrNo = "301",
                        ErrMsg = "Ошибка профиль не найден."
                    }
                };
                return erp;
            }

            //var Claims = await _userManager.GetClaimsAsync(user);
           

            var NewClims = new Claim[]{
                            new Claim(JwtClaimTypes.Name, param.name),
                            new Claim(JwtClaimTypes.GivenName, param.given_name == null ? "" : param.given_name ),
                            new Claim(JwtClaimTypes.FamilyName, param.family_name),
                            new Claim(JwtClaimTypes.Picture, param.picture)};

            var OldClims = new Claim[]{
                            new Claim(JwtClaimTypes.Name, user.FirstName),
                            new Claim(JwtClaimTypes.GivenName, user.MiddleName == null ? "" : user.MiddleName ),
                            new Claim(JwtClaimTypes.FamilyName, user.SecondName),
                            new Claim(JwtClaimTypes.Picture, user.Picture == null ? "" : user.Picture)};


            await _userManager.RemoveClaimsAsync(user, OldClims);

            await _userManager.AddClaimsAsync(user, NewClims);

            


            user.FirstName = param.name;
            user.SecondName = param.family_name;
            user.MiddleName = param.given_name;
            user.Picture = param.picture;

            await _userManager.UpdateAsync(user);

         
            
            
                    erp = new Rootobject_sp_QUICK_API_update_profile
                    {
                        ResultData = new Resultdata_sp_QUICK_API_update_profile
                        {
                            Result = "Success",
                            ErrNo = "0",
                            ErrMsg = "Данные профиля сохранены!",

                        }
                    };

                    return erp;
                

                

            }
            catch (Exception e)
            {
                erp = new Rootobject_sp_QUICK_API_update_profile
                {
                    ResultData = new Resultdata_sp_QUICK_API_update_profile
                    {
                        Result = "Fail",
                        ErrNo = "666",
                        ErrMsg = e.Message
                    }
                };
                return erp;

            }
        }

        
    }
}
