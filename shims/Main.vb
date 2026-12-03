'C# DLL shim: paste this in the document rule. Build src first (see README).
AddReference "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\dll\MyInventorLogic.dll"

Sub Main()
    MyInventorLogic.Core.AppLog.ThisApp = ThisApplication

    Dim typeName As String = Parameter("Type")
    Dim model As New MyInventorLogic.Core.Input

    If String.Equals(typeName, "Blokje", StringComparison.OrdinalIgnoreCase) Then
        model.InputLength = Parameter("Lengte")
        model.InputWidth = Parameter("Breedte")
        model.InputHeight = Parameter("Hoogte")
    Else
        model.InputLength = Parameter("InputLengte")
        model.InputWidth = Parameter("InputBreedte")
        model.InputFlangeHeight = Parameter("InputFlensHoogte")
        model.InputFlangeWidth = Parameter("InputFlensBreedte")
        model.InputHoleDiameter = Parameter("InputGatDia")
    End If

    MyInventorLogic.Bootstrap.Run(typeName, model)
End Sub
