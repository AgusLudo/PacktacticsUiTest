using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class CCHaveUnitWithCondition : CampainCondition
{
    public bool chechLevel;
    public int targetLevel;
    public bool checkRace;
    public TiposFichas unitRace;
    public bool chekunitName;
    public string unitName;
    public int TargetTeam = 1;
    public bool byTags;
    public Faction[] tags;

    public override bool CheckCondition(TutorialScriptManage manager)
    {
        if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(TargetTeam))
        {
            FichaEnMapa[] filteredUnits = RecursosPersistentes.instancia.diccionarioEquipos[TargetTeam].unidades.Where(x => x).ToArray();
            filteredUnits = Filter(filteredUnits);
            if (invert) return !filteredUnits.Any();
            return filteredUnits.Any();
        }
        else { return invert; }
    }

    public FichaEnMapa[] Filter(FichaEnMapa[] filteredUnits)
    {

        if (chekunitName && unitName != "") filteredUnits = filteredUnits.Where(x => x.myStats.name == unitName).ToArray();
        if (checkRace && unitRace) filteredUnits = filteredUnits.Where(x => x.myStats.miOrigen == unitRace).ToArray();
        if (chechLevel) filteredUnits = filteredUnits.Where(x => x.myStats.lvl >= targetLevel).ToArray();
        if (byTags) filteredUnits = filteredUnits.Where(x => HaveTag(x)).ToArray();

        return filteredUnits;
    }

    public bool HaveTag(FichaEnMapa unit)
    {
        if (!unit) return false;
        foreach(Faction f in tags)
        {
            foreach (Faction k in unit.myStats.miOrigen.estadisticaslvl0.myFactions)
            {
                if (k == f) return true;
            }
        }
        return false;
        
    }
}
