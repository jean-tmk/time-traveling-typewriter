using System;
using System.Collections.Generic;
using System.Linq;

namespace TimeBureau.Chronotype;

// Framework-free executable specifications. These are intentionally kept beside the
// engine so the same behavioral contract can be run in a browser build, a console
// harness, or a future WebAssembly host without importing a test framework.
public static class TemporalEngineSpecifications
{
    public sealed record Specification(string Name, Func<TemporalEngine, bool> Check);

    public static IReadOnlyList<Specification> All { get; } = new List<Specification>
    {
        new("blank messages are rejected", engine => Throws<ArgumentException>(() => engine.Dispatch(new("", EraCode.Oracle1986, 42)))),
        new("whitespace messages are rejected", engine => Throws<ArgumentException>(() => engine.Dispatch(new("   ", EraCode.Oracle1986, 42)))),
        new("long messages are rejected", engine => Throws<ArgumentOutOfRangeException>(() => engine.Dispatch(new(new string('x',151), EraCode.Oracle1986,42)))),
        new("all profiles are registered", engine => engine.Profiles.Count == 7),
        new("all profile years are unique", engine => engine.Profiles.Select(x => x.Year).Distinct().Count() == 7),
        new("all profile names are unique", engine => engine.Profiles.Select(x => x.Name).Distinct().Count() == 7),
        new("all profiles include reports", engine => engine.Profiles.All(x => x.Reports.Length >= 4)),
        new("all profiles include nouns", engine => engine.Profiles.All(x => x.ApprovedNouns.Length >= 6)),
        new("all profiles include verbs", engine => engine.Profiles.All(x => x.ApprovedVerbs.Length >= 4)),
        new("catalogs begin with bureau prefix", engine => engine.Dispatch(new("A clock sneezed",EraCode.Oracle1986,42)).Catalog.StartsWith("TT-")),
        new("catalog contains destination year", engine => engine.Dispatch(new("A clock sneezed",EraCode.Lunar1969,42)).Catalog.Contains("1969")),
        new("catalog is stable", engine => SameCatalog(engine,"The hallway remembered us",EraCode.Oracle1986,42,0)),
        new("variant changes catalog", engine => DifferentCatalog(engine,"The hallway remembered us",EraCode.Oracle1986,42)),
        new("normalization adds a period", engine => Contains(engine,"The clock waited",EraCode.Oracle1986,"waited.")),
        new("normalization preserves a question", engine => Contains(engine,"Did the clock wait?",EraCode.Oracle1986,"wait?")),
        new("normalization preserves excitement", engine => Contains(engine,"The clock escaped!",EraCode.Oracle1986,"escaped!")),
        new("normalization removes duplicate spaces", engine => !Text(engine,"The  clock   waited",EraCode.Oracle1986).Contains("  ")),
        new("normalization capitalizes opening", engine => Text(engine,"the clock waited",EraCode.Mechanical1888).Contains("The clock")),
        new("illuminated edition has opening", engine => Text(engine,"The door waited",EraCode.Illuminated1400).StartsWith("Here beginneth")),
        new("illuminated edition has witness", engine => Contains(engine,"The door waited",EraCode.Illuminated1400,"witnessed")),
        new("illuminated condition is clear at zero paradox", engine => Condition(engine,EraCode.Illuminated1400,0,SignalCondition.Clear)),
        new("illuminated edition preserves proper nouns", engine => Contains(engine,"Jean visited Florida",EraCode.Illuminated1400,"Jean")),
        new("illuminated edition can redact proper nouns", engine => !Text(engine,new("Jean visited Florida",EraCode.Illuminated1400,42,false)).Contains("Jean")),
        new("mechanical edition declares patent", engine => Text(engine,"The bell rang",EraCode.Mechanical1888).StartsWith("By patent")),
        new("mechanical edition promises operation", engine => Contains(engine,"The bell rang",EraCode.Mechanical1888,"operation remains")),
        new("mechanical edition marks being verbs", engine => Contains(engine,"The bell is late",EraCode.Mechanical1888,"certified")),
        new("mechanical edition is clear at low paradox", engine => Condition(engine,EraCode.Mechanical1888,10,SignalCondition.Clear)),
        new("mechanical reports are nonempty", engine => ReportPresent(engine,EraCode.Mechanical1888)),
        new("broadcast edition addresses listeners", engine => Text(engine,"The moon arrived",EraCode.Broadcast1927).StartsWith("Attention, listeners")),
        new("broadcast edition concludes report", engine => Contains(engine,"The moon arrived",EraCode.Broadcast1927,"authorized report")),
        new("broadcast exclamation is period aware", engine => !Text(engine,"The moon arrived!",EraCode.Broadcast1927).Contains("!!")),
        new("broadcast edition can become noisy", engine => Condition(engine,EraCode.Broadcast1927,50,SignalCondition.Noisy)),
        new("broadcast edition can duplicate", engine => Condition(engine,EraCode.Broadcast1927,90,SignalCondition.Duplicated)),
        new("lunar edition starts as telemetry", engine => Text(engine,"The module waited",EraCode.Lunar1969).StartsWith("TRANSMISSION LOG")),
        new("lunar edition mentions Houston", engine => Contains(engine,"The module waited",EraCode.Lunar1969,"Houston")),
        new("lunar condition retains dust", engine => Condition(engine,EraCode.Lunar1969,0,SignalCondition.LunarDust)),
        new("lunar went enters orbit", engine => Contains(engine,"The sentence went home",EraCode.Lunar1969,"orbit")),
        new("lunar report is present", engine => ReportPresent(engine,EraCode.Lunar1969)),
        new("oracle edition claims memory", engine => Text(engine,"The hallway glowed",EraCode.Oracle1986).StartsWith("The machine already remembers")),
        new("oracle edition requests rewind", engine => Contains(engine,"The hallway glowed",EraCode.Oracle1986,"rewind")),
        new("oracle condition is oracular", engine => Condition(engine,EraCode.Oracle1986,42,SignalCondition.Oracular)),
        new("oracle changes future certainty", engine => Contains(engine,"The clock will ring",EraCode.Oracle1986,"already decided")),
        new("oracle report is present", engine => ReportPresent(engine,EraCode.Oracle1986)),
        new("network edition is forwarded", engine => Text(engine,"The cursor waited",EraCode.Networked2001).StartsWith("Fwd: Fwd:")),
        new("network edition omits attachment", engine => Contains(engine,"The cursor waited",EraCode.Networked2001,"attachment omitted")),
        new("network edition asks user to click", engine => Contains(engine,"The cursor waited",EraCode.Networked2001,"Click here")),
        new("network signal is unavailable", engine => Condition(engine,EraCode.Networked2001,42,SignalCondition.EmotionallyUnavailable)),
        new("network report is present", engine => ReportPresent(engine,EraCode.Networked2001)),
        new("post-human edition is collective", engine => Text(engine,"I kept my memory",EraCode.PostHuman2099).StartsWith("WE/IT RECALL")),
        new("post-human edition changes I to we", engine => Contains(engine,"I kept my memory",EraCode.PostHuman2099,"We kept our")),
        new("post-human edition deprecates authorship", engine => Contains(engine,"I kept my memory",EraCode.PostHuman2099,"authorship deprecated")),
        new("post-human signal is folded", engine => Condition(engine,EraCode.PostHuman2099,42,SignalCondition.Folded)),
        new("post-human report is present", engine => ReportPresent(engine,EraCode.PostHuman2099)),
        new("grand tour returns seven editions", engine => engine.GrandTour("The blue hour waited").Count == 7),
        new("grand tour returns every era", engine => engine.GrandTour("The blue hour waited").Select(x=>x.Era).Distinct().Count()==7),
        new("grand tour catalogs are unique", engine => engine.GrandTour("The blue hour waited").Select(x=>x.Catalog).Distinct().Count()==7),
        new("variant request honors count one", engine => engine.DispatchVariants("The blue hour waited",EraCode.Oracle1986,42,1).Count==1),
        new("variant request honors count three", engine => engine.DispatchVariants("The blue hour waited",EraCode.Oracle1986,42,3).Count==3),
        new("variant request clamps high counts", engine => engine.DispatchVariants("The blue hour waited",EraCode.Oracle1986,42,99).Count==12),
        new("variant request clamps low counts", engine => engine.DispatchVariants("The blue hour waited",EraCode.Oracle1986,42,0).Count==1),
        new("variant catalogs differ", engine => engine.DispatchVariants("The blue hour waited",EraCode.Oracle1986,42,3).Select(x=>x.Catalog).Distinct().Count()==3),
        new("drift never falls below three", engine => engine.Dispatch(new("Hello",EraCode.Mechanical1888,0)).Drift>=3),
        new("drift never exceeds ninety-nine", engine => engine.Dispatch(new("Hello tomorrow, quietly",EraCode.Networked2001,100,true,11)).Drift<=99),
        new("higher paradox does not reduce base drift", engine => Drift(engine,EraCode.Mechanical1888,100)>=Drift(engine,EraCode.Mechanical1888,0)),
        new("edition stores its destination", engine => engine.Dispatch(new("Hello",EraCode.Broadcast1927,42)).Era==EraCode.Broadcast1927),
        new("edition stores drift events", engine => engine.Dispatch(new("The modem waited",EraCode.Networked2001,42)).Events.Length>0),
        new("edition explanation is readable", engine => engine.Explain(engine.Dispatch(new("The modem waited",EraCode.Networked2001,42))).Length>20),
        new("quiet edition explains intact arrival", engine => engine.Explain(new("TT-1","Hello.",EraCode.Mechanical1888,SignalCondition.Clear,3,System.Collections.Immutable.ImmutableArray<DriftEvent>.Empty,"Okay" )).Contains("intact")),
        new("same input produces same text", engine => SameText(engine,"Please return this memory",EraCode.PostHuman2099,73,2)),
        new("same input produces same report", engine => SameReport(engine,"Please return this memory",EraCode.PostHuman2099,73,2)),
        new("catalog has expected segment count", engine => engine.Dispatch(new("Hello",EraCode.Broadcast1927,42)).Catalog.Split('-').Length==3),
        new("catalog suffix has four characters", engine => engine.Dispatch(new("Hello",EraCode.Broadcast1927,42)).Catalog.Split('-')[2].Length==4),
        new("catalog suffix is hexadecimal", engine => engine.Dispatch(new("Hello",EraCode.Broadcast1927,42)).Catalog.Split('-')[2].All(Uri.IsHexDigit)),
        new("reports do not end blank", engine => engine.GrandTour("Hello").All(x=>!string.IsNullOrWhiteSpace(x.Report))),
        new("texts do not contain double spaces", engine => engine.GrandTour("The   moon waited").All(x=>!x.Text.Contains("  "))),
        new("texts do not contain space before punctuation", engine => engine.GrandTour("The moon waited , quietly").All(x=>!x.Text.Contains(" ,"))),
        new("texts retain semantic source phrase", engine => engine.GrandTour("The peculiar moon waited").Count(x=>x.Text.Contains("moon",StringComparison.OrdinalIgnoreCase))==7),
        new("question survives grand tour", engine => engine.GrandTour("Did the moon wait?").All(x=>x.Text.Contains('?'))),
        new("proper noun survives grand tour", engine => engine.GrandTour("Jean found Tuesday").All(x=>x.Text.Contains("Jean"))),
        new("each era has a human-readable condition", engine => engine.Profiles.All(x=>x.Condition.Contains(' '))),
        new("each era year is plausible fiction", engine => engine.Profiles.All(x=>x.Year>=1400&&x.Year<=2099)),
        new("each era code is represented once", engine => engine.Profiles.GroupBy(x=>x.Code).All(g=>g.Count()==1)),
        new("illuminated year is fourteen hundred", engine => engine.Profiles.Single(x=>x.Code==EraCode.Illuminated1400).Year==1400),
        new("mechanical year is eighteen eighty-eight", engine => engine.Profiles.Single(x=>x.Code==EraCode.Mechanical1888).Year==1888),
        new("broadcast year is nineteen twenty-seven", engine => engine.Profiles.Single(x=>x.Code==EraCode.Broadcast1927).Year==1927),
        new("lunar year is nineteen sixty-nine", engine => engine.Profiles.Single(x=>x.Code==EraCode.Lunar1969).Year==1969),
        new("oracle year is nineteen eighty-six", engine => engine.Profiles.Single(x=>x.Code==EraCode.Oracle1986).Year==1986),
        new("networked year is two thousand one", engine => engine.Profiles.Single(x=>x.Code==EraCode.Networked2001).Year==2001),
        new("post-human year is twenty ninety-nine", engine => engine.Profiles.Single(x=>x.Code==EraCode.PostHuman2099).Year==2099),
    };

    public static IReadOnlyList<string> RunAll()
    {
        var engine = new TemporalEngine(); var failures = new List<string>();
        foreach (var spec in All) { try { if (!spec.Check(engine)) failures.Add(spec.Name); } catch (Exception error) { failures.Add($"{spec.Name}: {error.GetType().Name}"); } }
        return failures;
    }

    private static bool Throws<T>(Action action) where T:Exception { try { action(); return false; } catch(T) { return true; } }
    private static string Text(TemporalEngine e,string s,EraCode era)=>e.Dispatch(new(s,era,42)).Text;
    private static string Text(TemporalEngine e,DispatchRequest r)=>e.Dispatch(r).Text;
    private static bool Contains(TemporalEngine e,string s,EraCode era,string value)=>Text(e,s,era).Contains(value,StringComparison.OrdinalIgnoreCase);
    private static bool Condition(TemporalEngine e,EraCode era,int paradox,SignalCondition condition)=>e.Dispatch(new("The sentence waited",era,paradox)).Condition==condition;
    private static bool ReportPresent(TemporalEngine e,EraCode era)=>!string.IsNullOrWhiteSpace(e.Dispatch(new("The sentence waited",era,42)).Report);
    private static int Drift(TemporalEngine e,EraCode era,int paradox)=>e.Dispatch(new("The sentence waited",era,paradox)).Drift;
    private static bool SameCatalog(TemporalEngine e,string s,EraCode era,int paradox,int variant){var a=e.Dispatch(new(s,era,paradox,true,variant));var b=e.Dispatch(new(s,era,paradox,true,variant));return a.Catalog==b.Catalog;}
    private static bool DifferentCatalog(TemporalEngine e,string s,EraCode era){var a=e.Dispatch(new(s,era,42,true,0));var b=e.Dispatch(new(s,era,42,true,1));return a.Catalog!=b.Catalog;}
    private static bool SameText(TemporalEngine e,string s,EraCode era,int paradox,int variant){var a=e.Dispatch(new(s,era,paradox,true,variant));var b=e.Dispatch(new(s,era,paradox,true,variant));return a.Text==b.Text;}
    private static bool SameReport(TemporalEngine e,string s,EraCode era,int paradox,int variant){var a=e.Dispatch(new(s,era,paradox,true,variant));var b=e.Dispatch(new(s,era,paradox,true,variant));return a.Report==b.Report;}
}
