using System;
using System.Collections.Generic;
using System.Text;

namespace TakeXml.Application.Exceptions
{
    public class JsonXmlFileConvertException : Exception
    {
        public JsonXmlFileConvertException(string message) : base(message)
        {
        }
    }
}
