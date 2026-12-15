using UnityEngine;
using UnityEngine.UI;
namespace Guantu
{
    public class GameBootstrap : MonoBehaviour
    {
        private Text info;
        private void Start()
        {
            if (GameManager.Instance == null) new GameObject("GameManager").AddComponent<GameManager>();
            BuildUI();
            Refresh();
            GameManager.Instance.OnDataChanged += Refresh;
        }
        private void BuildUI()
        {
            var canvasGO = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGO.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGO.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1080,1920);
            var panel = CreateUI< Image >(canvasGO.transform, "Panel"); panel.color = new Color(.07f,.10f,.15f,.97f);
            Stretch(panel.rectTransform);
            info = CreateUI<Text>(panel.transform, "Info"); info.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); info.fontSize = 34; info.color = Color.white; info.alignment = TextAnchor.UpperLeft;
            info.rectTransform.anchorMin = new Vector2(.08f,.25f); info.rectTransform.anchorMax = new Vector2(.92f,.92f); info.rectTransform.offsetMin = Vector2.zero; info.rectTransform.offsetMax = Vector2.zero;
            var button = CreateUI<Button>(panel.transform, "AdvanceButton"); var img = button.gameObject.AddComponent<Image>(); img.color = new Color(.12f,.45f,.75f); button.targetGraphic = img;
            button.onClick.AddListener(()=>GameManager.Instance.AdvanceDay());
            button.GetComponent<RectTransform>().anchorMin = new Vector2(.15f,.08f); button.GetComponent<RectTransform>().anchorMax = new Vector2(.85f,.18f); button.GetComponent<RectTransform>().offsetMin = Vector2.zero; button.GetComponent<RectTransform>().offsetMax = Vector2.zero;
            var label = CreateUI<Text>(button.transform,"Label"); label.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); label.text = "推进一天"; label.fontSize = 38; label.alignment = TextAnchor.MiddleCenter; label.color = Color.white; Stretch(label.rectTransform);
        }
        private void Refresh()
        {
            var d=GameManager.Instance.Data;
        info.text = $"《官途》\n{d.playerName} {d.age}岁\n日期：{d.year}-{d.month:00}-{d.day:00}\n岗位：{d.position}\n部门：{d.department}\n城市：{d.cityName}\n\n个人资金：¥{d.money}\n健康：{d.health}\n精力：{d.energy}\n能力：{d.ability}\n\n城市人口：{d.city.population}\nGDP：{d.city.gdp}\n经济增长：{d.city.economicGrowth}%\n财政收入：{d.city.fiscalRevenue}万元\n居民满意度：{d.city.residentSatisfaction}\n治理能力：{d.city.governanceCapacity}\n人物关系：{(d.npcDatabase?.npcs?.Count ?? 0)}人";
        }
        private static T CreateUI<T>(Transform parent,string name) where T:Component
        {
            var go=new GameObject(name,typeof(RectTransform)); go.transform.SetParent(parent,false); return go.AddComponent<T>();
        }
        private static void Stretch(RectTransform r){r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;}
    }
}
