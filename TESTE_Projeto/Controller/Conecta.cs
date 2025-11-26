using System;
using System.Collections.Generic;
using System.Text;
using TESTE_Projeto.Model;

namespace TESTE_Projeto.Controller
{
    class Conecta
    {
        SAPbobsCOM.Company oCompany;
        SAPbouiCOM.Application SBO_Application;

        private void SetApplication()
        {
            Parametros parameters = new Parametros();
            SBO_Application = Parametros.SBO_Application;
            oCompany = Parametros.oCompany;
        }

        public Conecta()
        {
            SetApplication();

            Parametros.LAB1.CriarMenu(ref SBO_Application, "mTeste", "LA TESTE", 0);
            Parametros.LAB1.CriarMenuItem(ref SBO_Application, "mTeste", "mDS_Teste", "Teste");

            SBO_Application.AppEvent += new SAPbouiCOM._IApplicationEvents_AppEventEventHandler(Eventos.SBO_Application_AppEvent);

        }
    }
}
