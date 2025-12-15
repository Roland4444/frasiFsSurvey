namespace OpenSourceSurvey.Core
open System

type LinuxExperience =
    | НетОпыта = 0
    | Базовый = 1
    | Продвинутый = 2
    | Эксперт = 3

type Attitude =
    | Положительное = 0
    | Нейтральное = 1
    | Опасения = 2
    | Отрицательное = 3

type TaskType =
    | Документы = 0
    | Почта = 1
    | ОдинЭс = 2
    | СпецСофт = 3
    | Другое = 4

type SurveyResponse = {
    Id: Guid
    Timestamp: DateTime
    Name: string option
    LinuxExperience: LinuxExperience
    Attitude: Attitude
    Tasks: TaskType list
    SpecialSoftware: string option
    WillTest: bool
    ContactPreference: string option
    Comments: string option
    Language: string
}

module SurveyResponse =
    let createEmpty () = {
        Id = Guid.NewGuid()
        Timestamp = DateTime.UtcNow
        Name = None
        LinuxExperience = LinuxExperience.НетОпыта
        Attitude = Attitude.Нейтральное
        Tasks = []
        SpecialSoftware = None
        WillTest = false
        ContactPreference = None
        Comments = None
        Language = "ru"
    }
    
    let toCsvLine (response: SurveyResponse) =
        let tasksStr = 
            response.Tasks 
            |> List.map (fun t -> t.ToString())
            |> String.concat "|"
        
        let name = match response.Name with Some n -> n | None -> ""
        let special = match response.SpecialSoftware with Some s -> s | None -> ""
        let contact = match response.ContactPreference with Some c -> c | None -> ""
        let comments = match response.Comments with Some c -> c.Replace("\"", "\"\"") | None -> ""
        
        sprintf "%O,%s,%s,%i,%i,%s,%s,%b,%s,\"%s\",%s"
            response.Id
            (response.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"))
            name
            (int response.LinuxExperience)
            (int response.Attitude)
            tasksStr
            special
            response.WillTest
            contact
            comments
            response.Language
    
    let csvHeaders = "Id,Timestamp,Name,LinuxExperience,Attitude,Tasks,SpecialSoftware,WillTest,ContactPreference,Comments,Language"