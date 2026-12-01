' iLogic shim: input parsing only, logic lives in MyInventorLogic.dll
' Build the DLL first, see README.
AddReference "MyInventorLogic"

Sub Main()
    MyInventorLogic.RuleRunner.Run(ThisDoc.Document)
End Sub
