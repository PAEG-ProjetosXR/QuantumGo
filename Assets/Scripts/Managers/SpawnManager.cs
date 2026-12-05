using System;
using Unity.VisualScripting;
using System.Collections.Generic;
using UnityEngine;
using NUnit.Framework;
using System.Linq;

public class SpawnManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private SpawnPattern currentSpawnPattern; // isso atualmente vem do Image tracker quando os objetos spawnam
    private List<string> currentLogicList = new List<string>(); // lista atual, deve ser apagada com morte de físico e seu tamanho é =
    private ObjectData objetoMinigame;
    private PhysicistTrigger triggerFisicoAtual;
    [SerializeField]
    private EncounterManager encounterManager;
    [SerializeField]
    private ObjpediaManager objpediaManager;
    [SerializeField]
    private ImageTracker imageTracker;
    [SerializeField]
    private UIHandler UIHandler;


    private const string BLANK_TEXT = "_____";

    // adiciona objetos apenas se não estiverem na objespedia
    public void AdicionarObjetosObjespedia(SpawnPattern lista)
    {
        if (!lista.targetResearch)
        {
            Debug.LogError("Não há pesquisa definida no SpawnPattern!");
            return;
        }
        var novosObjetos = lista.targetResearch.objetosPesquisa.correctObjects;

        foreach (var obj in novosObjetos)
        {
            // Só adiciona se o objeto ainda não estiver na lista
            if (!encounterManager.objectDatabase.allObjects.Contains(obj))
            {
                encounterManager.objectDatabase.allObjects.Add(obj);
            }
        }

        objpediaManager.RestartObjespedia();
    }
    // atualiza lista de Spawn Patter atual e atualiza objespedia
    public void AtualizarObjetosSpawnados(SpawnPattern listaAtualizada)
    {
        currentSpawnPattern = listaAtualizada;
        AdicionarObjetosObjespedia(currentSpawnPattern);
        initializeCurrentLogicList();
        printarStringListaLogicaAtual();
    }

    public void AtualizarFisicoAtual(PhysicistTrigger trigger)
    {
        triggerFisicoAtual = trigger;
    }

    // Desbloqueia pesquisa e objetos capturados conforme spawn pattern atual
    public void GanhouMinigameAtual()
    {
        encounterManager.RegisterPhysicistEncounter(triggerFisicoAtual.data, 1);
        Assert.IsNotNull(currentSpawnPattern, "Não há Spawn Pattern para desbloquear a pesquisa, isso COM CERTEZA É UM BUG!");
        Assert.IsNotNull(objetoMinigame, "Não havia objeto associado ao minigame!");
        PhysicistTimelineEraPesquisa.DesbloquearObjetoPesquisa(currentSpawnPattern.targetResearch, objetoMinigame);
        insertInCurrentLogicList(objetoMinigame.name);
        if(currentLogicList.Count > 0 && currentLogicList[^1] != BLANK_TEXT) // currentLogicList[^1] = ultimo elemento
        {
            UIHandler.enableCapture();
        }
    }

    public void printarStringListaLogicaAtual()
    {
        string texto = "";
        for (int i = 0; i < currentSpawnPattern.logicList.Count; i++)
        {
            texto += "[" + currentSpawnPattern.logicList[i] + "]";
        }
        Debug.Log(texto);
    }

    public SpawnPattern GetCurrentSpawnPattern()
    {
        return this.currentSpawnPattern;
    }

    public void SetCurrentSpawnPattern(SpawnPattern newPattern)
    {
        this.currentSpawnPattern = newPattern;
        return;
    }

    public List<string> GetCurrentLogicList()
    {
        return this.currentLogicList;
    }

    private void initializeCurrentLogicList()
    {
        this.currentLogicList.Clear(); // limpa a lista para iniciar novo
        UIHandler.disableCapture();
        foreach (string entrada in currentSpawnPattern.logicList)
        {
            this.currentLogicList.Add(BLANK_TEXT); // um espaço em branco
        }
        return;
    }

    public void insertInCurrentLogicList(string newObject)
    {
        for (int i = 0; i < currentLogicList.Count; i++)
        {
            if (currentLogicList[i] == BLANK_TEXT)
            {
                currentLogicList[i] = newObject;
                return;
            }
        }
        Debug.LogWarning("Não há mais espaços disponíveis na currentLogicList!");
    }

    public void AdicionarObjetoMinigame(ObjectData objeto)
    {
        objetoMinigame = objeto;
    }

    public void CapturarFisico(PhysicistTrigger trigger)
    {
        if (trigger != triggerFisicoAtual) { return; }
        int i = 0;
        bool correct = true;
        foreach(var entrada in currentLogicList)
        {
            if (entrada != currentSpawnPattern.targetResearch.objetosPesquisa.correctObjects[i++].name)
            {
                correct = false;
            }
        }

        if (!correct)
        {
            initializeCurrentLogicList();
            return;
        }

        PhysicistTimelineEraPesquisa.DesbloquearPesquisa(currentSpawnPattern.targetResearch);
        currentLogicList.Clear();
        imageTracker.DestroySpawnedPatternObjects();
        currentSpawnPattern = null;
        Destroy(trigger.gameObject);
    }

}
