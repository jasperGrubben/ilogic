Public Module Vault
    'vault item handling 
    'DISABLE 1/2 Vaul.vb/ Compair.vb
    Public Function CheckOutFile(filePath As String) As Boolean
        Return Execute(filePath, "VaultCheckoutTop")
    End Function

    'Public Function CheckInFile(filePath As String) As Boolean
    '    Return Execute(filePath, "VaultCheckinTop")
    'End Function

    'execute the Vault command
    Private Function Execute(filePath As String, commandId As String) As Boolean
        Try
            Dim document As Inventor.Document = AppLog.ThisApp.Documents.Open(filePath, True)
            document.Activate()
            Dim definition As Inventor.ControlDefinition =
                AppLog.ThisApp.CommandManager.ControlDefinitions.Item(commandId)
            If Not definition.Enabled Then
                AppLog.Error(commandId & " is not enabled for: " & filePath)
                Return False
            End If
            definition.Execute2(True)
            Return True
        Catch ex As Exception
            AppLog.Error(commandId & " failed: " & filePath & " - " & ex.Message)
            Return False
        End Try
    End Function
End Module
