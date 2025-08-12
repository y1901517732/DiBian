using UnityEngine;
using System.Collections;
using UnityEditorInternal;
using System.IO;
using UnityEditor;
using System.Xml;
using System.Collections.Generic;

enum SceneMosnterType
{
    NPC,
    Monster,
}

public class GenerateMonsterEditorWindow : EditorWindow
{
    private static bool _isLoadTable = false;
    private static GenerateMonsterEditorWindow _myWindow = null;

    private string _xmlNPCPath = "/Resources/Tables/Xml/SceneNpc.xml";
    private string _txtNPCPath = "/Resources/Tables/Txt/SceneNpc.txt";
    private string npcparamType = "int\tint\tint\tstring\tstring\tint";
    private string npcparamN = "id\tsceneId\tnpcId\tBirthPos\ttoDirection\tpatrolId";
    private string npcparamName = "唯一ID\t场景ID\tNPCID\t出生点坐标\tNPC朝向\t巡逻路径";


    private string _xmlMonsterPath = "/Resources/Tables/Xml/MonsterNest.xml";
    private string _txtMonsterPath = "/Resources/Tables/Txt/MonsterNest.txt";
    private string monparamType = "int\tint\tint\tint\tint\tstring\tstring\tint";
    private string monparamN = "id\tsceneId\tnest\tmonsterId\tmonsterLeader\tBirthPos\ttoDirection\tpatrolId";
    private string monparamName = "唯一ID\t场景ID\t怪物所属巢穴\t怪物ID\t是否为队长\t出生点坐标\tNPC朝向\t巡逻路径";

    private int _textSaveId = 0;
    private int _id = 0;
    private SceneMosnterType _sceneMosnterType = SceneMosnterType.NPC;
    private Operation _currentOperation;
    private string monsterName = "";
    [MenuItem("MyEditor/生成怪/生成场景怪/导入")]
    public static void MenuImportEnemies()
    {
        ShowWindow(Operation.Import);
    }
    [MenuItem("MyEditor/生成怪/生成场景怪/导出")]
    public static void MenuExportEnemies()
    {
        ShowWindow(Operation.Export);
    }
    [MenuItem("MyEditor/生成怪/生成场景怪/添加")]
    public static void MenuAddEnemies()
    {
        ShowWindow(Operation.Add);
    }
    [MenuItem("MyEditor/生成怪/生成场景怪/删除")]
    public static void MenuDelEnemies()
    {
        ShowWindow(Operation.Delete);
    }
    //[MenuItem("MyEditor/生成场景怪/刷新")]
    //public static void MenuRefreshEnemies()
    //{
    //    ShowWindow(Operation.Refresh);
    //    RefreshEnemies();
    //}
    //刷新
    public static void RefreshEnemies()
    {
        GameObject exportGuaiObj = GameObject.Find("副本怪");
        if (exportGuaiObj == null)
        {
            _myWindow.ShowNotification(new GUIContent("刷新失败！"));
            return;
        }

        List<GameObject> fubenList = new List<GameObject>();
        for (int i = 0; i < exportGuaiObj.transform.childCount; i++)
        {
            Transform child = exportGuaiObj.transform.GetChild(i);
            if (child == null)
                return;
            GenerateEnemy[] scrips = child.GetComponentsInChildren<GenerateEnemy>();
            List<Vector3> positionList = new List<Vector3>();
            List<Quaternion> dirList = new List<Quaternion>();
            for (int j = 0; j < child.childCount; j++)
            {
                Transform childTrans = child.GetChild(j);
                positionList.Add(childTrans.position);
                dirList.Add(childTrans.rotation);
            }
            if (scrips == null)
            {
                _myWindow.ShowNotification(new GUIContent("刷新失败！"));
                return;
            }
            int id = -1;
            if (int.TryParse(child.gameObject.name, out id) == false)
            {
                _myWindow.ShowNotification(new GUIContent("刷新失败 " + child.gameObject.name + " 错误，必须为整数"));
                return;
            }

            GameObject obj = new GameObject(id.ToString());
            fubenList.Add(obj);

            for (int j = 0; j < scrips.Length; j++)
            {
                int tableID = scrips[j]._id;
                TableData tableInfo = FacadeGlobal.TableDataManager.GetTableData((int)EnumBaseAttrType.Attr_Monster, tableID);
                if (tableInfo == null)
                {
                    _myWindow.ShowNotification(new GUIContent("刷新失败！ tableID " + tableID + " 在Characterinfo表中不存在"));
                    return;
                }
                Table_Charactermodel tableModel = FacadeGlobal.TableCtrl.GetTable_Charactermodel(tableInfo._model.ToString());
                if (tableModel == null)
                {
                    _myWindow.ShowNotification(new GUIContent("刷新失败！ modelID " + tableInfo._model + " 在Charactermodel表中不存在"));
                    return;
                }
                GameObject prefab = Resources.Load(tableModel.prefabPath) as GameObject;
                GameObject objChild = GameObject.Instantiate(prefab) as GameObject;
                GenerateEnemy script = objChild.GetComponent<GenerateEnemy>();
                if (script == null)
                    script = objChild.AddComponent<GenerateEnemy>();

                script._id = scrips[j]._id;
                script._bo = scrips[j]._bo;
                script._generateDelayTime = scrips[j]._generateDelayTime;

                objChild.transform.position = positionList[j];
                objChild.transform.rotation = dirList[j];

                objChild.transform.parent = obj.transform;
            }
        }

        DestroyImmediate(exportGuaiObj);
        exportGuaiObj = new GameObject("副本怪");
        for (int j = 0; j < fubenList.Count; j++)
            fubenList[j].transform.parent = exportGuaiObj.transform;

        _myWindow.ShowNotification(new GUIContent("刷新成功！ "));

    }

    private static void ShowWindow(Operation op)
    {
        //Show existing window instance. If one doesn't exist, make one.
        _myWindow = EditorWindow.GetWindow(typeof(GenerateMonsterEditorWindow)) as GenerateMonsterEditorWindow;
        _myWindow._currentOperation = op;
        if (!_isLoadTable)
        {
            FacadeGlobal.TableCtrl.OnInit("Tables/Txt/");
            _isLoadTable = true;
        }
    }

    public void OnGUI()
    {
        if (_currentOperation == Operation.Import)
            ShowImportWindow();
        else if (_currentOperation == Operation.Export)
            ShowExportWindow();
        else if (_currentOperation == Operation.Add)
            ShowAddWindow();
        else if (_currentOperation == Operation.Delete)
            ShowDelWindow();
    }

    private void ShowImportWindow()
    {
        EditorGUILayout.Space();
        _id = EditorGUILayout.IntField("ID", _id);
        _sceneMosnterType = (SceneMosnterType)EditorGUILayout.EnumPopup("怪物类型", _sceneMosnterType);
        EditorGUILayout.Space();
        if (GUILayout.Button("导入"))
        {
            ImportEnemies(_id, _sceneMosnterType);
        }
    }
    private void ShowExportWindow()
    {
        EditorGUILayout.Space();
        _sceneMosnterType = (SceneMosnterType)EditorGUILayout.EnumPopup("怪物类型", _sceneMosnterType);
        if (GUILayout.Button("导出"))
        {
            ExportEnemies(_sceneMosnterType);
        }
    }
    private void ShowAddWindow()
    {
        EditorGUILayout.Space();
        _id = EditorGUILayout.IntField("ID", _id);
        _sceneMosnterType = (SceneMosnterType)EditorGUILayout.EnumPopup("怪物类型", _sceneMosnterType);
        EditorGUILayout.Space();
        if (GUILayout.Button("添加"))
        {
            AddEnemies(_id, _sceneMosnterType);
        }
    }
    private void ShowDelWindow()
    {
        EditorGUILayout.Space();
        _id = EditorGUILayout.IntField("ID", _id);
        _sceneMosnterType = (SceneMosnterType)EditorGUILayout.EnumPopup("怪物类型", _sceneMosnterType);
        EditorGUILayout.Space();
        if (GUILayout.Button("删除"))
        {
            DelEnemies(_id, _sceneMosnterType);
        }
    }
    #region 添加
    private void AddEnemies(int id, SceneMosnterType smType)
    {
        switch (smType)
        {
            case SceneMosnterType.NPC:
                monsterName = "场景NPC";
                break;
            case SceneMosnterType.Monster:
                monsterName = "场景怪";
                break;
            default:
                break;
        }
        GameObject exportGuaiObj = GameObject.Find(monsterName);
        if (exportGuaiObj == null)
            exportGuaiObj = new GameObject(monsterName);

        GameObject obj = GameObject.Find(monsterName + "/" + id);
        if (obj == null)
        {
            obj = new GameObject(id.ToString());
            obj.transform.parent = exportGuaiObj.transform;
        }
        _myWindow.ShowNotification(new GUIContent("请把要导出的怪放入" + "\\" + monsterName + "\\" + "下的各id下"));
    }
    #endregion

    #region 删除
    private void DelEnemies(int id, SceneMosnterType smType)
    {
        XmlDocument xmlDoc = null;
        string xmlDataPath = "";
        switch (smType)
        {
            case SceneMosnterType.NPC:
                xmlDataPath = FileTools.GetDataPath() + _xmlNPCPath;
                break;
            case SceneMosnterType.Monster:
                xmlDataPath = FileTools.GetDataPath() + _xmlMonsterPath;
                break;
            default:
                break;
        }
        if (!File.Exists(xmlDataPath))
        {
            _myWindow.ShowNotification(new GUIContent("删除失败！表不存在"));
        }

        xmlDoc = new XmlDocument();
        xmlDoc.Load(xmlDataPath);
        XmlNodeList nodeList = xmlDoc.SelectSingleNode("root").ChildNodes;

        foreach (XmlNode node in nodeList)
        {
            int savedID = -1;
            XmlUtil.AssignAttribute<int>(ref savedID, node, "sceneId");

            if (savedID == id)
            {
                node.ParentNode.RemoveChild(node);
                _myWindow.ShowNotification(new GUIContent("删除成功！"));
                xmlDoc.Save(xmlDataPath);
                return;
            }
        }

        _myWindow.ShowNotification(new GUIContent("删除失败！id不存在"));
    }
    #endregion

    private void test()
    {
        string[] arr = npcparamType.Split('\t');

        string str = string.Empty;
        for (int i = 0; i < arr.Length; i++)
        {
            str += arr[i] + "\t";
        }
    }

    #region 导入
    private void GenerateEnemiesFromNode(XmlNode node, SceneMosnterType smType)
    {
        switch (smType)
        {
            case SceneMosnterType.NPC:
                monsterName = "场景NPC";
                break;
            case SceneMosnterType.Monster:
                monsterName = "场景怪";
                break;
            default:
                break;
        }

        GameObject exportGuaiObj = GameObject.Find(monsterName);
        if (exportGuaiObj == null)
            exportGuaiObj = new GameObject(monsterName);

        int sceneId = -1;
        XmlUtil.AssignAttribute<int>(ref sceneId, node, "pid");

        GameObject rootObj = GameObject.Find(monsterName + "/" + sceneId);
        if (rootObj != null)
            DestroyImmediate(rootObj);

        rootObj = new GameObject(sceneId.ToString());
        rootObj.transform.parent = exportGuaiObj.transform;
        XmlNodeList nodeList = node.ChildNodes;
        foreach (XmlNode pNode in nodeList)
        {
            int tableID = -1;
            switch (smType)
            {
                case SceneMosnterType.NPC:
                    XmlUtil.AssignAttribute<int>(ref tableID, pNode, "npcId");
                    break;
                case SceneMosnterType.Monster:
                    XmlUtil.AssignAttribute<int>(ref tableID, pNode, "monsterId");
                    break;
                default:
                    break;
            }

            int model = 0;
            if (smType == SceneMosnterType.NPC)
            {
                Table_Npc data = FacadeGlobal.TableCtrl.GetTable_Npc(tableID.ToString());
                if (data == null)
                {
                    _myWindow.ShowNotification(new GUIContent("导入失败！ tableID " + tableID + " 在TableData中不存在"));
                    return;
                }
                model = data.model;
            }
            else if (smType == SceneMosnterType.Monster)
            {
                Table_Monster data = FacadeGlobal.TableCtrl.GetTable_Monster(tableID.ToString());
                if (data == null)
                {
                    _myWindow.ShowNotification(new GUIContent("导入失败！ tableID " + tableID + " 在TableData中不存在"));
                    return;
                }
                model = data.model;
            }

            Table_Charactermodel tableModel = FacadeGlobal.TableCtrl.GetTable_Charactermodel(model.ToString());
            if (tableModel == null)
            {
                _myWindow.ShowNotification(new GUIContent("导入失败！ modelID " + model + " 在Charactermodel表中不存在"));
                return;
            }
            switch (smType)
            {
                case SceneMosnterType.NPC:
                    int id = -1;
                    int patrolId = -1;
                    XmlUtil.AssignAttribute<int>(ref id, pNode, "npcId");
                    XmlUtil.AssignAttribute<int>(ref patrolId, pNode, "patrolId");

                    string posString = "";
                    string dirString = "";
                    XmlUtil.AssignAttribute<string>(ref posString, pNode, "BirthPos");
                    XmlUtil.AssignAttribute<string>(ref dirString, pNode, "toDirection");
                    string[] posSplit = posString.Split(',');
                    string[] dirSplit = dirString.Split(',');

                    GameObject prefab = Resources.Load(tableModel.prefabPath) as GameObject;
                    if (prefab == null)
                    {
                        GameLog.Debug(tableModel.id + "    " + tableModel.prefabPath);
                    }
                    GameObject obj = GameObject.Instantiate(prefab) as GameObject;
                    obj.transform.position = new Vector3(float.Parse(posSplit[0]), float.Parse(posSplit[1]), float.Parse(posSplit[2]));
                    obj.transform.forward = new Vector3(float.Parse(dirSplit[0]), float.Parse(dirSplit[1]), float.Parse(dirSplit[2]));

                    GenerateSceneNPC script = obj.GetComponent<GenerateSceneNPC>();
                    if (script == null)
                        script = obj.AddComponent<GenerateSceneNPC>();
                    script._id = id;
                    script._patrolId = patrolId;
                    obj.transform.parent = rootObj.transform;
                    break;
                case SceneMosnterType.Monster:
                    int idMonster = -1;
                    int nest = -1;
                    int Captain = -1;
                    int patrolMonsterId = -1;
                    XmlUtil.AssignAttribute<int>(ref idMonster, pNode, "monsterId");
                    XmlUtil.AssignAttribute<int>(ref nest, pNode, "nest");
                    XmlUtil.AssignAttribute<int>(ref Captain, pNode, "monsterLeader");
                    XmlUtil.AssignAttribute<int>(ref patrolMonsterId, pNode, "patrolId");

                    string posStringMonster = "";
                    string dirStringMonster = "";
                    XmlUtil.AssignAttribute<string>(ref posStringMonster, pNode, "BirthPos");
                    XmlUtil.AssignAttribute<string>(ref dirStringMonster, pNode, "toDirection");
                    string[] posSplitMonster = posStringMonster.Split(',');
                    string[] dirSplitMonster = dirStringMonster.Split(',');

                    GameObject prefabMonster = Resources.Load(tableModel.prefabPath) as GameObject;
                    GameObject objMonster = GameObject.Instantiate(prefabMonster) as GameObject;
                    objMonster.transform.position = new Vector3(float.Parse(posSplitMonster[0]), float.Parse(posSplitMonster[1]), float.Parse(posSplitMonster[2]));
                    objMonster.transform.forward = new Vector3(float.Parse(dirSplitMonster[0]), float.Parse(dirSplitMonster[1]), float.Parse(dirSplitMonster[2]));

                    GenerateSceneMonster scriptMonster = objMonster.GetComponent<GenerateSceneMonster>();
                    if (scriptMonster == null)
                        scriptMonster = objMonster.AddComponent<GenerateSceneMonster>();
                    scriptMonster._id = idMonster;
                    scriptMonster._nestId = nest;
                    scriptMonster._isCaptain = Captain;
                    scriptMonster._patrolId = patrolMonsterId;
                    objMonster.transform.parent = rootObj.transform;
                    break;
                default:
                    break;
            }
        }
        _myWindow.ShowNotification(new GUIContent("导入成功！"));
    }

    private void ImportEnemies(int id, SceneMosnterType smType)
    {
        string xmlDataPath = "";
        switch (smType)
        {
            case SceneMosnterType.NPC:
                xmlDataPath = FileTools.GetDataPath() + _xmlNPCPath;
                break;
            case SceneMosnterType.Monster:
                xmlDataPath = FileTools.GetDataPath() + _xmlMonsterPath;
                break;
            default:
                break;
        }
        XmlDocument xmlDoc = null;

        //检测xml是否存在  
        if (!File.Exists(xmlDataPath))
        {
            _myWindow.ShowNotification(new GUIContent("导入失败！ " + xmlDataPath + "不存在"));
            return;
        }

        xmlDoc = new XmlDocument();
        xmlDoc.Load(xmlDataPath);
        XmlNodeList nodeList = xmlDoc.SelectSingleNode("root").ChildNodes;
        bool isFindID = false;
        XmlNode findNode = null;
        foreach (XmlNode node in nodeList)
        {
            int savedID = -1;
            XmlUtil.AssignAttribute<int>(ref savedID, node, "pid");
            if (savedID == id)
            {
                isFindID = true;
                findNode = node;
                break;
            }
        }

        if (!isFindID)
        {
            _myWindow.ShowNotification(new GUIContent("导入失败！ id" + id + "不存在"));
            return;
        }

        GenerateEnemiesFromNode(findNode, smType);

    }
    #endregion

    #region 导出
    List<string> txtLs = null;
    private void ExportEnemies(SceneMosnterType smType)
    {
        txtLs = new List<string>();
        List<int> lsid = new List<int>();
        _textSaveId = 1;
        switch (smType)
        {
            case SceneMosnterType.NPC:
                monsterName = "场景NPC";
                _textSaveId = tsId(FileTools.GetDataPath() + _txtNPCPath);
                break;
            case SceneMosnterType.Monster:
                monsterName = "场景怪";
                _textSaveId = tsId(FileTools.GetDataPath() + _txtMonsterPath);
                break;
            default:
                break;
        }
        GameObject exportGuaiObj = GameObject.Find(monsterName);
        if (exportGuaiObj == null)
        {
            AddEnemies(1, _sceneMosnterType);
            return;
        }
        for (int i = 0; i < exportGuaiObj.transform.childCount; i++)
        {
            Transform child = exportGuaiObj.transform.GetChild(i);
            if (child == null)
                return;
            GenerateSceneNPC[] scrips = null;
            switch (smType)
            {
                case SceneMosnterType.NPC:
                    scrips = child.GetComponentsInChildren<GenerateSceneNPC>();
                    break;
                case SceneMosnterType.Monster:
                    scrips = child.GetComponentsInChildren<GenerateSceneMonster>();
                    break;
                default:
                    break;
            }
            if (scrips == null)
            {
                _myWindow.ShowNotification(new GUIContent("导出失败！ 没有 GenerateSceneNPC/GenerateSceneMonster组件"));
                return;
            }
            int id = -1;
            if (int.TryParse(child.gameObject.name, out id) == false)
            {
                _myWindow.ShowNotification(new GUIContent("导出失败！名字 " + child.gameObject.name + " 错误，必须为整数"));
                return;
            }
            lsid.Add(id);
            ExportEnemies(id, scrips, smType);
        }
        string txtDataPath = "";
        switch (_sceneMosnterType)
        {
            case SceneMosnterType.NPC:
                txtDataPath = FileTools.GetDataPath() + _txtNPCPath;
                break;
            case SceneMosnterType.Monster:
                txtDataPath = FileTools.GetDataPath() + _txtMonsterPath;
                break;
            default:
                break;
        }
        //wirteTxt(txtDataPath, txtLs, lsid, smType);
        _myWindow.ShowNotification(new GUIContent("导出成功！ "));
    }

    private void ExportEnemies(int SceneID, GenerateSceneNPC[] scrips, SceneMosnterType smType)
    {
        string xmlDataPath = "";
        string txtDataPath = "";
        switch (smType)
        {
            case SceneMosnterType.NPC:
                xmlDataPath = FileTools.GetDataPath() + _xmlNPCPath;
                txtDataPath = FileTools.GetDataPath() + _txtNPCPath;
                break;
            case SceneMosnterType.Monster:
                xmlDataPath = FileTools.GetDataPath() + _xmlMonsterPath;
                txtDataPath = FileTools.GetDataPath() + _txtMonsterPath;
                break;
            default:
                break;
        }
        XmlDocument xmlDoc = null;

        //检测xml是否存在  
        if (!File.Exists(xmlDataPath))
        {
            //新建xml实例  
            xmlDoc = new XmlDocument();
            xmlDoc.AppendChild(xmlDoc.CreateXmlDeclaration("1.0", "utf-8", ""));
            XmlElement root = xmlDoc.CreateElement("root");
            switch (smType)
            {
                case SceneMosnterType.NPC:
                    root.SetAttribute("type", "SceneNpc");
                    root.SetAttribute("Des", "生成场景NPC");
                    break;
                case SceneMosnterType.Monster:
                    root.SetAttribute("type", "MonsterNest");
                    root.SetAttribute("Des", "生成场景怪");
                    break;
                default:
                    break;
            }
            //Save(root, xmlDoc, SceneID, scrips, smType);

            xmlDoc.AppendChild(root);
        }
        else
        {
            xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlDataPath);
            XmlNodeList nodeList = xmlDoc.SelectSingleNode("root").ChildNodes;
            foreach (XmlNode node in nodeList)
            {
                int savedID = -1;
                XmlUtil.AssignAttribute<int>(ref savedID, node, "pid");

                if (savedID == SceneID)
                {
                    node.ParentNode.RemoveChild(node);
                    break;
                }
            }
            XmlNode root = xmlDoc.SelectSingleNode("root");
            Save(root, xmlDoc, SceneID, scrips, smType);
            xmlDoc.AppendChild(root);
        }
        xmlDoc.Save(xmlDataPath);
    }

    void Save(XmlNode parentNode, XmlDocument xmlDoc, int SceneId, GenerateSceneNPC[] scrips, SceneMosnterType smType)
    {
        XmlElement element = null;
        switch (smType)
        {
            case SceneMosnterType.NPC:
                element = xmlDoc.CreateElement("Npcs");
                break;
            case SceneMosnterType.Monster:
                element = xmlDoc.CreateElement("Monsters");
                break;
            default:
                break;
        }
        element.SetAttribute("pid", SceneId.ToString());

        element.SetAttribute("count", (scrips.Length).ToString());

        for (int i = 0; i < scrips.Length; i++)
        {
            switch (smType)
            {
                case SceneMosnterType.NPC:
                    XmlElement npc = xmlDoc.CreateElement("Npc");
                    npc.SetAttribute("id", (i + 1).ToString());
                    npc.SetAttribute("npcId", scrips[i]._id.ToString());
                    Vector3 posn = scrips[i].gameObject.transform.position;
                    Vector3 dirn = scrips[i].gameObject.transform.forward;
                    npc.SetAttribute("BirthPos", string.Format("{0},{1},{2}", posn.x.ToString("f2"), posn.y.ToString("f2"), posn.z.ToString("f2")));
                    npc.SetAttribute("toDirection", string.Format("{0},{1},{2}", dirn.x.ToString("f2"), dirn.y.ToString("f2"), dirn.z.ToString("f2")));
                    npc.SetAttribute("patrolId", "0");
                    element.AppendChild(npc);
                    txtLs.Add(_textSaveId.ToString() + "\t" + SceneId.ToString() + "\t" + scrips[i]._id.ToString() + "\t" + string.Format("{0},{1},{2}", posn.x, posn.y, posn.z) + "\t" + string.Format("{0},{1},{2}", dirn.x, dirn.y, dirn.z) + "\t0");
                    _textSaveId++;
                    break;
                case SceneMosnterType.Monster:
                    GenerateSceneMonster gsm = (GenerateSceneMonster)scrips[i];
                    XmlElement monster = xmlDoc.CreateElement("Monster");
                    monster.SetAttribute("id", (i + 1).ToString());
                    monster.SetAttribute("monsterId", gsm._id.ToString());
                    monster.SetAttribute("nest", gsm._nestId.ToString());
                    monster.SetAttribute("monsterLeader", gsm._isCaptain.ToString());
                    Vector3 posm = scrips[i].gameObject.transform.position;
                    Vector3 dirm = scrips[i].gameObject.transform.forward;
                    monster.SetAttribute("BirthPos", string.Format("{0},{1},{2}", posm.x.ToString("f2"), posm.y.ToString("f2"), posm.z.ToString("f2")));
                    monster.SetAttribute("toDirection", string.Format("{0},{1},{2}", dirm.x.ToString("f2"), dirm.y.ToString("f2"), dirm.z.ToString("f2")));
                    monster.SetAttribute("patrolId", "0");
                    element.AppendChild(monster);
                    txtLs.Add(_textSaveId.ToString() + "\t" + SceneId.ToString() + "\t" + gsm._nestId.ToString() + "\t" + gsm._id.ToString() + "\t" + gsm._isCaptain.ToString() + "\t" + string.Format("{0},{1},{2}", posm.x, posm.y, posm.z) + "\t" + string.Format("{0},{1},{2}", dirm.x, dirm.y, dirm.z) + "\t" + "0");
                    _textSaveId++;
                    break;
                default:
                    break;
            }

        }

        parentNode.AppendChild(element);
    }


    private int tsId(string path)
    {
        List<string> filestr = new List<string>();
        if (File.Exists(path))
        {
            string line = string.Empty;
            FileStream fs = new FileStream(path, FileMode.Open);
            StreamReader sr = new StreamReader(fs);
            while ((line = sr.ReadLine()) != null)
            {
                filestr.Add(line);
            }
            sr.Close();
            fs.Close();
            return filestr.Count;
        }
        else
        {
            return 0;
        }
    }

    private void wirteTxt(string path, List<string> lttxt, List<int> sceneId, SceneMosnterType smType)
    {
        List<string> filestr = new List<string>();
        if (File.Exists(path))
        {
            string line = string.Empty;
            FileStream fs = new FileStream(path, FileMode.Open);
            StreamReader sr = new StreamReader(fs);
            while ((line = sr.ReadLine()) != null)
            {
                filestr.Add(line);
            }
            sr.Close();
            fs.Close();
            List<string> ls = new List<string>();
            for (int i = 0; i < sceneId.Count; i++)
            {
                ls.AddRange(filestr.FindAll(p => p.Contains(sceneId[i].ToString())));
            }
            for (int i = 0; i < ls.Count; i++)
            {
                filestr.Remove(ls[i]);
            }
            filestr.AddRange(lttxt);

        }
        else
        {
            switch (smType)
            {
                case SceneMosnterType.NPC:
                    lttxt.Insert(0, npcparamType);
                    lttxt.Insert(1, npcparamN);
                    lttxt.Insert(2, npcparamName);
                    break;
                case SceneMosnterType.Monster:
                    lttxt.Insert(0, monparamType);
                    lttxt.Insert(1, monparamN);
                    lttxt.Insert(2, monparamName);
                    break;
                default:
                    break;
            }
            filestr.AddRange(lttxt);
        }
        FileStream fsc = new FileStream(path, FileMode.Create);
        StreamWriter sw = new StreamWriter(fsc);
        //开始写入
        for (int i = 0; i < filestr.Count; i++)
        {
            sw.WriteLine(filestr[i]);
        }
        //清空缓冲区
        sw.Flush();
        //关闭流
        sw.Close();
        fsc.Close();
    }
    #endregion
}
