using System;
using System.Collections.Generic;
using System.Text;

namespace TESTE_Projeto.Model
{
    public class Parametros
    {
        private static LAB1.Principal _LAB1;
        public static LAB1.Principal LAB1 { get; set; }

        private static SAPbobsCOM.Company _oCompany;
        public static SAPbobsCOM.Company oCompany { get; set; }

        private static SAPbouiCOM.Application _SBO_Application;
        public static SAPbouiCOM.Application SBO_Application { get; set; }

        private static vPainel _vPainel;
        public static vPainel vPainel { get; set; }

    }
}
