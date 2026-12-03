'Framework entry. AddVbFile: Core eerst, daarna de features.
AddReference "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\dll\MyInventorLogic.dll"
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
    MyInventorLogic.Core.AppLog.ThisApp = ThisApplication

    Dim typeName As String = Parameter("Type")
    If String.Equals(typeName, "Blokje", StringComparison.OrdinalIgnoreCase) Then
        Dim blockModel As New MyInventorLogic.Core.Input With {
            .InputLength = Parameter("Lengte"),
            .InputWidth = Parameter("Breedte"),
            .InputHeight = Parameter("Hoogte")
        }
        MyInventorLogic.Bootstrap.Run(typeName, blockModel)
        Return
    End If

    Dim model As New Input With {
        .InputLength = Parameter("InputLengte"),
        .InputWidth = Parameter("InputBreedte"),
        .InputFlangeHeight = Parameter("InputFlensHoogte"),
        .InputFlangeWidth = Parameter("InputFlensBreedte"),
        .InputHoleDiameter = Parameter("InputGatDia")
    }

    Dim host As New RuleHost()
    RuleManager.Configure(host)
    host.Run(typeName, model)
End Sub
