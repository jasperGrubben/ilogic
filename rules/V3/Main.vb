'add all used by nessery
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\Compair.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\Data.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\Models.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\SaveIam.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\Vault.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\Logger.vb"
AddVbFile "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\V2\ilogic\rules\V3\FlensRunner.vb"

'Parameter() en ThisApplication zijn alleen in de regel zelf bereikbaar,
'niet in de klas hieronder. Daarom wordt de Input in Sub Main opgebouwd.
Public Class RuleManager

    Public Shared Sub Run(type As String, model As Input)
        Select Case type
            Case "Flenzen"
                FlensRunner.Handle(model)
            Case "Anders"
                AppLog.Show("Anders wat!")
            Case Else
                AppLog.Show("Onbekend type: " & type)
        End Select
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

    RuleManager.Run(Parameter("Type"), model)
End Sub
