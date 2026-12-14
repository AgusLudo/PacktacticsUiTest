using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;




public class FichaEnMapa : MonoBehaviour
{


    public EstadisticasFichasEspecificas myStats;
    public AnimationManageSistem characterModel;
    public BaseFichas baseFicha;
    public HexTyle myTile;
    public Transform spawnPoint;
    public int team;

    public Tecnica chosenSkill;

    public HexTyle[] destinosDisponibles;

    public bool animacion = false;

    public string destroySound;
    public string moveSound;

    public float rotationSpeed = 30.0f;

    //public MiniDisplayerManager myBars;

    public Light teamLight;

    public bool lightOrParticle = false;


    public Coroutine myCoorrutine;

    public bool isUp = false;

    public event Action<FichaEnMapa> OnDeath;

    public GameObject fest;

    public void Start()
    {
        UpdateMyBars();
        TileManager x = FindObjectOfType<TileManager>();
        if(x){
            OnDeath += x.OnDeathActionGeneral;
        }
    }

    public virtual bool CanActNow()
    {
        if (!RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(team)) return false;
        if (RecursosPersistentes.instancia.diccionarioEquipos[team].isPlayer) { return (team == TileManager.instance.currentTurn); } else { return false; }
        
    }

    public void UpdateMyBars()
    {

        if (baseFicha)if(baseFicha.myBars) baseFicha.myBars.UpdateDisplay(myStats);
        if(TileManager.instance != null)
        {
            TileManager.instance.ExecuteLifeCheker();
            TileManager.instance.CheckActionAbaile();
            if (TileManager.instance.currentTurn == team)
            {
                if (myStats.puntosDeAccionActual > 0)
                {
                    if (lightOrParticle)
                    {
                        if (teamLight != null)
                        {
                            teamLight.color = RecursosPersistentes.instancia.coloresEquipos[team].myShinyColor;
                            teamLight.gameObject.SetActive(true);
                        }
                        if (baseFicha) baseFicha.ActiveHaveStamina(false);
                        
                    }
                    else
                    {
                        if (baseFicha) baseFicha.ActiveHaveStamina(true);
                        if (teamLight != null)
                        {
                            //teamLight.color = RecursosPersistentes.instancia.coloresEquipos[team].myShinyColor;
                            teamLight.gameObject.SetActive(false);
                        }
                    }
                    
                }
                else
                {
                    if (teamLight != null)
                    {

                        teamLight.gameObject.SetActive(false);
                    }
                    if (baseFicha) baseFicha.ActiveHaveStamina(false);
                }

            }
            else
            {
                if (teamLight != null)
                {

                    teamLight.gameObject.SetActive(false);
                }
                if (baseFicha) baseFicha.ActiveHaveStamina(false);
            }
        }
        else
        {
            if (teamLight != null)
            {

                teamLight.gameObject.SetActive(false);
            }
        }
        
    }

    public void Rotar()
    {
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
    }

    public void swampSkin(TiposFichas myModel, Kingdoms testingKingdom, AnimationManageSistem specificModel, bool useEvolution)
    {
        
        if (characterModel)
        {
            if (!specificModel)
            {
                if(useEvolution) specificModel = characterModel.ReturnDestinedModels();
            }
            Destroy(characterModel.gameObject);
        }

        AnimationManageSistem asist = myModel.estadisticaslvl0.ReturnModel(testingKingdom, specificModel);

        if (asist)
        {
            characterModel = Instantiate(myModel.estadisticaslvl0.ReturnModel(testingKingdom, specificModel), spawnPoint);
            characterModel.transform.SetParent(transform);
            characterModel.transform.position = spawnPoint.position;
            if (baseFicha) if (baseFicha.targetPositionForUnit) characterModel.transform.position = baseFicha.targetPositionForUnit.position;
        }

        
        //currentCharAnimator = characterAnimation.GetComponent<Animator>();
    }

    public void SwampModelBase(TiposFichas myModel/*, Material teamColot*/)
    {
        if (baseFicha != null) Destroy(baseFicha.gameObject);
        GameObject f= Instantiate(myModel.estadisticaslvl0.modeloBase.gameObject, transform);
        baseFicha = f.GetComponent<BaseFichas>();
        baseFicha.transform.SetParent(transform);
        baseFicha.transform.position = transform.position;
        //Debug.Log(baseFicha.GetComponentInChildren<Renderer>().material);
        //Debug.Log(teamColot);
        baseFicha.UpdateTeam(RecursosPersistentes.instancia.coloresEquipos[team]);
        if (characterModel) {
            UnitColorManager asister = characterModel.GetComponent<UnitColorManager>();
            if (asister) asister.UpdateMaterialColor(RecursosPersistentes.instancia.coloresEquipos[team].myColor);
            if (baseFicha) if (baseFicha.targetPositionForUnit) characterModel.transform.position = baseFicha.targetPositionForUnit.position;
        }

        
        //baseFicha.GetComponentInChildren<Renderer>().material = teamColot;
    }

    public void AllTurnAction(int turno)
    {
        
        if (myStats.myPasiva != null)
        if (myStats.myPasiva.Length != 0)
        foreach(Pasivas i in myStats.myPasiva)
        {
            if (i != null)
            i.Habilidad(this, turno);
        }
    }

    public void CheckMove(HexTyle[] freeNeightbours)
    {

    }

    

    public virtual void TakeDamage(int damage, float deley)
    {
        if (damage < 0) damage = (-damage);
        myStats.HPActual -= damage;
        
        if (myStats.HPActual <= 0)
        {
            
            PlaySound(0, destroySound, Soundkind.die);

            //FindObjectOfType<AudioManager>().Play(destroySound);

            GetDestoy(deley);
        }
        else
        {
            if (damage > 0)
            {
                //string currentSound = SearchSound(Soundkind.takeDamage);

                PlaySound(0, destroySound, Soundkind.takeDamage);
                if (characterModel) characterModel.PlayDamageAnimation();
            }
            baseFicha.UpdateLife(myStats.HPActual, myStats.HPMaximaActual);
            UpdateMyBars();
        }

    }

    public void ResetActionPoints()
    {
        myStats.puntosDeAccionActual = myStats.puntosDeAccionMaximos;
        UpdateMyBars();
    }

    public void MyturnAction()
    {
        UpdateBuff();
        myStats = RecursosPersistentes.instancia.maker.lvlStats(myStats, myStats.lvl);
        baseFicha.UpdateLife(myStats.HPActual, myStats.HPMaximaActual);
        ResetActionPoints();
    }

    public void ChangeActionPoints(int amount)
    {
        myStats.puntosDeAccionActual += amount;
        UpdateMyBars();
    }

    public void CheckIfChange()
    {
        UpdateMyBars();
    }

    public void GetDestoy(float delay)
    {
        myTile.objectOverMe = null;
        RemoverDelDiccionario();
        Camera.main.GetComponent<CamaraShake>().Shake();
        if (TileManager.instance)
        {
            TileManager.instance.ExecuteLifeCheker();
        }
        if (DecorationPlace.instance)
        {
            if (DecorationPlace.instance.HaveEmpty())
            {
                myCoorrutine = StartCoroutine(MoveToGrave(delay));
            }
            else
            {
                myCoorrutine = StartCoroutine(morir(2, delay));
            }
        }
        else
        {
            myCoorrutine = StartCoroutine(morir(2, delay));
        }
        OnDeath?.Invoke(this);
    }

    public void RemoverDelDiccionario()
    {
        if(RecursosPersistentes.instancia.diccionarioEquipos != null)
        if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(team))
        {
            if (RecursosPersistentes.instancia.diccionarioEquipos[team].unidades.Contains(this))
            RecursosPersistentes.instancia.diccionarioEquipos[team].unidades.Remove(this);
        }
    }

    public void AddToDiccionario()
    {
        if (RecursosPersistentes.instancia.diccionarioEquipos != null)
            if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(team))
            {
                RecursosPersistentes.instancia.diccionarioEquipos[team].unidades.Add(this);
            }
    }

    public void PlayParticle(GameObject PlayeEfect, float delay)
    {
        StartCoroutine(PlayParticleCoorrutine(PlayeEfect, delay));
    }

    public IEnumerator PlayParticleCoorrutine(GameObject PlayeEfect, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (PlayeEfect) Instantiate(PlayeEfect, transform.position, transform.rotation);
    }

    public IEnumerator MoveToGrave(float delay)
    {
        Vector3 diePosition = DecorationPlace.instance.ReturnPlace(this);
        myTile = null;
        yield return new WaitForSeconds(delay);
        
        StartCoroutine(MoveToPosition(diePosition, 1, new Vector3(1, 7, 4)));
        if (baseFicha) baseFicha.EnableDisableBars(false);
    }

    public IEnumerator morir(float duration, float delay)
    {
        yield return new WaitForSeconds(delay);

        float elapsedTime = 0f;
        Vector3 startingPosition = transform.position;

        while (elapsedTime < duration)
        {
            transform.position = Vector3.Lerp(startingPosition, new Vector3(startingPosition.x, startingPosition.y + 10f, startingPosition.z), (elapsedTime / duration));
            transform.localScale = Vector3.Lerp(new Vector3(1,1,1), new Vector3(0, 0, 0), (elapsedTime / duration));
            elapsedTime += Time.deltaTime;
            yield return null; // Pausa hasta el siguiente frame.
        }
        Destroy(this.gameObject);
        // Asegura que el objeto llegue exactamente a la posici�n objetivo.
        //transform.position = target;
    }

    public void GetHeal(int heal)
    {
        if (heal < 0) heal = (-heal);
        myStats.HPActual += heal;

        if (myStats.HPActual > myStats.HPMaximaActual)
        {
            myStats.HPActual = myStats.HPMaximaActual;
        }
        baseFicha.UpdateLife(myStats.HPActual, myStats.HPMaximaActual);
        UpdateMyBars();
    }

    public void SetHP(int life)
    {
        myStats.HPActual = life;

        if (myStats.HPActual <= 0) myStats.HPActual = 1;
        if (myStats.HPActual > myStats.HPMaximaActual)
        {
            myStats.HPActual = myStats.HPMaximaActual;
        }
        baseFicha.UpdateLife(myStats.HPActual, myStats.HPMaximaActual);
        UpdateMyBars();
    }

    public void GetEXP(int exp)
    {
        myStats.exp += exp;
        bool asister = false;
        while(myStats.exp >= ((myStats.miOrigen.estadisticaslvl0.experienciaPorNivel * myStats.lvl) + myStats.miOrigen.estadisticaslvl0.experienciaBase))
        {
            myStats.exp -= ((myStats.miOrigen.estadisticaslvl0.experienciaPorNivel * myStats.lvl) + myStats.miOrigen.estadisticaslvl0.experienciaBase);
            myStats.lvl += 1;
            asister = true;
        }
        if (asister)
        {
            myStats = RecursosPersistentes.instancia.maker.lvlStats(myStats, myStats.lvl);
            baseFicha.UpdateLife(myStats.HPActual, myStats.HPMaximaActual);
            ChangeActionPoints(0);
            LevelFest();
        }
        /*
        if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(TileManager.instance.currentTurn) && (TileManager.instance != null) )
        {
            BloqueDiccionario nuevo = RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn];
            nuevo.points += exp * 4;
            if (nuevo.points >= RecursosPersistentes.instancia.WinCondition) nuevo.points = RecursosPersistentes.instancia.WinCondition;
            RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn] = nuevo;
            TileManager.instance.ShowPoints();
        }*/
    }

    public void DirectLevelUp(int lvl)
    {
        myStats.lvl += lvl;
        myStats = RecursosPersistentes.instancia.maker.lvlStats(myStats, myStats.lvl);
        baseFicha.UpdateLife(myStats.HPActual, myStats.HPMaximaActual);
        ChangeActionPoints(0);
        if(lvl > 0)LevelFest();
    }

    public void LevelFest(){
        if(fest && spawnPoint){
            Instantiate (fest, transform.position, transform.rotation);
        }

    }

    public void MoveMe(HexTyle target, float duration, Vector3 vec)
    {
        StopAllCoroutines();
        myCoorrutine = StartCoroutine(MoveToPosition(target.transform.position, duration, vec));
    }

    public void MoveMeUP(Vector3 target, float duration)
    {
        if (myCoorrutine == null)
        {
            myCoorrutine = StartCoroutine(MoveToTargetUpDown(target + new Vector3(0, RecursosPersistentes.instancia.rice, 0), duration));
        }
    }

    public void MoveMeDown(Vector3 target, float duration)
    {
        if (myCoorrutine == null)
        {
            myCoorrutine = StartCoroutine(MoveToTargetDown(target, duration));
            PlaySound(duration / 4, moveSound, Soundkind.step);
        }
    }

    public void MoveMeMove(HexTyle[] target, float duration, Vector3 vec)
    {
        StopAllCoroutines();
        myCoorrutine = StartCoroutine(MoveSecuenceTarget(target, duration, vec));
    }

    public IEnumerator MoveToPosition(Vector3 target, float duration, Vector3 vec)
    {
        isUp = true;
        vec.Normalize();

        transform.LookAt(new Vector3(target.x, transform.position.y, target.z));

        float elapsedTime = 0f;
        Vector3 startingPosition = transform.position;
        PlaySound(duration, moveSound, Soundkind.step);
        if (startingPosition.y != target.y)
        {
            vec.y = vec.y + vec.x;
            vec.x = 0;
        }

        //float elapsedTime = 0f;
        //Vector3 startingPosition = transform.position;

        while (elapsedTime < (duration * vec.x))
        {
            transform.position = Vector3.Lerp(startingPosition, new Vector3((startingPosition.x * .9f + target.x * .1f), target.y + RecursosPersistentes.instancia.rice, (startingPosition.z * .9f + target.z * .1f)), (elapsedTime / (duration * vec.x)));
            elapsedTime += Time.deltaTime;
            yield return null; // Pausa hasta el siguiente frame.
        }

        elapsedTime = 0f;
        startingPosition = transform.position;

        while (elapsedTime < duration * vec.y)
        {
            transform.position = Vector3.Lerp(startingPosition, new Vector3((startingPosition.x * .2f + target.x * .8f), target.y + RecursosPersistentes.instancia.rice, (startingPosition.z * .2f + target.z * .8f)), (elapsedTime / (duration * vec.y)));
            elapsedTime += Time.deltaTime;
            yield return null; // Pausa hasta el siguiente frame.
        }

        elapsedTime = 0f;
        startingPosition = transform.position;

        while (elapsedTime < duration * vec.z)
        {
            transform.position = Vector3.Lerp(startingPosition, target , (elapsedTime / (duration * vec.z)));
            elapsedTime += Time.deltaTime;
            yield return null; // Pausa hasta el siguiente frame.
        }



        // Asegura que el objeto llegue exactamente a la posici�n objetivo.
        //FindObjectOfType<AudioManager>().Play(moveSound);
        transform.position = target;

        // Puedes realizar acciones adicionales despu�s de que el objeto llegue al destino.
        Debug.Log("El objeto ha llegado a la posici�n objetivo.");
        myCoorrutine = null;
        isUp = false;
        /*if (TileManager.instance.chosenOne != this)
        {
            if(myTile)if (gameObject.activeSelf)
            {
                MoveMeDown(myTile.transform.position, TileManager.instance.upDawnTime);
            }
        }*/
    }

    public IEnumerator MoveToTarget(HexTyle target, float duration, Vector3 vec)
    {
        isUp = true;
        vec.Normalize();

        transform.LookAt(new Vector3(target.tile.unitPosition.position.x, transform.position.y, target.tile.unitPosition.position.z));

        float elapsedTime = 0f;
        Vector3 startingPosition = transform.position;
        PlaySound(duration, moveSound, Soundkind.step);
        if (startingPosition.y != target.tile.unitPosition.position.y)
        {
            vec.y = vec.y + vec.x;
            vec.x = 0;
        }

        while (elapsedTime < (duration*vec.x))
        {
            transform.position = Vector3.Lerp(startingPosition, new Vector3((startingPosition.x * .9f + target.tile.unitPosition.position.x *.1f), target.tile.unitPosition.position.y + RecursosPersistentes.instancia.rice, (startingPosition.z *.9f+ target.tile.unitPosition.position.z*.1f)), (elapsedTime / (duration*vec.x)));
            elapsedTime += Time.deltaTime;
            yield return null; // Pausa hasta el siguiente frame.
        }

        elapsedTime = 0f;
        startingPosition = transform.position;

        while (elapsedTime < duration*vec.y)
        {
            transform.position = Vector3.Lerp(startingPosition, new Vector3((startingPosition.x * .2f + target.tile.unitPosition.position.x * .8f), target.tile.unitPosition.position.y + RecursosPersistentes.instancia.rice, (startingPosition.z * .2f + target.tile.unitPosition.position.z * .8f)), (elapsedTime / (duration * vec.y)));
            elapsedTime += Time.deltaTime;
            yield return null; // Pausa hasta el siguiente frame.
        }

        elapsedTime = 0f;
        startingPosition = transform.position;

        while (elapsedTime < duration * vec.z)
        {
            transform.position = Vector3.Lerp(startingPosition, target.tile.unitPosition.position, (elapsedTime / (duration * vec.z)));
            elapsedTime += Time.deltaTime;
            yield return null; // Pausa hasta el siguiente frame.
        }


        transform.position = target.tile.unitPosition.position;

        // Puedes realizar acciones adicionales despu�s de que el objeto llegue al destino.
        Debug.Log("El objeto ha llegado a la posici�n objetivo.");
        myCoorrutine = null;
        isUp = false;
        /*if (TileManager.instance.chosenOne != this)
        {
            if (myTile) if (gameObject.activeSelf)
                {
                    MoveMeDown(myTile.transform.position, TileManager.instance.upDawnTime);
                }
        }*/
    }

    
    public IEnumerator MoveToTargetUpDown(Vector3 target, float duration)
    {
        isUp = true;
        float elapsedTime = 0f;
        Vector3 startingPosition = transform.position;

        while (elapsedTime < duration)
        {
            transform.position = Vector3.Lerp(startingPosition, target, (elapsedTime / duration));
            elapsedTime += Time.deltaTime;
            yield return null; // Pausa hasta el siguiente frame.
        }

        transform.position = target;
        myCoorrutine = null;
        /*if (TileManager.instance.chosenOne != this)
        {
            if (myTile) if (gameObject.activeSelf)
                {
                    MoveMeDown(myTile.transform.position, TileManager.instance.upDawnTime);
                }
        }*/

    }

    public IEnumerator MoveToTargetDown(Vector3 target, float duration)
    {
        float elapsedTime = 0f;
        Vector3 startingPosition = transform.position;

        while (elapsedTime < duration)
        {
            transform.position = Vector3.Lerp(startingPosition, target, (elapsedTime / duration));
            elapsedTime += Time.deltaTime;
            yield return null; // Pausa hasta el siguiente frame.
        }

        transform.position = target;
        myCoorrutine = null;
        isUp = false;
        /*if (TileManager.instance.chosenOne != this)
        {
            if (myTile) if (gameObject.activeSelf)
                {
                    MoveMeDown(myTile.transform.position, TileManager.instance.upDawnTime);
                }
        }*/

    }

    public IEnumerator MoveSecuenceTarget(HexTyle[] target, float duration, Vector3 vec)
    {
        isUp = true;
        vec.Normalize();

        foreach (HexTyle targ in target)
        {
            transform.LookAt(new Vector3(targ.tile.unitPosition.position.x, transform.position.y, targ.tile.unitPosition.position.z));
            PlaySound(duration, moveSound, Soundkind.step);
            Vector3 asister = vec;
            float elapsedTime = 0f;
            Vector3 startingPosition = transform.position;

            if (startingPosition.y != targ.tile.unitPosition.position.y)
            {
                asister.y = vec.y + vec.x;
                asister.x = 0;
            }

            //float elapsedTime = 0f;
            //Vector3 startingPosition = transform.position;

            while (elapsedTime < (duration * asister.x))
            {
                transform.position = Vector3.Lerp(startingPosition, new Vector3((startingPosition.x * .9f + targ.tile.unitPosition.position.x * .1f), targ.tile.unitPosition.position.y + RecursosPersistentes.instancia.rice, (startingPosition.z * .9f + targ.tile.unitPosition.position.z * .1f)), (elapsedTime / (duration * asister.x)));
                elapsedTime += Time.deltaTime;
                yield return null; // Pausa hasta el siguiente frame.
            }

            elapsedTime = 0f;
            startingPosition = transform.position;

            while (elapsedTime < duration * asister.y)
            {
                transform.position = Vector3.Lerp(startingPosition, new Vector3((startingPosition.x * .2f + targ.tile.unitPosition.position.x * .8f), targ.tile.unitPosition.position.y + RecursosPersistentes.instancia.rice, (startingPosition.z * .2f + targ.tile.unitPosition.position.z * .8f)), (elapsedTime / (duration * asister.y)));
                elapsedTime += Time.deltaTime;
                yield return null; // Pausa hasta el siguiente frame.
            }

            elapsedTime = 0f;
            startingPosition = transform.position;

            while (elapsedTime < duration * asister.z)
            {
                transform.position = Vector3.Lerp(startingPosition, targ.tile.unitPosition.position, (elapsedTime / (duration * asister.z)));
                elapsedTime += Time.deltaTime;
                yield return null; // Pausa hasta el siguiente frame.
            }

            // Asegura que el objeto llegue exactamente a la posici�n objetivo.
            transform.position = targ.tile.unitPosition.position;
            //FindObjectOfType<AudioManager>().Play(moveSound);
        }

        myCoorrutine = null;
        // Puedes realizar acciones adicionales despu�s de que el objeto llegue al destino.
        Debug.Log("El objeto ha llegado a la posici�n objetivo.");
        isUp = false;

    }

    public bool CanEvolve()
    {
        return false;
    }

    public void Evolve()
    {
        if (CanEvolve(this))
        {
            myStats = RecursosPersistentes.instancia.maker.Evolve(myStats.miOrigen.estadisticaslvl0.MyEvo.evolution, myStats);
            if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(team))
            {
                swampSkin(myStats.miOrigen, RecursosPersistentes.instancia.diccionarioEquipos[team].myKingdom, null, true);
            }
            else
            {
                swampSkin(myStats.miOrigen, null, null, true);
            }
            
            //user.myStats.puntosDeAccionActual = 0;
            ChangeActionPoints(-myStats.puntosDeAccionActual);
        }
    }

    public bool CanEvolve(FichaEnMapa user)
    {
        return (user.myStats.lvl >= user.myStats.miOrigen.estadisticaslvl0.MyEvo.lvlNeeded && HaveEvolution(user) && user.myStats.puntosDeAccionActual == user.myStats.puntosDeAccionMaximos);
    }

    public bool HaveEvolution(FichaEnMapa user)
    {
        return user.myStats.miOrigen.estadisticaslvl0.MyEvo.evolution;
    }

    public void ResetBuff()
    {

    }

    public void GetBuffedLimitedBuff(Vector3Int newBuffStreight, Vector3Int newBuffDextery, Vector3Int newBuffMagic, Vector3Int newBuffStamina)
    {
        
        if (CheckCanBuff(newBuffStreight, myStats.fuerzaBuff))
        {
            newBuffStreight =  AdaptValue(newBuffStreight, myStats.fuerzaBuff);
            myStats.AddBuffStreight(new Vector2Int(newBuffStreight.x, newBuffStreight.z));
            
        }
        if (CheckCanBuff(newBuffDextery, myStats.destrezaBuff))
        {
            newBuffStreight = AdaptValue(newBuffDextery, myStats.destrezaBuff);
            myStats.AddBuffDestery(new Vector2Int(newBuffDextery.x, newBuffDextery.z));
        }
        if (CheckCanBuff(newBuffMagic, myStats.magiaBuff))
        {
            newBuffStreight = AdaptValue(newBuffMagic, myStats.magiaBuff);
            myStats.AddBuffMagic(new Vector2Int(newBuffMagic.x, newBuffMagic.z));
        }
        if (CheckCanBuff(newBuffStamina, myStats.puntosDeBuff))
        {
            newBuffStreight = AdaptValue(newBuffStamina, myStats.puntosDeBuff);
            myStats.AddBuffStamine(new Vector2Int(newBuffStamina.x, newBuffStamina.z));
        }
        Debug.Log(myStats.puntosDeBuff);

        myStats = RecursosPersistentes.instancia.maker.lvlStats(myStats, myStats.lvl);
        baseFicha.UpdateLife(myStats.HPActual, myStats.HPMaximaActual);
        UpdateMyBars();
    }

    public void GetDebuffed()
    {

    }

    public void GetUnlimitedBuff(Vector2Int newBuffStreight, Vector2Int newBuffDextery, Vector2Int newBuffMagic, Vector2Int newBuffStamina)
    {

        myStats.AddBuffStreight(CheckEnoughrSize(newBuffStreight, myStats.fuerzaActual));
        myStats.AddBuffDestery(CheckEnoughrSize(newBuffDextery, myStats.destrezaActual));
        myStats.AddBuffMagic(CheckEnoughrSize(newBuffMagic, myStats.magiaActual));
        myStats.AddBuffStamine(CheckEnoughrSize(newBuffStamina, myStats.puntosDeAccionMaximos));

        myStats = RecursosPersistentes.instancia.maker.lvlStats(myStats, myStats.lvl);
        if(myStats.puntosDeAccionActual < 0)
        {
            ResetActionPoints();
            ChangeActionPoints(-myStats.puntosDeAccionActual);
        }
        baseFicha.UpdateLife(myStats.HPActual, myStats.HPMaximaActual);
        UpdateMyBars();
    }

    public Vector2Int CheckEnoughrSize(Vector2Int buff, int stat)
    {
        if (stat > buff.x * (-1))
        {
            return buff;
        }
        else
        {
            buff.x = -(stat - 1);
            return buff;
        }
    }

    public bool CheckCanBuff(Vector3Int newBuff, List<Vector2Int> currentBuff)
    {
        int i = 0;
        foreach(Vector2Int slot in currentBuff)
        {
            i += slot.x;
        }

        return (newBuff.y > i);
    }

    public void UpdateBuff()
    {
        myStats.UpdateAllBuff();
    }

    public Vector3Int AdaptValue(Vector3Int newBuff, List<Vector2Int> currentBuff)
    {
        int i = 0;
        foreach (Vector2Int slot in currentBuff)
        {
            i += slot.x;
        }

        if ((newBuff.y < i + newBuff.x)) newBuff.x = newBuff.y - i;

        return newBuff;
    }

    public string SearchSound(Soundkind soundKind)
    {
        string currentSound = "";
        List<string> Sounds = new List<string>();
        {
            foreach (SoundBlock s in myStats.miOrigen.estadisticaslvl0.myOwnSounds)
            {
                if (s.kind == soundKind) if (s.sound != "")
                    {
                        Sounds.Add(s.sound);
                        currentSound = s.sound;
                    }
            }
        }
        if (currentSound.Length > 0)
        {
            currentSound = Sounds[UnityEngine.Random.Range(0, Sounds.Count)];
        }
        return currentSound;
    }

    public void PlaySound(float espera, string soundName)
    {
        StartCoroutine(PlaySoundCoorrutine(espera, soundName));
    }

    public void PlaySound(float espera, string soundName, Soundkind soundKind)
    {
        string asister = SearchSound(soundKind);
        if (asister != "")
        {
            soundName = asister;
        }
        StartCoroutine(PlaySoundCoorrutine(espera, soundName));
    }



    public IEnumerator PlaySoundCoorrutine(float espera, string soundName)
    {
        yield return new WaitForSeconds(espera);
        FindObjectOfType<AudioManager>().Play(soundName);

    }

    public void Recicle(int newTeam, int lvl)
    {
        
        RemoverDelDiccionario();
        team = newTeam;
        myStats.fuerzaBuff = new List<Vector2Int>();
        myStats.destrezaBuff = new List<Vector2Int>();
        myStats.magiaBuff = new List<Vector2Int>();
        myStats.puntosDeBuff = new List<Vector2Int>();

        myStats = RecursosPersistentes.instancia.maker.MakeEnemy(myStats.miOrigen, lvl);
        //myStats = RecursosPersistentes.instancia.maker.lvlStats(myStats, myStats.lvl);
        baseFicha.UpdateLife(myStats.HPActual, myStats.HPMaximaActual);

        SwampModelBase(myStats.miOrigen);
        AddToDiccionario();
    }

    public void Animation(AnimationStep[] steps)
    {
        StopAllCoroutines();
        myCoorrutine = StartCoroutine(AnimationCoorrutine(steps));
    }

    public void NewAnimation(int anima)
    {
        float time = -1;
        if (characterModel)
        {
            if(anima == 0)
            {
                time = characterModel.PlayAtacAnimation();
                
            }else if( anima == 1)
            {
                time =  characterModel.PlayDamageAnimation();
            }else if(anima == 2)
            {
                time =  characterModel.PlayAoEAnimation();
            }else if( anima == 3)
            {
                time =  characterModel.PlayHelpAnimation();
            }
        }

        if (time > 0)
        {
            StopAllCoroutines();
            myCoorrutine = StartCoroutine(WaitingAnimation(time));
        }
    }

    public bool IAWorking()
    {
        int asister = 1;
        int reviever = 0;
        bool returner = false;
        Tecnica skill = null;
        if (CanEvolve(this)) { Evolve(); returner = true; }
        while (asister >0)
        {
            asister = 0;
            skill = null;
            foreach (Tecnica t in myStats.misHabilidades)
            {
                if (t)
                {
                    reviever = t.IAHabilityCheck(this);
                    if (reviever > asister)
                    {
                        skill = t;
                        asister = reviever;  
                    }
                }
            }
            if (skill)
            {
                skill.IAHability(this);
                returner = true;
            }
        }

        return returner;
    }

    public Vector3 ReturnPosition(FichaEnMapa target)
    {
        if (!target) return new Vector3(-500, -500, -500);
        if (!target.baseFicha) return target.transform.position;
        if (!target.baseFicha.targetPositionForUnit) return target.baseFicha.transform.position;
        return target.baseFicha.targetPositionForUnit.transform.position;
    }

    public void Jumper(FichaEnMapa target)
    {
        if (!target) return;
        if (!target.baseFicha) characterModel.Jumper(target.transform.position);
        if (!target.baseFicha.targetPositionForUnit) characterModel.Jumper(target.baseFicha.transform.position);
        characterModel.Jumper(target.baseFicha.targetPositionForUnit.transform.position);
    }

    public IEnumerator WaitingAnimation(float time)
    {
        MoveMeDown(myTile.tile.unitPosition.transform.position, .5f);
        yield return new WaitForSeconds(time);
        myCoorrutine = null;
        yield return null;
    }

    public IEnumerator AnimationCoorrutine(AnimationStep[] steps)
    {
        isUp = true;
        foreach (AnimationStep s in steps)
        {
            Vector3 startingPosition = transform.position;
            Quaternion startingRotation = transform.rotation;
            if (s.haveSound)
            {
                if (s.canUseSpecialSound)
                {
                    PlaySound(s.soundDelay, s.sound, s.kind);
                }
                else
                {
                    PlaySound(s.soundDelay, s.sound);
                }
            }
            float aLapsOfTime = 0;
            while (aLapsOfTime < s.duration)
            {
                transform.position = Vector3.Lerp(startingPosition, s.position, aLapsOfTime / s.duration);
                transform.rotation = Quaternion.Lerp(startingRotation, s.rotation, aLapsOfTime / s.duration);
                aLapsOfTime += Time.deltaTime;
                yield return null;
            }
        }
        myCoorrutine = null;
        isUp = false;
        
    }
}
