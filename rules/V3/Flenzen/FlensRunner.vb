'Flenzen feature: orchestration, registered in RuleManager.Configure.
Public Class FlensRunner

    Public Shared Sub Handle(model As Input)
        If Not model.IsValid Then
            AppLog.Show("Please enter all dimensions correctly.")
            Return
        End If

        Dim data As New FlensData()
        If Not data.Validate(model) Then Return

        If Not TypeOf AppLog.ThisApp.ActiveDocument Is Inventor.AssemblyDocument Then
            AppLog.Show("This rule must run from an assembly document.")
            Return
        End If

        Dim asm = CType(AppLog.ThisApp.ActiveDocument, Inventor.AssemblyDocument)
        Dim yTemplate = If(model.IsSquare, data.TemplateX, data.TemplateY)

        Dim yTask = NewTask(asm, model)
        yTask.OutputFolder = data.OutputDir
        yTask.Start("HoekInY", yTemplate)
        If Not RunPart(yTask) Then Return

        Dim xTask = NewTask(asm, model)
        xTask.OutputFolder = data.OutputDir
        xTask.Start("HoekInX", data.TemplateX)
        If Not RunPart(xTask) Then Return

        SaveIam.SaveCopy(asm, xTask)
        AppLog.Show("The components have been processed.")
    End Sub

    'nieuwe taak met de flens parameter instellingen
    Private Shared Function NewTask(asm As Inventor.AssemblyDocument, model As Input) As PartTask
        Dim hole As String = If(model.IsSquare, "d134", "d87")
        Return New PartTask With {
            .Asm = asm,
            .Model = model,
            .Settings = New ParameterValue() {
                New ParameterValue("LengteInw", model.InputLength),
                New ParameterValue(hole, model.InputHoleDiameter),
                New ParameterValue("d23", model.InputFlangeHeight),
                New ParameterValue("d24", model.InputFlangeWidth)
            }
        }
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
