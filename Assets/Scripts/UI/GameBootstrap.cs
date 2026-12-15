using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
namespace Guantu
{
    public class GameBootstrap : MonoBehaviour
    {
        private Text info;
        private Button optionAButton;
        private Button optionBButton;
        private Button promotionButton;
        private Button rankButton;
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
            panel.gameObject.AddComponent<SafeAreaAdapter>();
            info = CreateUI<Text>(panel.transform, "Info"); info.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); info.fontSize = 34; info.color = Color.white; info.alignment = TextAnchor.UpperLeft;
            info.rectTransform.anchorMin = new Vector2(.08f,.40f); info.rectTransform.anchorMax = new Vector2(.92f,.92f); info.rectTransform.offsetMin = Vector2.zero; info.rectTransform.offsetMax = Vector2.zero;
            var button = CreateUI<Button>(panel.transform, "AdvanceButton"); var img = button.gameObject.AddComponent<Image>(); img.color = new Color(.12f,.45f,.75f); button.targetGraphic = img;
            button.onClick.AddListener(()=>GameManager.Instance.AdvanceDay());
            button.GetComponent<RectTransform>().anchorMin = new Vector2(.15f,.08f); button.GetComponent<RectTransform>().anchorMax = new Vector2(.85f,.18f); button.GetComponent<RectTransform>().offsetMin = Vector2.zero; button.GetComponent<RectTransform>().offsetMax = Vector2.zero;
            var label = CreateUI<Text>(button.transform,"Label"); label.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); label.text = "推进一天"; label.fontSize = 38; label.alignment = TextAnchor.MiddleCenter; label.color = Color.white; Stretch(label.rectTransform);

            optionAButton = CreateUI<Button>(panel.transform, "EventOptionA");
            var imageA = optionAButton.gameObject.AddComponent<Image>();
            imageA.color = new Color(.12f,.42f,.32f);
            optionAButton.targetGraphic = imageA;
            optionAButton.onClick.AddListener(() => GameManager.Instance.ChooseEventOption(0));
            var textA = CreateUI<Text>(optionAButton.transform, "Label");
            textA.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            textA.fontSize = 22;
            textA.alignment = TextAnchor.MiddleCenter;
            textA.color = Color.white;
            Stretch(textA.rectTransform);
            var rectA = optionAButton.GetComponent<RectTransform>();
            rectA.anchorMin = new Vector2(.05f,.30f);
            rectA.anchorMax = new Vector2(.48f,.38f);
            rectA.offsetMin = Vector2.zero;
            rectA.offsetMax = Vector2.zero;

            optionBButton = CreateUI<Button>(panel.transform, "EventOptionB");
            var imageB = optionBButton.gameObject.AddComponent<Image>();
            imageB.color = new Color(.55f,.28f,.20f);
            optionBButton.targetGraphic = imageB;
            optionBButton.onClick.AddListener(() => GameManager.Instance.ChooseEventOption(1));
            var textB = CreateUI<Text>(optionBButton.transform, "Label");
            textB.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            textB.fontSize = 22;
            textB.alignment = TextAnchor.MiddleCenter;
            textB.color = Color.white;
            Stretch(textB.rectTransform);
            var rectB = optionBButton.GetComponent<RectTransform>();
            rectB.anchorMin = new Vector2(.52f,.30f);
            rectB.anchorMax = new Vector2(.95f,.38f);
            rectB.offsetMin = Vector2.zero;
            rectB.offsetMax = Vector2.zero;

            promotionButton = CreateActionButton(
                panel.transform, "PromotionButton", "申请职务晋升",
                new Color(.12f,.38f,.65f),
                new Vector2(.05f,.20f), new Vector2(.48f,.28f),
                () => GameManager.Instance.ApplyCareerPromotion());

            rankButton = CreateActionButton(
                panel.transform, "RankButton", "申请职级晋升",
                new Color(.48f,.32f,.12f),
                new Vector2(.52f,.20f), new Vector2(.95f,.28f),
                () => GameManager.Instance.ApplyCareerRankAdjustment());

            var personnelUI = canvasGO.AddComponent<PersonnelManagementUI>();
            personnelUI.Initialize(canvasGO.transform, panel.transform);
            var factionUI = canvasGO.AddComponent<FactionManagementUI>();
            factionUI.Initialize(canvasGO.transform, panel.transform);
            var policyUI = canvasGO.AddComponent<PolicyManagementUI>();
            policyUI.Initialize(canvasGO.transform, panel.transform);
            var economyUI = canvasGO.AddComponent<EconomyManagementUI>();
            economyUI.Initialize(canvasGO.transform, panel.transform);
            var businessUI = canvasGO.AddComponent<BusinessManagementUI>();
            businessUI.Initialize(canvasGO.transform, panel.transform);
            var livelihoodUI = canvasGO.AddComponent<LivelihoodManagementUI>();
            livelihoodUI.Initialize(canvasGO.transform, panel.transform);
        var crisisUI = canvasGO.AddComponent<CrisisManagementUI>();
        crisisUI.Initialize(canvasGO.transform, panel.transform);
            var npcLifeUI = canvasGO.AddComponent<NPCLifeManagementUI>();
            npcLifeUI.Initialize(canvasGO.transform, panel.transform);
            var hierarchyUI = canvasGO.AddComponent<AdministrativeHierarchyUI>();
            var organizationUI = canvasGO.AddComponent<OrganizationManagementUI>();
            organizationUI.Initialize(canvasGO.transform, panel.transform);
            hierarchyUI.Initialize(canvasGO.transform, panel.transform);
            var worldMapUI = canvasGO.AddComponent<WorldMapUI>();
            worldMapUI.Initialize(canvasGO.transform, panel.transform);
            var assetUI = canvasGO.AddComponent<AssetManagementUI>();
            assetUI.Initialize(canvasGO.transform, panel.transform);
            var familyUI = canvasGO.AddComponent<FamilyManagementUI>();
            familyUI.Initialize(canvasGO.transform, panel.transform);
            var socialUI = canvasGO.AddComponent<SocialManagementUI>();
            socialUI.Initialize(canvasGO.transform, panel.transform);
            var lifestyleUI = canvasGO.AddComponent<LifestyleManagementUI>();
            lifestyleUI.Initialize(canvasGO.transform, panel.transform);
            var homeUI = canvasGO.AddComponent<HomeManagementUI>();
            homeUI.Initialize(canvasGO.transform, panel.transform);
            var communityUI = canvasGO.AddComponent<CommunityManagementUI>();
            communityUI.Initialize(canvasGO.transform, panel.transform);
            var transportUI = canvasGO.AddComponent<TransportManagementUI>();
            transportUI.Initialize(canvasGO.transform, panel.transform);
            var commerceUI = canvasGO.AddComponent<CommerceManagementUI>();
            commerceUI.Initialize(canvasGO.transform, panel.transform);
            var tourismUI = canvasGO.AddComponent<TourismManagementUI>();
            tourismUI.Initialize(canvasGO.transform, panel.transform);

        }

        private Button CreateActionButton(
            Transform parent, string name, string title,
            Color color, Vector2 min, Vector2 max,
            UnityAction action)
        {
            var b = CreateUI<Button>(parent, name);
            var image = b.gameObject.AddComponent<Image>();
            image.color = color;
            b.targetGraphic = image;
            b.onClick.AddListener(action);

            var t = CreateUI<Text>(b.transform, "Label");
            t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.text = title;
            t.fontSize = 21;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white;
            Stretch(t.rectTransform);

            var r = b.GetComponent<RectTransform>();
            r.anchorMin = min;
            r.anchorMax = max;
            r.offsetMin = Vector2.zero;
            r.offsetMax = Vector2.zero;
            return b;
        }

        private void Refresh()
        {
            var d=GameManager.Instance.Data;
            if (d.city == null) d.city = new CityData();
            if (d.activeTask == null) d.activeTask = GameTaskSystem.CreateTask();
            optionAButton.gameObject.SetActive(d.activeEvent != null);
            optionBButton.gameObject.SetActive(d.activeEvent != null);
            if (d.activeEvent != null)
            {
                optionAButton.GetComponentInChildren<Text>().text = d.activeEvent.optionA;
                optionBButton.GetComponentInChildren<Text>().text = d.activeEvent.optionB;
            }
            info.text = $"《官途》\n{d.playerName} {d.age}岁\n日期：{d.year}-{d.month:00}-{d.day:00}\n岗位：{d.position}\n部门：{d.department}\n城市：{d.cityName}\n个人资金：¥{d.money}\n健康：{d.health}\n精力：{d.energy}\n能力：{d.ability}\n城市人口：{d.city.population}\nGDP：{d.city.gdp}\n经济增长：{d.city.economicGrowth}%\n财政收入：{d.city.fiscalRevenue}万元\n居民满意度：{d.city.residentSatisfaction}\n治理能力：{d.city.governanceCapacity}\n\n【仕途发展】\n职务：{(d.career == null ? "未建立" : d.career.currentPosition.ToString())}\n职级：{(d.career == null ? "未建立" : d.career.currentRank.ToString())}\n年度考核：{(d.careerPolitics == null ? "暂无" : d.careerPolitics.latestAssessment)}\n组织认可度：{(d.careerPolitics == null ? 0 : d.careerPolitics.organizationRecognition)}\n政治影响力：{(d.careerPolitics == null ? 0 : d.careerPolitics.politicalInfluence)}\n晋升状态：{(d.careerPolitics == null ? "暂无" : d.careerPolitics.latestPromotionResult)}\n职级晋升结果: {(d.careerPolitics == null ? "暂无" : d.careerPolitics.latestRankResult)}\n人物关系：{(d.npcDatabase?.npcs?.Count ?? 0)}人\n\n【官场事件】\n{(d.activeEvent == null ? "暂无待处理事件" : d.activeEvent.title + "\\n" + d.activeEvent.description)}\n\n【工作任务】\n{d.activeTask.title} {d.activeTask.progress}/{d.activeTask.target}\n{(d.activeTask.completed ? "任务已完成，奖励已发放" : d.activeTask.description)}";
        }
        private static T CreateUI<T>(Transform parent,string name) where T:Component
        {
            var go=new GameObject(name,typeof(RectTransform)); go.transform.SetParent(parent,false); return go.AddComponent<T>();
        }
        private static void Stretch(RectTransform r){r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;}
    }
}
