
using Aspose.Pdf;
using Aspose.Pdf.Devices;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace LeaRun.WebApp.Areas.PMC.Models
{
    public class PDFConvertHelper
    {
        public static bool Pdf2ImageConverter(out string html, string convertFile, string name, string dirPath = null, bool ignoreExist = true)
        {
            html = "";
            try
            {
                //open document
                Document pdfDocument = new Document(convertFile);
                string dirName = convertFile.Substring(convertFile.LastIndexOf('\\') + 1); //转换后的图片存放目录

                dirPath = dirPath ?? string.Format("D:/pdfconvert/{0}/", dirName.Split('.')[0]);

                if (!Directory.Exists(dirPath))
                {
                    Directory.CreateDirectory(dirPath);
                }
                else
                {
                    if (ignoreExist)
                    {
                        Directory.Delete(dirPath.Substring(0, dirPath.Length - 1), true);
                        Directory.CreateDirectory(dirPath);
                    }
                    else
                    {
                        return true;
                    }
                }

                for (var i = 0; i < pdfDocument.Pages.Count; i++)
                {
                    using (FileStream imageStream = new FileStream(string.Format("{0}\\{1}.png", dirPath, (i + 1)), FileMode.Create))
                    {
                        Resolution resolution = new Resolution(200);
                        JpegDevice jpegDevice = new JpegDevice(resolution, 200);
                        jpegDevice.Process(pdfDocument.Pages[i + 1], imageStream);
                        System.Drawing.Image image = System.Drawing.Image.FromStream(imageStream);
                        int width = image.Width;
                        int height = image.Height;
                        imageStream.Close();
                        ImageHelper ih = new ImageHelper();

                        //   ih.CaptureImage(string.Format("{0}/{1}.png", dirPath, (i + 1)), -125, 0, string.Format("{0}/{1}.png", dirPath, "J" + (i + 1)), width, height);
                        FileStream stream = new FileStream(string.Format("{0}\\{1}.png", dirPath, (i + 1)), FileMode.Open);
                        ih.CutForCustom(stream, string.Format("{0}/{1}.png", dirPath, "J" + (i + 1)), width - 260, height, 100);

                        html += string.Format("{0}/{1}.png", dirPath, "J" + (i + 1)) + "*";
                    }
                }

                html = html.Substring(0, html.Length - 1);
                return true;
            }
            catch (Exception ex)
            {
                string s = ex.StackTrace;
                return false;
            }
        }

    }
}