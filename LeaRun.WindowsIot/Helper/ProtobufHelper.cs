using ProtoBuf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaRun.WindowsIot
{
    /// <summary>
    /// 功能介绍:ProtobufHelper 
    /// 作    者:lzhu
    /// 创建日期:2021/3/1 20:23:54 
    /// </summary>
    public class ProtobufHelper
    {
        public static byte[] ObjectToBytes<T>(T instance)
        {
            try
            {
                byte[] array;
                if (instance == null)
                {
                    array = Array.Empty<byte>();
                }
                else
                {
                    using MemoryStream memoryStream = new MemoryStream();
                    Serializer.Serialize(memoryStream, instance);
                    array = new byte[memoryStream.Length];
                    memoryStream.Position = 0L;
                    memoryStream.Read(array, 0, array.Length);

                }
                return array;
            }
            catch (Exception)
            {

                return Array.Empty<byte>();
            }
        }

        public static T BytesToObject<T>(byte[] bytesData)
        {
            if (bytesData.Length == 0)
            {
                return default;
            }

            try
            {
                using MemoryStream memoryStream = new MemoryStream();
                memoryStream.Write(bytesData, 0, bytesData.Length);
                memoryStream.Position = 0L;
                T result = Serializer.Deserialize<T>(memoryStream);
                return result;
            }
            catch (Exception)
            {
                return default;
            }
        }
    }
}
