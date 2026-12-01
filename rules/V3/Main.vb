'Framework entry. AddVbFile: Core eerst, daarna de features.
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\Core\Log.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\Core\Files.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\Core\Models.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\Core\RuleHost.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\Flenzen\FlensData.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\Flenzen\Compair.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\Flenzen\Vault.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\Flenzen\SaveIam.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\Flenzen\FlensRunner.vb"

Public Class RuleManager

    'nieuwe types hier registreren
    Public Shared Sub Configure(host As RuleHost)
        host.Register("Flenzen", AddressOf FlensRunner.Handle)
    End Sub

End Class

Sub Main()
    AppLog.ThisApp = ThisApplication

    Dim model As New Input With {
        .InputLength = Parameter("InputLengte"),
        .InputWidth = Parameter("InputBreedte"),
        .InputFlangeHeight = Parameter("InputFlensHoogte"),
        .InputFlangeWidth = Parameter("InputFlensBreedte"),
        .InputHoleDiameter = Parameter("InputGatDia")
    }

    Dim host As New RuleHost()
    RuleManager.Configure(host)
    host.Run(Parameter("Type"), model)
End Sub
