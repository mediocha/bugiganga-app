using System;
using System.IO;
using System.Drawing;

namespace PdfSplitter
{
    public static class AppIcon
    {
        public static Icon GetIcon()
        {
            // O Path.Combine junta os pedaços usando a barra correta do sistema operacional
            string caminho = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "bugiganga_logo.ico");
            
            return new Icon(caminho);
        }
    }
}