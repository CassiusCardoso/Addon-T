using TESTE_Projeto.Model;

namespace TESTE_Projeto
{
    class vPainel
    {
        internal static SAPbouiCOM.Form oForm;
        internal static void Form()
        {
            SAPbouiCOM.Application oApplication = Parametros.SBO_Application;
            SAPbobsCOM.Company oCompany = Parametros.oCompany;

            oForm = Parametros.LAB1.CriaForm
                (
                ref oApplication,
                "mDS_Teste",
                SAPbouiCOM.BoFormMode.fm_OK_MODE,
                SAPbouiCOM.BoFormBorderStyle.fbs_Sizable,
                "TESTE",
                400, 250, 100, 200
                );

            oForm.Freeze(true);

            oForm.Freeze(false);
        }
    }
}
