using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class ChecklistManager : MonoBehaviour
{
    [Header("UI")]
    public RectTransform checklistPanel;
    public GameObject checklistItemPrefab;
    public GameObject completionScreen;
    public TextMeshProUGUI completionText;
    public AudioSource VictoryMusic;

    [Header("Tasks")]
    public BurnerController[] burners;


    private Dictionary<string, ChecklistItem> tasks = new Dictionary<string, ChecklistItem>();
    private HashSet<BurnerController> checkedBurners = new HashSet<BurnerController>();

    void Start()
    {
        InitializeChecklist();
        if (completionScreen != null)
            completionScreen.SetActive(false);
    }

    void Update()
    {
        if (burners != null && burners.Length > 0 && tasks.ContainsKey("burners") && !tasks["burners"].completed)
        {
            int count = 0;
            foreach (BurnerController b in burners)
            {
                if (b != null && b.isLit)
                    count++;
            }
            UpdateTaskDescription("burners", $"Зажечь конфорки ({count}/{burners.Length})");
        }
        
        if (burners != null && burners.Length > 0 && tasks.ContainsKey("leakCheck") && !tasks["leakCheck"].completed)
        {
            int checkedCount = checkedBurners.Count;
            UpdateTaskDescription("leakCheck", $"Проверить все конфорки газоанализатором ({checkedCount}/{burners.Length})");
        }
    }

    void InitializeChecklist()
    {
        int totalBurners = burners != null ? burners.Length : 4;
        AddTask("match", "Зажечь спичку");
        AddTask("burners", $"Зажечь конфорки (0/{totalBurners})");
        AddTask("leakCheck", $"Проверить все конфорки газоанализатором (0/{totalBurners})");
        AddTask("completion", "Диагностика завершена");
    }

    void AddTask(string id, string description)
    {
        if (checklistItemPrefab == null || checklistPanel == null) return;

        GameObject itemObj = Instantiate(checklistItemPrefab, checklistPanel);
        TextMeshProUGUI itemText = itemObj.GetComponentInChildren<TextMeshProUGUI>();
        if (itemText != null)
            itemText.text = description;

        ChecklistItem item = new ChecklistItem { id = id, description = description, gameObject = itemObj };
        tasks.Add(id, item);
        UpdateTaskVisual(id, false);
    }

    public void OnMatchLit()
    {
        CompleteTask("match");
    }

    public void OnBurnerLit(BurnerController burner)
    {
        int count = 0;
        foreach (BurnerController b in burners)
        {
            if (b != null && b.isLit)
                count++;
        }

        UpdateTaskDescription("burners", $"Зажечь конфорки ({count}/{burners.Length})");

        if (count >= 3 && tasks.ContainsKey("burners") && !tasks["burners"].completed)
        {
            CompleteTask("burners");
        }
    }

    public void OnGasCheckStarted(BurnerController burner)
    {
        if (burner == null) return;
        
        checkedBurners.Add(burner);
        
        int checkedCount = checkedBurners.Count;
        int totalCount = burners != null ? burners.Length : 0;
        
        if (checkedCount >= totalCount && totalCount > 0)
        {
            CompleteTask("leakCheck");
        }
    }

    public void CompleteTask(string taskId)
    {
        if (!tasks.ContainsKey(taskId)) return;
        if (tasks[taskId].completed) return;

        tasks[taskId].completed = true;
        UpdateTaskVisual(taskId, true);

        CheckAllTasksComplete();
    }

    void UpdateTaskVisual(string taskId, bool completed)
    {
        if (!tasks.ContainsKey(taskId)) return;

        ChecklistItem item = tasks[taskId];
        TextMeshProUGUI itemText = item.gameObject.GetComponentInChildren<TextMeshProUGUI>();
        
        if (completed)
        {
            if (itemText != null)
            {
                itemText.text = "V " + item.description;
                itemText.color = Color.green;
            }
        }
        else
        {
            if (itemText != null)
            {
                itemText.text = "O " + item.description;
                itemText.color = Color.white;
            }
        }
    }

    void UpdateTaskDescription(string taskId, string newDescription)
    {
        if (!tasks.ContainsKey(taskId)) return;

        tasks[taskId].description = newDescription;
        UpdateTaskVisual(taskId, tasks[taskId].completed);
    }

    void CheckAllTasksComplete()
    {
        bool allDone = true;
        foreach (var task in tasks.Values)
        {
            if (task.id != "completion" && !task.completed)
            {
                allDone = false;
                break;
            }
        }

        if (allDone)
        {
            CompleteTask("completion");
            ShowCompletionScreen();
        }
    }

    void ShowCompletionScreen()
    {
        if (completionScreen != null)
        {
            completionScreen.SetActive(true);
            if (completionText != null)
                completionText.text = "Диагностика пройдена успешно!";
            if (VictoryMusic != null)
                VictoryMusic.Play();
        }
    }
}

public class ChecklistItem
{
    public string id;
    public string description;
    public GameObject gameObject;
    public bool completed = false;
}
