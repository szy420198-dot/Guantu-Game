using System;
using UnityEngine;
namespace Guantu
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        public PlayerData Data { get; private set; }
        public event Action OnDataChanged;
        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Data = SaveService.Load() ?? new PlayerData();
if (Data.npcDatabase == null)
    Data.npcDatabase = new NPCDatabase();
Data.npcDatabase.Initialize();
        }
        public void NewGame(string playerName, string background)
        {
            Data = new PlayerData { playerName = string.IsNullOrWhiteSpace(playerName) ? "新干部" : playerName, birthBackground = background };
            Save();
            OnDataChanged?.Invoke();
        }
        public void AdvanceDay()
{
    Data.daysPassed++;
            GameTaskSystem.Advance(Data);
            if (Data.activeEvent == null && Data.daysPassed % 7 == 0)
                Data.activeEvent = GameEventSystem.CreateRandomEvent();
    Data.energy = Mathf.Max(0, Data.energy - 5);

    int oldMonth = Data.month;
    int oldYear = Data.year;

    DateTime date = new DateTime(Data.year, Data.month, Data.day).AddDays(1);
    Data.year = date.Year;
    Data.month = date.Month;
    Data.day = date.Day;

    if (Data.day == 1)
    {
        Data.money += 3500;
    }

    if (Data.month != oldMonth || Data.year != oldYear)
    {
        if (Data.career != null)
            CareerTimeSystem.AdvanceMonth(Data.career);

        if (Data.city == null)
            Data.city = new CityData();

        CityGovernanceSystem.AdvanceMonth(Data.city);
    }

    if (Data.month == 1 && Data.day == 1)
    {
        Data.age++;
        if (Data.city != null)
            Data.city.developmentYear = Data.year;
    }

    Save();
    OnDataChanged?.Invoke();
}

public void ChooseEventOption(int choice)
        {
            if (Data == null || Data.activeEvent == null) return;
            if (Data.city == null) Data.city = new CityData();
            GameEventSystem.ApplyChoice(Data, choice);
            Save();
            OnDataChanged?.Invoke();
        }

        public void Save() => SaveService.Save(Data);
        private void OnApplicationPause(bool pause) { if (pause && Data != null) Save(); }
        private void OnApplicationQuit() { if (Data != null) Save(); }
    }
}
