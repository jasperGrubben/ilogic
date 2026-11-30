Imports Inventor

'App state en logging. Module heet AppLog zodat de ingebouwde iLogic
'Logger (Logger.Info / Logger.Error) bereikbaar blijft in de hoofdregel.
Public Module AppLog
    Public ThisApp As Inventor.Application
    Public LogInfo As Action(Of String)
    Public LogError As Action(Of String)

    Public Sub InitLogger(info As Action(Of String), errorHandler As Action(Of String))
        LogInfo = info
        LogError = errorHandler
    End Sub

    Public Sub Info(message As String)
        If LogInfo IsNot Nothing Then LogInfo(message)
    End Sub

    Public Sub [Error](message As String)
        If LogError IsNot Nothing Then LogError(message)
    End Sub

    Public Sub Show(message As String)
        System.Windows.Forms.MessageBox.Show(message)
    End Sub
End Module
