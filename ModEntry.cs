using System;
using System.IO;
using System.Reflection;
using System.Collections.Generic;
using System.Text.Json;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using Map = System.Collections.Generic.Dictionary<string,string>;

namespace UCRFix;
public sealed class ModEntry : Mod
{
    const string Id="misscoriel.UCRFix";
    const BindingFlags Flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance;
    string active;
    public override void Entry(IModHelper helper)
    {
        helper.Events.GameLoop.GameLaunched += (_,_)=>Refresh(true);
        helper.Events.Content.LocaleChanged += (_,_)=>Refresh(true);
        helper.Events.GameLoop.SaveLoaded += (_,_)=>Refresh(false);
        helper.Events.GameLoop.UpdateTicked += (_,_)=>{
            if(active!=null && active!=helper.Translation.Locale) Refresh(false);
        };
    }
    void Refresh(bool force)
    {
        var locale=Helper.Translation.Locale;
        if(!force && locale==active) return;
        active=locale;
        try
        {
            var info=Helper.ModRegistry.Get(Id);
            var mod=info.GetType().GetProperty("Mod",Flags)?.GetValue(info) as IMod;
            if(mod==null) throw new InvalidOperationException("UCR instance unavailable");
            Map Field(string key)=>mod.GetType().GetField(key,Flags)?.GetValue(mod) as Map
                ?? throw new MissingFieldException(key);
            var replies=Field("DefaultDialog");
            var prompts=Field("CoreDialogue");
            var tr=mod.Helper.Translation;
            if(tr.Locale!=locale) throw new InvalidOperationException("Locale mismatch: "+tr.Locale);
            var path=Path.Combine(Helper.DirectoryPath,"assets","ja.json");
            
            var sources=Apply(replies,prompts,tr,path);
            Monitor.Log($"Locale {locale}: {sources}",LogLevel.Debug);
            Helper.GameContent.InvalidateCache(a=>a.NameWithoutLocale.IsEquivalentTo("Strings/StringsFromCSFiles")
                || a.NameWithoutLocale.StartsWith("Characters/Dialogue/"));
            Monitor.Log($"Locale {locale}: {replies.Count} responses, {prompts.Count} prompts. NPC.cs.4277: {prompts["NPC.cs.4277"]} / {replies["birthdayLikeB"]}",LogLevel.Debug);
        }
        catch(Exception ex){Monitor.Log($"UCR refresh failed ({locale}): {ex}",LogLevel.Error);}
    }
    internal static string Apply(Map replies,Map prompts,ITranslationHelper tr,string path)
    {
        var next=new Map(replies);
        var core=new Map(prompts);
        string locale=(tr.Locale??"").ToLowerInvariant().Replace('_','-');
        string lang=locale.Split('-')[0];
        var ja=lang=="ja"?JsonSerializer.Deserialize<Map>(File.ReadAllText(path)):null;
        int native=0,bundled=0,fallback=0,kept=0;
        string birthday="unknown";
        var resolved=new Map();
        string Get(string key,string prior)
        {
            if(resolved.TryGetValue(key,out var cached)) return cached;
            var translations=tr.GetInAllLocales(key,false);
            string source,value;
            if((translations.TryGetValue(locale,out var t)||translations.TryGetValue(lang,out t)) && t.HasValue())
            {
                value=t.ToString(); source="UCR i18n"; native++;
            }
            else if(ja!=null && ja.TryGetValue(key,out var s))
            {
                value=s; source="Fix assets/ja.json"; bundled++;
            }
            else if(translations.TryGetValue("default",out var en) && en.HasValue())
            {
                value=en.ToString(); source="English default"; fallback++;
            }
            else {value=prior;source="unchanged";kept++;}
            if(key=="birthdayLikeB") birthday=source;
            return resolved[key]=value;
        }
        foreach(var pair in replies)
        {
            string key=pair.Key;
            if(key.StartsWith("reject_")) key=key.Replace("_hearts","_heart");
            next[pair.Key]=Get(key,pair.Value);
        }
        next["birthdayNeutralB"]=Get("birthdayNeutralB",next["birthdayNeutralA"]);
        foreach(var n in new[]{"two","four"})
            foreach(var suffix in new[]{"A","B"}){
                var k="reject_"+n+"_heart";
                if(next.TryGetValue(k+"s"+suffix,out var value)) next[k+suffix]=value;
            }
        foreach(var pair in prompts)
            core[pair.Key]=Get(pair.Key,pair.Value).Replace(" 0 recusalB#"," 0 refusal_knownB#").Replace("#r 10001 ","#$r 10001 ");
        if(core.ContainsKey("NPC.cs.4443"))
            core["NPC.cs.4444"]=Get("NPC.cs.4444",core["NPC.cs.4443"]).Replace("#r 10001 ","#$r 10001 ");
        if(core.TryGetValue("NPC.cs.4281",out var neutral))
            core["NPC.cs.4281"]=neutral.Replace("birthdayNeutralA","birthdayNeutralB");
        foreach(var p in next) replies[p.Key]=p.Value;
        foreach(var p in core) prompts[p.Key]=p.Value;
        return $"Translation sources (unique keys): UCR i18n={native}, Fix assets/ja.json={bundled}, English default={fallback}, unchanged={kept}; birthdayLikeB={birthday}";
    }
}


