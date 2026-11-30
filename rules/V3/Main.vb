'add all used by nessery
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\Compair.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\Data.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\Models.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\SaveIam.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\Vault.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\Logger.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\FlensRunner.vb"

Public Class RuleManager

    Public Shared Sub Run(type As String)
        AppLog.ThisApp = ThisApplication
        AppLog.InitLogger(AddressOf Logger.Info, AddressOf Logger.Error)

        Select Case type
            Case "Flenzen"
                FlensRunner.Handle(BuildInput())
            Case "Anders"
                AppLog.Show("Anders wat!")
            Case Else
                AppLog.Show("Onbekend type: " & type)
        End Select
    End Sub

    Private Shared Function BuildInput() As Input
        Return New Input With {
            .InputLength = Parameter("InputLengte"),
            .InputWidth = Parameter("InputBreedte"),
            .InputFlangeHeight = Parameter("InputFlensHoogte"),
            .InputFlangeWidth = Parameter("InputFlensBreedte"),
            .InputHoleDiameter = Parameter("InputGatDia")
        }
    End Function

End Class

Sub Main()
    RuleManager.Run(Parameter("Type"))
End Sub
