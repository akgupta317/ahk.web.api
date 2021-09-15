using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace AHKAPIs.Controllers
{
    [ApiController]
    [Route("[controller]")]
   public class FileUploadController: ControllerBase
   {
       private static IWebHostEnvironment _webHostEnvironment;

       public FileUploadController(IWebHostEnvironment webHostEnvironment)
       {
           _webHostEnvironment = webHostEnvironment;
       }

       [HttpPost]
       [Authorize]
       [Route("uploadFile")]
       public async Task<string> Upload([FromForm] UploadFile objFile)
       {
           if (objFile.file.Length > 0)
           {
               if (!Directory.Exists(_webHostEnvironment.WebRootPath + "\\Images\\" + objFile.storeId))
               {
                   Directory.CreateDirectory(_webHostEnvironment.WebRootPath + "\\Images\\" + objFile.storeId);
               }

               using (FileStream fileStream = System.IO.File.Create(_webHostEnvironment.WebRootPath + "\\Images\\" + objFile.storeId +"\\"+ objFile.file.FileName))
               {
                   objFile.file.CopyTo(fileStream);
                   fileStream.Flush();
                   return "\\Images\\"+ objFile.storeId + "\\" + objFile.file.FileName;
               }
           }
           else
           {
               return "file upload fail";
           }

       }

       [HttpGet]
       [Route("GetFile")]
       public FileContentResult GetFile(string fileName, string storeId)
       {
           var filePath = _webHostEnvironment.WebRootPath + "\\Images\\" + storeId+"\\" + fileName;
           return File(System.IO.File.ReadAllBytes(filePath),
               "application/octet-stream", fileName);
       }

    }
}
