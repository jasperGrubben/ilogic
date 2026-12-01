'Framework: type dispatch. Features register a runner per type name,
'de document rule roept alleen Run aan.
Public Delegate Sub TypeRunner(model As Input)

Public Class RuleHost

    Private ReadOnly runners As New System.Collections.Generic.Dictionary(Of String, TypeRunner)(StringComparer.OrdinalIgnoreCase)

    Public Sub Register(typeName As String, runner As TypeRunner)
        runners(typeName) = runner
    End Sub

    Public Sub Run(typeName As String, model As Input)
        Dim runner As TypeRunner = Nothing
        If Not runners.TryGetValue(typeName, runner) Then
            AppLog.Show("Onbekend type: " & typeName)
            Return
        End If
        runner(model)
    End Sub

End Class
