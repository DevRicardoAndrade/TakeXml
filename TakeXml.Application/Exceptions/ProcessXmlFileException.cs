using System;
using System.Collections.Generic;
using System.Text;
using TakeXml.Domain.Entities;

namespace TakeXml.Application.Exceptions
{

    public class ProcessXmlFileException : Exception
    {
        public XmlFile Item { get; private set; }
        
        public ProcessXmlFileException(string message, XmlFile item) : base(message)
        {
            Item = item;
        }   
    }
}
