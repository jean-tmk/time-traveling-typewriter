using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace TimeBureau.Chronotype;

public enum EraCode { Illuminated1400, Mechanical1888, Broadcast1927, Lunar1969, Oracle1986, Networked2001, PostHuman2099 }
public enum DriftKind { Lexical, Punctuation, Register, Temporal, Atmospheric, Bureaucratic, Collective }
public enum SignalCondition { Clear, Noisy, Folded, Duplicated, Oracular, LunarDust, EmotionallyUnavailable }

public sealed record DispatchRequest(string Sentence, EraCode Destination, int ParadoxTolerance, bool PreserveNames = true, int Variant = 0);
public sealed record DriftEvent(DriftKind Kind, string Before, string After, string Explanation);
public sealed record Edition(string Catalog, string Text, EraCode Era, SignalCondition Condition, int Drift, ImmutableArray<DriftEvent> Events, string Report);
public sealed record EraProfile(EraCode Code, int Year, string Name, string Prefix, string Suffix, string Condition, string[] Reports, string[] ApprovedNouns, string[] ApprovedVerbs);

public interface ITemporalFilter { string Name { get; } DriftKind Kind { get; } bool Applies(DispatchContext context); string Apply(string input, DispatchContext context, IList<DriftEvent> events); }
public sealed class DispatchContext
{
    public DispatchRequest Request { get; }
    public EraProfile Profile { get; }
    public Random Random { get; }
    public DispatchContext(DispatchRequest request, EraProfile profile) { Request = request; Profile = profile; Random = new Random(StableHash(request.Sentence + profile.Year + request.Variant)); }
    private static int StableHash(string value) { unchecked { var hash = 23; foreach (var c in value) hash = hash * 31 + c; return hash; } }
    public bool Chance(int percent) => Random.Next(100) < Math.Clamp(percent, 0, 100);
    public T Pick<T>(IReadOnlyList<T> values) => values[Random.Next(values.Count)];
}

public sealed class TemporalEngine
{
    private readonly ImmutableDictionary<EraCode, EraProfile> _profiles;
    private readonly ImmutableArray<ITemporalFilter> _filters;
    public TemporalEngine() { _profiles = BuildProfiles().ToImmutableDictionary(x => x.Code); _filters = BuildFilters().ToImmutableArray(); }
    public IReadOnlyCollection<EraProfile> Profiles => _profiles.Values;

    public Edition Dispatch(DispatchRequest request)
    {
        Validate(request); var profile = _profiles[request.Destination]; var context = new DispatchContext(request, profile); var events = new List<DriftEvent>();
        var text = Normalize(request.Sentence); foreach (var filter in _filters.Where(x => x.Applies(context))) text = filter.Apply(text, context, events);
        text = profile.Prefix + text + profile.Suffix; text = RepairGrammar(text); var drift = Math.Clamp(events.Count * 7 + request.ParadoxTolerance / 4 + request.Variant * 3, 3, 99);
        return new Edition(Catalog(profile, request, text), text, profile.Code, Condition(profile.Code, request.ParadoxTolerance), drift, events.ToImmutableArray(), context.Pick(profile.Reports));
    }

    public IReadOnlyList<Edition> DispatchVariants(string sentence, EraCode era, int paradox, int count = 3) => Enumerable.Range(0, Math.Clamp(count, 1, 12)).Select(i => Dispatch(new DispatchRequest(sentence, era, paradox, true, i))).ToArray();
    public IReadOnlyList<Edition> GrandTour(string sentence, int paradox = 42) => Enum.GetValues<EraCode>().Select((era, i) => Dispatch(new DispatchRequest(sentence, era, paradox, true, i))).ToArray();
    public string Explain(Edition edition) => edition.Events.Length == 0 ? "The sentence arrived suspiciously intact." : string.Join(" ", edition.Events.Select(e => e.Explanation));
    private static void Validate(DispatchRequest request) { if (string.IsNullOrWhiteSpace(request.Sentence)) throw new ArgumentException("A blank sentence cannot be temporally routed."); if (request.Sentence.Length > 150) throw new ArgumentOutOfRangeException(nameof(request), "Sentence exceeds Form TT-09."); }
    private static string Normalize(string input) { var value = Regex.Replace(input.Trim(), @"\s+", " "); value = char.ToUpperInvariant(value[0]) + value[1..]; return Regex.IsMatch(value, @"[.!?]$") ? value : value + "."; }
    private static string RepairGrammar(string input) { var text = Regex.Replace(input, @"\s+([,.;:!?])", "$1"); text = Regex.Replace(text, @"([.!?])([A-Z])", "$1 $2"); text = Regex.Replace(text, @"\.{2,}", "."); return text.Trim(); }
    private static string Catalog(EraProfile p, DispatchRequest r, string text) { var bytes = SHA256.HashData(Encoding.UTF8.GetBytes($"{p.Year}|{r.Sentence}|{r.Variant}|{text}")); return $"TT-{p.Year}-{Convert.ToHexString(bytes)[..4]}"; }
    private static SignalCondition Condition(EraCode era, int paradox) => era switch { EraCode.Lunar1969 => SignalCondition.LunarDust, EraCode.Oracle1986 => SignalCondition.Oracular, EraCode.Networked2001 => SignalCondition.EmotionallyUnavailable, EraCode.PostHuman2099 => SignalCondition.Folded, _ when paradox > 75 => SignalCondition.Duplicated, _ when paradox > 45 => SignalCondition.Noisy, _ => SignalCondition.Clear };

    private static IEnumerable<ITemporalFilter> BuildFilters()
    {
        yield return new ProperNounCustodian(); yield return new ArticleHistorian(); yield return new MechanicalCertifier(); yield return new BroadcastAnnouncer();
        yield return new LunarTelemetryFilter(); yield return new OracleForecastFilter(); yield return new NetworkForwardingFilter(); yield return new CollectivePronounFilter();
        yield return new AdverbWeatherFilter(); yield return new PunctuationCustomsFilter(); yield return new TemporalLeakFilter(); yield return new BureaucraticFootnoteFilter();
    }

    private static IEnumerable<EraProfile> BuildProfiles()
    {
        yield return new(EraCode.Illuminated1400,1400,"ILLUMINATED","Here beginneth the account: "," — witnessed beneath a patient gold moon.","decorated by candlelight",new[]{"Three monks disputed the comma. The comma prevailed.","A rabbit was added to the margin for legal reasons.","The initial letter now owns a small parcel of land.","Blue pigment has been invoiced separately."},new[]{"moon","garden","pilgrim","candle","margin","bell"},new[]{"witnesseth","wandereth","keepeth","remembereth"});
        yield return new(EraCode.Mechanical1888,1888,"MECHANICAL","By patent and proper mechanism, ","; its operation remains entirely dependable.","mechanically persuasive",new[]{"The sentence arrived smelling faintly of machine oil.","A gear has taken personal responsibility for the verb.","The patent clerk approved the metaphor reluctantly.","Two rivets requested co-authorship."},new[]{"engine","apparatus","lever","telegram","mechanism","clerk"},new[]{"operates","calculates","transmits","certifies"});
        yield return new(EraCode.Broadcast1927,1927,"BROADCAST","Attention, listeners: "," This concludes the authorized report.","ready for the evening bulletin",new[]{"Applause was detected where no audience was present.","The microphone requests a more dramatic noun.","Static has been promoted to supporting evidence.","The announcer wore the semicolon beautifully."},new[]{"listener","bulletin","studio","signal","orchestra","sponsor"},new[]{"announces","reports","broadcasts","interrupts"});
        yield return new(EraCode.Lunar1969,1969,"LUNAR","TRANSMISSION LOG: "," Houston has chosen not to comment.","approved for low gravity",new[]{"The period landed six minutes before the rest of the sentence.","Lunar dust was found between two syllables.","Mission control has misplaced the ordinary explanation.","The sentence weighs one-sixth of what it remembers."},new[]{"module","orbit","mission","crater","telemetry","horizon"},new[]{"orbits","lands","transmits","drifts"});
        yield return new(EraCode.Oracle1986,1986,"ORACLE","The machine already remembers that "," Please rewind before believing.","slightly oracular",new[]{"A comma was found wearing the wrong decade.","The forecast contains a 70% chance of metaphor.","The cassette has recorded an event that has not occurred.","One pixel refuses to disclose its source."},new[]{"cassette","oracle","mall","pixel","forecast","hallway"},new[]{"predicts","rewinds","glows","remembers"});
        yield return new(EraCode.Networked2001,2001,"NETWORKED","Fwd: Fwd: IMPORTANT — "," Click here to remember why this mattered.","forwarded seventeen times",new[]{"The message briefly became somebody's away status.","One attachment remains emotionally unavailable.","The modem sang before opening the sentence.","The cursor has been waiting here since yesterday."},new[]{"inbox","cursor","attachment","webpage","screenname","modem"},new[]{"downloads","forwards","connects","buffers"});
        yield return new(EraCode.PostHuman2099,2099,"POST-HUMAN","WE/IT RECALL: "," [sentiment retained; authorship deprecated]","translated from collective weather",new[]{"The archive says your sentence has always belonged to everyone.","A future reader has left you a feeling instead of a footnote.","Authorship dissolved safely during transit.","The sentence voted to remain unfinished."},new[]{"collective","weather","archive","memory","consensus","afterimage"},new[]{"co-remembers","diffuses","becomes","recurs"});
    }
}

public abstract class FilterBase : ITemporalFilter
{
    public abstract string Name { get; } public abstract DriftKind Kind { get; } public abstract bool Applies(DispatchContext context); protected abstract string Transform(string input, DispatchContext context);
    public string Apply(string input, DispatchContext context, IList<DriftEvent> events) { var output = Transform(input, context); if (output != input) events.Add(new(Kind,input,output,$"{Name} altered the sentence according to {context.Profile.Name.ToLowerInvariant()} routing rules.")); return output; }
    protected static string ReplaceFirst(string input,string pattern,string replacement)=>Regex.Replace(input,pattern,replacement,RegexOptions.IgnoreCase,TimeSpan.FromMilliseconds(100));
}
public sealed class ProperNounCustodian : FilterBase { public override string Name=>"Proper Noun Custodian";public override DriftKind Kind=>DriftKind.Bureaucratic;public override bool Applies(DispatchContext c)=>!c.Request.PreserveNames;protected override string Transform(string s,DispatchContext c)=>Regex.Replace(s,@"\b[A-Z][a-z]{2,}\b",m=>c.Pick(new[]{"Someone","A Place","The Department"}));}
public sealed class ArticleHistorian : FilterBase { public override string Name=>"Article Historian";public override DriftKind Kind=>DriftKind.Register;public override bool Applies(DispatchContext c)=>c.Request.Destination==EraCode.Illuminated1400||c.Request.Variant>0;protected override string Transform(string s,DispatchContext c)=>ReplaceFirst(s,@"\b(the|a|an)\b",c.Request.Variant%2==0?"the aforesaid":"that particular");}
public sealed class MechanicalCertifier : FilterBase { public override string Name=>"Mechanical Certifier";public override DriftKind Kind=>DriftKind.Bureaucratic;public override bool Applies(DispatchContext c)=>c.Request.Destination==EraCode.Mechanical1888;protected override string Transform(string s,DispatchContext c)=>ReplaceFirst(s,@"\b(is|was|will be)\b","is hereby certified to be");}
public sealed class BroadcastAnnouncer : FilterBase { public override string Name=>"Broadcast Announcer";public override DriftKind Kind=>DriftKind.Register;public override bool Applies(DispatchContext c)=>c.Request.Destination==EraCode.Broadcast1927;protected override string Transform(string s,DispatchContext c)=>s.Replace("!","—and how!");}
public sealed class LunarTelemetryFilter : FilterBase { public override string Name=>"Lunar Telemetry";public override DriftKind Kind=>DriftKind.Atmospheric;public override bool Applies(DispatchContext c)=>c.Request.Destination==EraCode.Lunar1969;protected override string Transform(string s,DispatchContext c)=>ReplaceFirst(s,@"\bwent\b","entered a low and uncertain orbit");}
public sealed class OracleForecastFilter : FilterBase { public override string Name=>"Oracle Forecast";public override DriftKind Kind=>DriftKind.Temporal;public override bool Applies(DispatchContext c)=>c.Request.Destination==EraCode.Oracle1986;protected override string Transform(string s,DispatchContext c)=>ReplaceFirst(s,@"\b(will|would)\b","has already decided to");}
public sealed class NetworkForwardingFilter : FilterBase { public override string Name=>"Network Forwarder";public override DriftKind Kind=>DriftKind.Bureaucratic;public override bool Applies(DispatchContext c)=>c.Request.Destination==EraCode.Networked2001;protected override string Transform(string s,DispatchContext c)=>s+" [attachment omitted]";}
public sealed class CollectivePronounFilter : FilterBase { public override string Name=>"Collective Pronoun Office";public override DriftKind Kind=>DriftKind.Collective;public override bool Applies(DispatchContext c)=>c.Request.Destination==EraCode.PostHuman2099;protected override string Transform(string s,DispatchContext c)=>Regex.Replace(s,@"\b(I|me|my|mine)\b",m=>m.Value.ToLowerInvariant() switch{"i"=>"we","me"=>"us","my"=>"our",_=>"ours"},RegexOptions.IgnoreCase);}
public sealed class AdverbWeatherFilter : FilterBase { public override string Name=>"Adverb Weather Station";public override DriftKind Kind=>DriftKind.Atmospheric;public override bool Applies(DispatchContext c)=>c.Chance(c.Request.ParadoxTolerance/2);protected override string Transform(string s,DispatchContext c)=>ReplaceFirst(s,@"\b(quietly|slowly|quickly|carefully)\b",c.Pick(new[]{"under gathering weather","with administrative tenderness","as though already remembered"}));}
public sealed class PunctuationCustomsFilter : FilterBase { public override string Name=>"Punctuation Customs";public override DriftKind Kind=>DriftKind.Punctuation;public override bool Applies(DispatchContext c)=>c.Request.ParadoxTolerance>60;protected override string Transform(string s,DispatchContext c)=>c.Request.Variant%2==0?s.Replace(","," —"):s.Replace(";",":");}
public sealed class TemporalLeakFilter : FilterBase { public override string Name=>"Temporal Leak Detector";public override DriftKind Kind=>DriftKind.Temporal;public override bool Applies(DispatchContext c)=>c.Chance(c.Request.ParadoxTolerance/3);protected override string Transform(string s,DispatchContext c)=>ReplaceFirst(s,@"\b(today|tomorrow|yesterday)\b",c.Pick(new[]{"a Thursday still under review","the day after the calendar apologized","an afternoon filed in the wrong century"}));}
public sealed class BureaucraticFootnoteFilter : FilterBase { public override string Name=>"Footnote Compliance Desk";public override DriftKind Kind=>DriftKind.Bureaucratic;public override bool Applies(DispatchContext c)=>c.Request.Variant>=2;protected override string Transform(string s,DispatchContext c)=>s+" (This claim has not been inspected by the Time Bureau.)";}
