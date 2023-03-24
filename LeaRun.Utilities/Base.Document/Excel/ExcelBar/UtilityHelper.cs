using System;
using System.Text;
using System.IO;
using NPOI.HSSF.UserModel;
using NPOI.HPSF;
using NPOI.POIFS.FileSystem;
using NPOI.SS.UserModel;
using System.Data;
using NPOI.XSSF.UserModel;
using System.Drawing;
using System.Windows.Forms;

namespace LeaRun.Utilities
{
    public  class UtilityHelper
    {
        static void DataTableExportToExcel(DataTable dt)
        {
            ISheet sheet1 = hssfworkbook.GetSheet("Sheet1");
            IRow row = null;//数据行
            ICell cell = null;//数据行中的某列

            int iCount = dt.Rows.Count;
            for (int i = 0; i < iCount - 1; i++)//循环次数:数据行-1，因为已经默认添加了一行Excel单元行。
            {
                //从第二行复制出新行，主要是单元格的属性已经在第二行中设置好。
                sheet1.CopyRow(1, 1 + 1 + i);
            }
            #region 循环插入数据
            if (dt != null && dt.Rows.Count > 0 && dt.Columns.Count > 0)
            {
                
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    row = sheet1.GetRow(i);
                    if (row != null)
                    {
                        for (int j = 0; j < dt.Columns.Count; j++)
                        {
                            cell = row.GetCell(j);
                            cell.SetCellValue(dt.Rows[i][j].ToString());
                        }
                     
                    }



                }
            }


            //create cell on rows, since rows do already exist,it's not necessary to create rows again.
            //sheet1.GetRow(1).GetCell(1).SetCellValue(200200);
            //sheet1.GetRow(2).GetCell(1).SetCellValue(300);
            //sheet1.GetRow(3).GetCell(1).SetCellValue(500050);
            //sheet1.GetRow(4).GetCell(1).SetCellValue(8000);
            //sheet1.GetRow(5).GetCell(1).SetCellValue(110);
            //sheet1.GetRow(6).GetCell(1).SetCellValue(100);
            //sheet1.GetRow(7).GetCell(1).SetCellValue(200);
            //sheet1.GetRow(8).GetCell(1).SetCellValue(210);
            //sheet1.GetRow(9).GetCell(1).SetCellValue(2300);
            //sheet1.GetRow(10).GetCell(1).SetCellValue(240);
            //sheet1.GetRow(11).GetCell(1).SetCellValue(180123);
            //sheet1.GetRow(12).GetCell(1).SetCellValue(150);
            #endregion

            //Force excel to recalculate all the formula while open
            sheet1.ForceFormulaRecalculation = true;

            WriteToFile();
        }

     
        //static void Main(string[] args)
        //{
        //    InitializeWorkbook();

           
        //}
        public static int LoadImage(string path, HSSFWorkbook wb)
        {
            FileStream file = new FileStream(path, FileMode.Open, FileAccess.Read);
            byte[] buffer = new byte[file.Length];
            file.Read(buffer, 0, (int)file.Length);
            return wb.AddPicture(buffer, PictureType.JPEG);

        }

        static HSSFWorkbook hssfworkbook;

        static void WriteToFile()
        {
            //Write the stream data of workbook to the root directory
            FileStream file = new FileStream(@"test.xls", FileMode.Create);
            hssfworkbook.Write(file);
            file.Close();
        }

        public static void InitializeWorkbook(DataTable dt, string path,string name, int pictureStartIndex,int valueIndex)
        {
            //read the template via FileStream, it is suggested to use FileAccess.Read to prevent file lock.
            //book1.xls is an Excel-2007-generated file, so some new unknown BIFF records are added. 
            //FileStream file = new FileStream(@"template/book1.xls", FileMode.Open,FileAccess.Read);
            FileStream file = new FileStream(path+name, FileMode.Open, FileAccess.Read);
            hssfworkbook = new HSSFWorkbook(file);

            DocumentSummaryInformation dsi = PropertySetFactory.CreateDocumentSummaryInformation();
            dsi.Company = "NPOI Team";
            hssfworkbook.DocumentSummaryInformation = dsi;

            //create a entry of SummaryInformation
            SummaryInformation si = PropertySetFactory.CreateSummaryInformation();
            si.Subject = "NPOI SDK Example";
            hssfworkbook.SummaryInformation = si;

            //DataTableExportToExcel(dt);
            DataTableToExcel(dt, name, pictureStartIndex, valueIndex);
        }
        public static void InitializeWorkbookOnePic(DataTable dt, string path, string name, int pictureStartIndex, int valueIndex)
        {
            FileStream file = new FileStream(path + name, FileMode.Open, FileAccess.Read);
            hssfworkbook = new HSSFWorkbook(file);

            DocumentSummaryInformation dsi = PropertySetFactory.CreateDocumentSummaryInformation();
            dsi.Company = "NPOI Team";
            hssfworkbook.DocumentSummaryInformation = dsi;

            //create a entry of SummaryInformation
            SummaryInformation si = PropertySetFactory.CreateSummaryInformation();
            si.Subject = "NPOI SDK Example";
            hssfworkbook.SummaryInformation = si;

            DataTableToExcelOnePic(dt, name, pictureStartIndex, valueIndex);
        }


        /// <summary>
        /// 将excel导入到datatable
        /// </summary>
        /// <param name="filePath">excel路径</param>
        /// <param name="isColumnName">第一行是否是列名</param>
        /// <returns>返回datatable</returns>
        public static DataTable ExcelToDataTable(string filePath, bool isColumnName)
        {
            DataTable dataTable = null;
            FileStream fs = null;
            DataColumn column = null;
            DataRow dataRow = null;
            IWorkbook workbook = null;
            ISheet sheet = null;
            IRow row = null;
            ICell cell = null;
            int startRow = 0;
            try
            {
                using (fs = File.OpenRead(filePath))
                {
                    // 2007版本
                    if (filePath.IndexOf(".xlsx") > 0)
                        workbook = new XSSFWorkbook(fs);
                    // 2003版本
                    else if (filePath.IndexOf(".xls") > 0)
                        workbook = new HSSFWorkbook(fs);

                    if (workbook != null)
                    {
                        sheet = workbook.GetSheetAt(0);//读取第一个sheet，当然也可以循环读取每个sheet
                        dataTable = new DataTable();
                        if (sheet != null)
                        {
                            int rowCount = sheet.LastRowNum;//总行数
                            if (rowCount > 0)
                            {
                                IRow firstRow = sheet.GetRow(0);//第一行
                                int cellCount = firstRow.LastCellNum;//列数

                                //构建datatable的列
                                if (isColumnName)
                                {
                                    startRow = 1;//如果第一行是列名，则从第二行开始读取
                                    for (int i = firstRow.FirstCellNum; i < cellCount; ++i)
                                    {
                                        cell = firstRow.GetCell(i);
                                        if (cell != null)
                                        {
                                            if (cell.StringCellValue != null)
                                            {
                                                column = new DataColumn(cell.StringCellValue);
                                                dataTable.Columns.Add(column);
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    for (int i = firstRow.FirstCellNum; i < cellCount; ++i)
                                    {
                                        column = new DataColumn("column" + (i + 1));
                                        dataTable.Columns.Add(column);
                                    }
                                }

                                //填充行
                                for (int i = startRow; i <= rowCount; ++i)
                                {
                                    row = sheet.GetRow(i);
                                    if (row == null) continue;

                                    dataRow = dataTable.NewRow();
                                    for (int j = row.FirstCellNum; j < cellCount; ++j)
                                    {
                                        cell = row.GetCell(j);
                                        if (cell == null)
                                        {
                                            dataRow[j] = "";
                                        }
                                        else
                                        {
                                            //CellType(Unknown = -1,Numeric = 0,String = 1,Formula = 2,Blank = 3,Boolean = 4,Error = 5,)
                                            switch (cell.CellType)
                                            {
                                                case CellType.BLANK:
                                                    dataRow[j] = "";
                                                    break;
                                                case CellType.NUMERIC:
                                                    short format = cell.CellStyle.DataFormat;
                                                    //对时间格式（2015.12.5、2015/12/5、2015-12-5等）的处理
                                                    if (format == 14 || format == 31 || format == 57 || format == 58)
                                                        dataRow[j] = cell.DateCellValue;
                                                    else
                                                        dataRow[j] = cell.NumericCellValue;
                                                    break;
                                                case CellType.STRING:
                                                    dataRow[j] = cell.StringCellValue;
                                                    break;
                                            }
                                        }
                                    }
                                    dataTable.Rows.Add(dataRow);
                                }
                            }
                        }
                    }
                }
                return dataTable;
            }
            catch (Exception)
            {
                if (fs != null)
                {
                    fs.Close();
                }
                return null;
            }
        }

        /// <summary>
        /// 拷贝现有格式，导入数据，包含图片（条形码）数据
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="pictureStartIndex">左上角开始的index</param>
        /// <returns></returns>
        public static bool DataTableToExcel(DataTable dt,string filePath,int pictureStartIndex,int valueIndex)
        {
            bool result = false;
            //IWorkbook workbook = null;
            FileStream fs = null;
            IRow row = null;
            ISheet sheet = null;
            ICell cell = null;
            try
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    //workbook = new HSSFWorkbook();
                    sheet = hssfworkbook.GetSheet("Sheet1");//创建一个名称为Sheet0的表
                    int rowCount = dt.Rows.Count;//行数
                    int columnCount = dt.Columns.Count;//列数
                   
                    for (int i = 0; i < rowCount - 1; i++)//循环次数:数据行-1，因为已经默认添加了一行Excel单元行。
                    {
                        //从第二行复制出新行，主要是单元格的属性已经在第二行中设置好。
                        sheet.CopyRow(1, 1 + 1 + i);
                        sheet.GetRow(1 + 1 + i).Height = sheet.GetRow(1).Height;
                    }
                    //设置列头
                    //row = sheet.CreateRow(0);//excel第一行设为列头
                    //for (int c = 0; c < columnCount; c++)
                    //{
                    //    cell = row.CreateCell(c);
                    //    cell.SetCellValue(dt.Columns[c].ColumnName);
                    //}

                    //设置每行每列的单元格,
                    for (int i = 0; i < rowCount; i++)
                    {
                        //row = sheet.CreateRow(i + 1);
                        row = sheet.GetRow(i+1);
                        for (int j = 0; j < columnCount; j++)
                        {
                            //cell = row.CreateCell(j);//excel第二行开始写入数据
                            cell = row.GetCell(j);
                            cell.SetCellValue(dt.Rows[i][j].ToString());
                        }
                        #region 生成条形码
                        BarCodeHelper _Code = new BarCodeHelper();
                        _Code.ValueFont = new Font("宋体", 10);
                        string str = dt.Rows[i][valueIndex].ToString();

                        Bitmap imgTemp = _Code.GetCodeImage(str, BarCodeHelper.Encode.Code128A);
                        imgTemp.Save(AppDomain.CurrentDomain.BaseDirectory + "\\image\\" + str + ".gif", System.Drawing.Imaging.ImageFormat.Gif);
                        imgTemp.Dispose();
                        #endregion

                        #region 插入图片
                        HSSFPatriarch patriarch = (HSSFPatriarch)sheet.CreateDrawingPatriarch();
                        HSSFClientAnchor anchor;
                        anchor = new HSSFClientAnchor(0, 0, 0, 255, pictureStartIndex, i + 1, pictureStartIndex+1, i + 1);
                        anchor.AnchorType = 2;
                        HSSFPicture picture = (HSSFPicture)patriarch.CreatePicture(anchor, LoadImage(System.AppDomain.CurrentDomain.BaseDirectory + "\\image\\" + str + ".gif", hssfworkbook));
                        
                        //picture.Resize();
                        #endregion
                    }
                    FolderBrowserDialog folder = new FolderBrowserDialog();
                    if (folder.ShowDialog() == DialogResult.OK)
                    {
                        using (fs = File.OpenWrite(folder.SelectedPath + @"\"+filePath))
                        {
                            hssfworkbook.Write(fs);//向打开的这个xls文件中写入数据
                            result = true;
                            folder.Dispose();
                        }
                    }
                }
                return result;
            }
            catch (Exception )
            {
                if (fs != null)
                {
                    fs.Close();
                }
                return false;
            }
        }

        /// <summary>
        /// 只有开头一个独立的图片（条形码）
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="filePath"></param>
        /// <param name="pictureStartIndex"></param>
        /// <param name="valueIndex"></param>
        /// <returns></returns>
        public static bool DataTableToExcelOnePic(DataTable dt, string filePath, int pictureStartIndex, int valueIndex)
        {
            bool result = false;
            //IWorkbook workbook = null;
            FileStream fs = null;
            IRow row = null;
            ISheet sheet = null;
            ICell cell = null;
            try
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    sheet = hssfworkbook.GetSheet("Sheet1");
                    int rowCount = dt.Rows.Count;
                    int columnCount = dt.Columns.Count;

                    for (int i = 0; i < rowCount - 1; i++)
                    {
                        sheet.CopyRow(2, 1 + 2 + i);
                        sheet.GetRow(1 + 2 + i).Height = sheet.GetRow(2).Height;
                    }
                    #region 生成条形码
                    BarCodeHelper _Code = new BarCodeHelper();
                    _Code.ValueFont = new Font("宋体", 10);
                    string str = dt.Rows[0][0].ToString();

                    Bitmap imgTemp = _Code.GetCodeImage(str, BarCodeHelper.Encode.Code128A);
                    imgTemp.Save(AppDomain.CurrentDomain.BaseDirectory + "\\image\\" + str + ".gif", System.Drawing.Imaging.ImageFormat.Gif);
                    imgTemp.Dispose();
                    #endregion

                    #region 插入图片
                    HSSFPatriarch patriarch = (HSSFPatriarch)sheet.CreateDrawingPatriarch();
                    HSSFClientAnchor anchor;
                    anchor = new HSSFClientAnchor(0, 0, 0, 255, pictureStartIndex, 0, pictureStartIndex + 2, 0);
                    anchor.AnchorType = 2;
                    HSSFPicture picture = (HSSFPicture)patriarch.CreatePicture(anchor, LoadImage(System.AppDomain.CurrentDomain.BaseDirectory + "\\image\\" + str + ".gif", hssfworkbook));

                    //picture.Resize();
                    #endregion
                    for (int i = 0; i < rowCount; i++)
                    {
                        row = sheet.GetRow(i + 2);
                        for (int j = 0; j < columnCount; j++)
                        {
                            cell = row.GetCell(j);
                            cell.SetCellValue(dt.Rows[i][j].ToString());
                        }
                        
                    }
                    FolderBrowserDialog folder = new FolderBrowserDialog();
                    if (folder.ShowDialog() == DialogResult.OK)
                    {
                        using (fs = File.OpenWrite(folder.SelectedPath + @"\" + filePath))
                        {
                            hssfworkbook.Write(fs);//向打开的这个xls文件中写入数据
                            result = true;
                            folder.Dispose();
                        }
                    }
                }
                return result;
            }
            catch (Exception )
            {
                if (fs != null)
                {
                    fs.Close();
                }
                return false;
            }
        }
    }
}
