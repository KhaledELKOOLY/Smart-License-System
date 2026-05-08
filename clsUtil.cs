using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace Smart_License_System
{
    public class clsUtil
    {
        public static string GenerateGUID()
        {
            return Guid.NewGuid().ToString();
        }

        public static bool CreateFolderIfDoesNotExist(string FolderPath)
        {
            if(!Directory.Exists(FolderPath))
            {
                Directory.CreateDirectory(FolderPath);
                return true;
            }
            return false;
        }


        public static string ReplaceFileNameWithGUID(string sourceFile)
        {
            FileInfo fi = new FileInfo(sourceFile);

            string newFileName = GenerateGUID() + fi.Extension;
            

            return newFileName;
        }


        public static bool CopyImageToProjectImagesFolder(ref string sourceFile)
        {
            string destinationFolder = @"C:\DVLD-People-Images\";

            CreateFolderIfDoesNotExist(destinationFolder);
            
                
            

            string newFileName = ReplaceFileNameWithGUID(sourceFile);

            string destinationPath = destinationFolder + newFileName;
            try
            {

                File.Copy(sourceFile, destinationPath, true);
            }
            catch(IOException iox)
            {
                MessageBox.Show(iox.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            sourceFile = destinationPath;

            return true;
        }

    }
}
