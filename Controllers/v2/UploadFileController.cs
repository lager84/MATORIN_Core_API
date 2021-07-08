using MATORIN_Core_API.Models;
using MATORIN_Core_API.Models.V2;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading.Tasks;



// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MATORIN_Core_API.Controllers.UploadFile.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class UploadFileController : Controller
    {

        private readonly TestDBContext _context;
        private readonly ILogger _logger;
        


        public UploadFileController(ILogger<UploadFileController> logger,TestDBContext context )
        {
            _context = context;

            _logger = logger;
            
            

        }

        
      


        ///<summary>
        ///Загрузка файлов.
        ///</summary>
        /// <remarks>
        /// 
        /// </remarks>
        [HttpPost]
        public async Task<ActionResult<Rootobject_ResponseUploadFile>> Post_UploadFile([FromForm] UploadFile_param param)
        {
            Rootobject_ResponseUploadFile lrq = new Rootobject_ResponseUploadFile();

           try {

                if (param.tokenID == null || param.sign == null)
                {
                    return lrq = new Rootobject_ResponseUploadFile
                    {
                        ResultData = new ResponseUploadFile
                        {
                            URL = "UNDEFINED",
                            URL_Prev = "UNDEFINED",
                            Result = "Fail",
                            ErrNo = "302",
                            ErrMsg = "Вы не передали параметры."
                        }
                    };
                }


                if (param.uploadedFile != null)
            {
               
                var gname = Guid.NewGuid().ToString();
                var extension = Path.GetExtension(param.uploadedFile.FileName);
               
                // путь к папке Files
                string rootpath = "C:/inetpub/wwwroot/Files/" + param.tokenID;

                string path = "C:/inetpub/wwwroot/Files/"  + param.tokenID + "/" + gname + extension;

                var urlFile = $"{Request.Scheme}://{Request.Host.Value}/Files/{param.tokenID}/{ gname }{ extension }";

                if (!Directory.Exists(rootpath))
                {
                    Directory.CreateDirectory(rootpath);
                }

                // сохраняем файл в папку Files в каталоге wwwroot
                using (var fileStream = new FileStream(path, FileMode.Create))
                {
                    await param.uploadedFile.CopyToAsync(fileStream);
                }
              

                //Делаем привью

                if (path.Substring(path.LastIndexOf(".") + 1) == "jpeg" || path.Substring(path.LastIndexOf(".") + 1) == "jpg")
                {
                    Image fromFile = Image.FromFile(path);
                    Bitmap newImage = new Bitmap(fromFile.Width, fromFile.Height);
                    using (Graphics gr = Graphics.FromImage(newImage))
                    {
                        gr.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                        gr.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        gr.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                        gr.DrawImage(fromFile, new Rectangle(0, 0, fromFile.Width / 4, fromFile.Height / 4));
                    }

                    if (path.Substring(path.LastIndexOf(".") + 1) == "jpeg")
                    {
                        newImage.Save(path.Replace(".jpeg", "_prev.jpeg"));
                    }
                    else if (path.Substring(path.LastIndexOf(".") + 1) == "jpg")
                    {
                        newImage.Save(path.Replace(".jpg", "_prev.jpg"));
                    }

                    MOBILE_FILES file_prev = new MOBILE_FILES
                    {
                        tokenID = param.tokenID,
                        sign = param.sign,
                        url = urlFile.Replace(".jpeg", "_prev.jpeg").Replace(".jpg", "_prev.jpg"),
                        datestamp = DateTime.Now.ToString()
                    };
                    _context.MOBILE_FILES.Add(file_prev);
                    _context.SaveChanges();

                }



                MOBILE_FILES file = new MOBILE_FILES
                {
                    tokenID = param.tokenID,
                    sign = param.sign,
                    url = urlFile,
                    datestamp = DateTime.Now.ToString()              
                 };
                _context.MOBILE_FILES.Add(file);
                _context.SaveChanges();

                    return lrq = new Rootobject_ResponseUploadFile
                    {
                        ResultData = new ResponseUploadFile
                        {
                            URL = urlFile,
                            URL_Prev = urlFile.Replace(".jpeg", "_prev.jpeg").Replace(".jpg", "_prev.jpg"),
                            Result = "Success",
                            ErrNo = "0",
                            ErrMsg = "OK"
                        }
                    };
                }

                return lrq = new Rootobject_ResponseUploadFile
                {
                    ResultData = new ResponseUploadFile
                    {
                        URL = "UNDEFINED",
                        URL_Prev = "UNDEFINED",
                        Result = "Fail",
                        ErrNo = "301",
                        ErrMsg = "Вы не передали файл."
                    }
                };


            }
            catch(Exception e)
            {
                return lrq = new Rootobject_ResponseUploadFile
                {
                    ResultData = new ResponseUploadFile
                    {
                    URL = "UNDEFINED",
                    URL_Prev = "UNDEFINED",
                    Result = "Fail",
                    ErrNo = "200.5",
                    ErrMsg = e.Message
                }
             };
            }

        }
    
    }
}
