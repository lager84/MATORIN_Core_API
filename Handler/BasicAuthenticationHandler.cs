using MATORIN_Core_API.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Tasks;

namespace MATORIN_Core_API.Handler
{
    public class BasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private readonly TestDBContext _context;
        

        public BasicAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            TestDBContext context,
            ISystemClock clock) : base(options, logger , encoder , clock)
        {
            _context = context;
             
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
             if (!Request.Headers.ContainsKey("Authorization"))
                return AuthenticateResult.Fail("Authorization header was not found");

             try
            {

                var authenticationHeaderValue = AuthenticationHeaderValue.Parse(Request.Headers["Authorization"]);
                var bytes = Convert.FromBase64String(authenticationHeaderValue.Parameter);
                string[] credentials = Encoding.UTF8.GetString(bytes).Split(":");
                string login = credentials[0];
                string password = credentials[1];

                 var user = await Task.Run(() =>  _context.UsersExecApi.Where(user => user.Login == login && user.Password == password).FirstOrDefault());
                

                if (user == null)
                  return  AuthenticateResult.Fail("Invalid username or password");
                else
                {
                    var claims = new[] { new Claim(ClaimTypes.Name, user.Login) };
                    var identity = new ClaimsIdentity(claims, Scheme.Name);
                    var principal = new ClaimsPrincipal(identity);
                    var ticket = new AuthenticationTicket(principal, Scheme.Name);

                    return  AuthenticateResult.Success(ticket);

                    
                }


            }
            catch (Exception)
            {

                return AuthenticateResult.Fail("Error has occured");
                
            }
                        

        }
      
    }
}
