namespace OpenSourceSurvey.Core

open System
open System.IO
open System.Collections.Generic  // Для Dictionary
open System.Collections.Specialized  // Для NameValueCollection

module Handlers =
    let private ensureDataDirectory () =
        let dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data")
        if not (Directory.Exists(dataDir)) then Directory.CreateDirectory(dataDir) |> ignore
        dataDir

    let saveToCsv (response: SurveyResponse) =
        try
            let dataDir = ensureDataDirectory()
            let csvPath = Path.Combine(dataDir, "survey_results.csv")
            
            let csvLine = SurveyResponse.toCsvLine response
            
            let headers = 
                if not (File.Exists(csvPath)) then 
                    SurveyResponse.csvHeaders + Environment.NewLine 
                else 
                    ""
            
            File.AppendAllText(csvPath, headers + csvLine + Environment.NewLine)
            true
        with ex ->
            eprintfn "Ошибка сохранения: %s" ex.Message
            false

    // Создаём упрощённую модель формы для тестирования
    type FormCollection = {
        Items: Dictionary<string, string>
    }
    
    let parseFormFromDict (form: Dictionary<string, string>) =
        let tryGet key = 
            match form.TryGetValue(key) with
            | true, value -> Some value
            | false, _ -> None
        
        let parseTasks (form: Dictionary<string, string>) =
            [
                if tryGet "docs_flag" |> Option.isSome then TaskType.Документы
                if tryGet "email_flag" |> Option.isSome then TaskType.Почта
                if tryGet "c1flag" |> Option.isSome then TaskType.ОдинЭс
                if tryGet "special_flag" |> Option.isSome then TaskType.СпецСофт
                if tryGet "other_flag" |> Option.isSome then TaskType.Другое
            ]
        
        let parseLinuxExperience value =
            match value with
            | "0" -> LinuxExperience.НетОпыта
            | "1" -> LinuxExperience.Базовый
            | "2" -> LinuxExperience.Продвинутый
            | "3" -> LinuxExperience.Эксперт
            | _ -> LinuxExperience.НетОпыта
        
        let parseAttitude value =
            match value with
            | "0" -> Attitude.Положительное
            | "1" -> Attitude.Нейтральное
            | "2" -> Attitude.Опасения
            | "3" -> Attitude.Отрицательное
            | _ -> Attitude.Нейтральное
        
        let linuxExp = 
            match tryGet "linux_experience" with
            | Some value -> parseLinuxExperience value
            | None -> LinuxExperience.НетОпыта
        
        let attitude =
            match tryGet "attitude" with
            | Some value -> parseAttitude value
            | None -> Attitude.Нейтральное
        
        let willTest =
            match tryGet "will_test" with
            | Some value -> value.ToLower() = "true"
            | None -> false
        
        {
            Id = Guid.NewGuid()
            Timestamp = DateTime.UtcNow
            Name = tryGet "name"
            LinuxExperience = linuxExp
            Attitude = attitude
            Tasks = parseTasks form
            SpecialSoftware = tryGet "special_software"
            WillTest = willTest
            ContactPreference = tryGet "contact_preference"
            Comments = tryGet "comments"
            Language = tryGet "language" |> Option.defaultValue "ru"
        }