using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MATORIN_Core_API.Controllers.v2
{


    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class Terminal_statusController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;

        public Terminal_statusController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }


        // GET: api/<controller>
        [HttpGet]
        public async Task<ActionResult<string>>Terminal_statusGet()
        {

            //  var request = new HttpRequestMessage(HttpMethod.Get,
            // "/tun_info");

          

            HttpClient client = _clientFactory.CreateClient("Terminal");
                       

            var response = await client.GetStringAsync("/tun_status");



            // var response = await client.SendAsync(request);

            return Content(response, "application/json");
        }

       

     
    }
}
