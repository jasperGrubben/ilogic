Public Class OnbekendTypeRunner

    Public Shared Sub Handle(model As Input)
        If Not model.IsValid Then
            AppLog.Show("Please enter all dimensions correctly.")
            Return
        End If

        Dim data As New Data()
        If Not data.Validate(model) Then Return

        If Not TypeOf AppLog.ThisApp.ActiveDocument Is Inventor.AssemblyDocument Then
            AppLog.Show("This rule must run from an assembly document.")
            Return
        End If


        SaveIam.SaveCopy(asm, xTask)
        AppLog.Show("The components have been processed.")
    End Sub

    'nieuwe taak met de flens parameter instellingen
    Private Shared Function NewTask(asm As Inventor.AssemblyDocument, model As Input) As PartTask
        'Voorheen aanpassen lengtes gate enz.
    End Function

    'verwerk en vervang in de assembly
    Private Shared Function RunPart(task As PartTask) As Boolean
        If Not Compair.ProcessTask(task) Then Return False
        ReplaceOccurrences(task)
        Return True
    End Function

    Private Shared Sub ReplaceOccurrences(task As PartTask)
        For Each occ As Inventor.ComponentOccurrence In task.Asm.ComponentDefinition.Occurrences
            If occ.Name = task.OccurrenceName Then
                occ.Replace(task.OutputPath, False)
            End If
        Next
    End Sub
End Class