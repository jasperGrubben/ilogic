'add all used by nessery
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\Compair.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\Data.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\Models.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\SaveIam.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\Vault.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\Logger.vb"

''related for flezen
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\FlensMain.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\FlensGlobals.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\FlensModels.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\FlensPaden.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\FlensSaveAssembly.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\FlensVerwerk.vb"

Public Class RuleManager

    Public Shared Sub Run(type As String)
        Logger.ThisApp = ThisApplication
        Logger.InitLogger(AddressOf Logger.Info, AddressOf Logger.Error)

        Select Case type
            Case "Flenzen"
                FlensRunner.Handle(BuildInput())
            Case "Anders"
                Logger.Show("Anders wat!")
            Case Else
                Logger.Show("Onbekend type: " & type)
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