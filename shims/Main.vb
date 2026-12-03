'C# DLL shim: paste this in the document rule. Build src first (see README).
AddReference "L:\CAD_Conf2025\Inventor 2025\Design Data\iLogic\Flenzen\dll\MyInventorLogic.dll"

Sub Main()
    MyInventorLogic.Core.AppLog.ThisApp = ThisApplication

    Dim model As New MyInventorLogic.Core.Input With {
        .InputLength = Parameter("InputLengte"),
        .InputWidth = Parameter("InputBreedte"),
        .InputFlangeHeight = Parameter("InputFlensHoogte"),
        .InputFlangeWidth = Parameter("InputFlensBreedte"),
        .InputHoleDiameter = Parameter("InputGatDia")
    }
    MyInventorLogic.Bootstrap.Run(Parameter("Type"), model)
End Sub
