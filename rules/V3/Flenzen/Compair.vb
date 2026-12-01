Public Module Compair
    'de functie die de uitwisseling doet
    Public Function ProcessTask(task As PartTask) As Boolean
        BuildOutputPath(task)

        If Not FindOccurrence(task) Then
            AppLog.Show("Occurrence not found: " & task.PartName)
            Return False
        End If

        Try
            If Not PrepareFile(task) Then Return False
            ConfigurePart(task)
            Return True
        Catch ex As Exception
            AppLog.Error("Error for " & task.PartName & ": " & ex.ToString())
            AppLog.Show("Error for " & task.PartName & ":" & vbCrLf & ex.Message)
            Return False
        End Try
    End Function

    Private Sub BuildOutputPath(task As PartTask)
        Dim fileName = NumberHelper.FileKey(task.Model) & ".ipt"
        task.OutputPath = System.IO.Path.Combine(task.OutputFolder, fileName)
    End Sub

    Private Function FindOccurrence(task As PartTask) As Boolean
        For Each candidate As String In Candidates(task.PartName)
            For Each occ As Inventor.ComponentOccurrence In task.Asm.ComponentDefinition.Occurrences
                If NameMatches(occ.Name, candidate) Then
                    task.OccurrenceName = occ.Name
                    Return True
                End If
            Next
        Next
        Return False
    End Function

    Public Function NameMatches(occName As String, partName As String) As Boolean
        Return occName = partName OrElse occName.StartsWith(partName & ":")
    End Function

    'X en Y zijn uitwisselbaar: zoek ook de andere kant op
    Private Function Candidates(partName As String) As String()
        If partName.EndsWith("X", StringComparison.OrdinalIgnoreCase) Then
            Return {partName, partName.Substring(0, partName.Length - 1) & "Y"}
        End If
        If partName.EndsWith("Y", StringComparison.OrdinalIgnoreCase) Then
            Return {partName, partName.Substring(0, partName.Length - 1) & "X"}
        End If
        Return {partName}
    End Function

    'kopieer template of check uit uit Vault
    Private Function PrepareFile(task As PartTask) As Boolean
        If Not Files.Exists(task.OutputPath) Then
            Files.CopyTemplate(task.TemplatePath, task.OutputPath)
            AppLog.Info("New IPT created: " & task.OutputPath)
            Return True
        End If
        If Not Files.IsLocked(task.OutputPath) Then Return True
        'Disabled 2/2 Vaul.vb/ Compair.vb
        If Not Vault.CheckOutFile(task.OutputPath) Then
            AppLog.Show("Checkout failed: " & task.OutputPath)
            Return False
        End If
        Return True
    End Function

    Private Sub ConfigurePart(task As PartTask)
        Dim partDoc As Inventor.PartDocument = Nothing
        Try
            partDoc = CType(AppLog.ThisApp.Documents.Open(task.OutputPath, False), Inventor.PartDocument)
            ApplySettings(partDoc, task)
            Files.CheckWritable(task.OutputPath)
            partDoc.Update()
            partDoc.Save()
            AppLog.Info("Saved: " & task.OutputPath)
            partDoc.Close(True)
        Catch
            If partDoc IsNot Nothing Then
                Try
                    partDoc.Close(False)
                Catch
                End Try
            End If
            Throw
        End Try
    End Sub

    Private Sub ApplySettings(partDoc As Inventor.PartDocument, task As PartTask)
        Dim parameters As Inventor.Parameters = partDoc.ComponentDefinition.Parameters
        For Each setting As ParameterValue In task.Settings
            parameters.Item(setting.Name).Expression = NumberHelper.MmText(setting.Value)
        Next
    End Sub
End Module
