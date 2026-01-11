using Microsoft.AspNetCore.Http;
using System;
using System.IO;


namespace Demo.PL.Helper
{
    public class DocumentSettings
    {
        //IFormFile=> represent file that will upload in html page
        //FolderName => that will stroe file in it
        //Upload file on server and return its name
        public static string UploadFile(IFormFile formFile,string FolderName)
        {
            //1. Get Location Path
            //bs da kda static w msh kol el files hatb2a mwgoda fi nafs el path da f 3aizen n5leh dynamix
            // string folderpath = "E:\\A- Backend .Net Course Route\\07 MVC\\Session 05\\Hagar Hossam- Session 05 Demo MVC\\Demo.PL\\wwwroot\\files\\" + FolderName;


            //   string folderpath =Directory.GetCurrentDirectory()+"\\wwwroot\\files\\" + FolderName// return Default Project current path
            // string folderpath = Path.Combine(Directory.GetCurrentDirectory(), "\\wwwroot\\files\\", FolderName);
            string folderpath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\files", FolderName);


            // Get File Name-Must be unique
            // To Make it unique use Guid

            string fileName = $"{Guid.NewGuid()}{formFile.FileName}";

            //3. Get File Path-> File Path=Folder Path+File Name
            string filePath=Path.Combine(folderpath, fileName);

            //4. Save file on server as stream(Stream=>Data per Time== elly hwa el file b y load wa7da wa7da zai youtube videp) 

            // we will use (using keyword) 3shan bnt3aml m3 unmanaged resoure zai m kona bn3ml m3 appdbcontext
            using var fileStream= new FileStream(filePath, FileMode.Create);
            formFile.CopyTo(fileStream);
            return fileName;//File name that will stored in DB
        }
        public static void DeleteFile(string fileName, string FolderName)
        {
            string filePath= Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\files", FolderName, fileName);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }
}
