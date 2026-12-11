namespace BetterCards.Core;

public sealed record NumberParameter(string Name, decimal Minimum, decimal Maximum, bool Integer = true,decimal DisplayScale=1);
public sealed record TemplateSpec(string Id, EffectTiming Timing, IReadOnlySet<EffectTarget> Targets,
    IReadOnlyList<NumberParameter> Parameters, Func<EffectDefinition, int, string> Describe)
{
    public ExtensionDependency? Extension { get; init; }
}

public sealed class ModuleRegistry
{
    private readonly Dictionary<string, TemplateSpec> _templates = new(StringComparer.Ordinal);
    public IEnumerable<TemplateSpec> All => _templates.Values;
    public void Register(TemplateSpec template)
    {
        template=template with {Parameters=template.Parameters.Select(p=>{
            // Ratios are stored as factors, but edited in whole percentage points.
            var ratio=!template.Id.StartsWith("Ext.",StringComparison.Ordinal)&&(p.Name=="multiplier" || template.Id=="Legacy099.TeamFlanking"&&p.Name=="amount");
            return ratio?p with{Integer=true,DisplayScale=100}:
                template.Id.StartsWith("Role.")||template.Id.StartsWith("RolePower.")||template.Id.StartsWith("Legacy099.")?p with{Integer=true}:p;
        }).ToArray()};
        if (!_templates.TryAdd(template.Id, template)) throw new InvalidOperationException($"Duplicate template {template.Id}.");
    }
    public TemplateSpec Get(string id) => _templates.TryGetValue(id, out var spec) ? spec :
        throw new InvalidDataException($"Unsupported template '{id}'. No native-card fallback is permitted.");
    public void ReplaceDescription(string id,Func<EffectDefinition,int,string> describe)=>_templates[id]=Get(id) with{Describe=describe};

    public string Describe(ModularCardDefinition card, int level)
    {
        card.CheckLevel(level);
        return string.Join("\n", card.Effects.Where(x => x.ActiveAt(level)).Select(x => Get(x.Template).Describe(x, level)));
    }

    public IReadOnlyList<string> Validate(CardConfiguration config, bool allowUnavailableExtensions = false)
    {
        var errors = new List<string>();
        if (config.SchemaVersion != 2) errors.Add("Unsupported schemaVersion.");
        if (config.RuntimeVersion is not ("0.114.0" or CardConfiguration.CurrentRuntime) || config.RuleVersion is not ("0.113" or "0.114" or "0.115")) errors.Add("Unsupported game/rule version.");
        if(config.Scope is not (null or "AllCharacters" or "AllCharactersWithColorless" or "AllCards"))errors.Add("Unsupported configuration scope.");
        // RuleVersion is retained as legacy catalog metadata. Effects carry historical behavior.
        if (config.Cards is null) return ["cards must not be null."];
        var sadnessCards = config.Cards.Where(c => c?.Tags?.Contains("Sadness") == true).ToList();
        if (sadnessCards.Count > 1)
            errors.Add("每套方案最多指定一种悲伤牌，请只保留一张的「悲伤」标签：" + string.Join("、", sadnessCards.Select(c => c.Name)));
        var ids = new HashSet<string>(StringComparer.Ordinal);
        var replaces = new HashSet<string>(StringComparer.Ordinal);
        foreach (var card in config.Cards)
        {
            if (card is null) { errors.Add("Null card."); continue; }
            var p = card.Id ?? "<null>";
            if (string.IsNullOrWhiteSpace(card.Id) || !card.Id.StartsWith("CARD.BETTER_CARDS_", StringComparison.Ordinal) || !ids.Add(card.Id))
                errors.Add($"{p}: invalid or duplicate isolated id.");
            if(card.Id!=null && !System.Text.RegularExpressions.Regex.IsMatch(card.Id,@"^CARD\.BETTER_CARDS_[A-Z0-9_]+$"))errors.Add($"{p}: invalid identity characters.");
            if(card.StartingCopies is <0 or >999)errors.Add($"{p}: invalid starting copies.");
            if(card.Artwork is {} art && !art.IsValid)errors.Add($"{p}: 卡图引用无效，只能使用卡图库图片或原版卡牌身份。");
            if (card.Replaces is not null && (!replaces.Add(card.Replaces) || card.Replaces == card.Id)) errors.Add($"{p}: invalid replacement.");
            if (string.IsNullOrWhiteSpace(card.Name)) errors.Add($"{p}: name required.");
            if (card.CardType is not ("Attack" or "Skill" or "Power" or "Status" or "Curse" or "Quest")) errors.Add($"{p}: invalid type.");
            if (card.Rarity is not ("Basic" or "Common" or "Uncommon" or "Rare" or "Ancient" or "Event" or "Token" or "Status" or "Curse" or "Quest")) errors.Add($"{p}: invalid rarity.");
            if (string.IsNullOrWhiteSpace(card.VisualPool) || string.IsNullOrWhiteSpace(card.RewardPool)) errors.Add($"{p}: pools required.");
            if (card.MaximumUpgradeLevel < 0) errors.Add($"{p}: invalid upgrade cap.");
            if (card.Cost is null) errors.Add($"{p}: cost required.");
            else CheckNumber(card.Cost, new("cost", card.Keywords?.Contains("Unplayable") == true ? -1 : 0, 99), 0, card.MaximumUpgradeLevel, p, errors);
            if(card.StarCost is {} stars)CheckNumber(stars,new("starCost",-1,999),0,card.MaximumUpgradeLevel,p,errors);
            if (card.Effects is null || card.Keywords is null || card.KeywordChanges is null || card.Tags is null) { errors.Add($"{p}: null collections."); continue; }
            var instanceIds = new HashSet<string>(StringComparer.Ordinal);
            var levels = new HashSet<int> { 0 };
            foreach (var effect in card.Effects)
            {
                if (effect is null) { errors.Add($"{p}: null effect."); continue; }
                if (string.IsNullOrWhiteSpace(effect.InstanceId) || !System.Text.RegularExpressions.Regex.IsMatch(effect.InstanceId,"^[A-Za-z][A-Za-z0-9_]*$") || !instanceIds.Add(effect.InstanceId)) errors.Add($"{p}: duplicate/empty effect instance id.");
                if (effect.FromLevel < 0 || effect.ThroughLevel < effect.FromLevel || card.MaximumUpgradeLevel is int cap && effect.FromLevel > cap)
                    errors.Add($"{p}: invalid effect upgrade interval.");
                levels.Add(effect.FromLevel);
                if (effect.ThroughLevel is int end && end < int.MaxValue) levels.Add(end + 1);
                var extensionAction=effect.Template?.StartsWith("Ext.",StringComparison.Ordinal)==true;
                if(extensionAction || effect.Extension!=null){
                    var required=effect.Extension;
                    if(required==null || string.IsNullOrWhiteSpace(required.Id) || string.IsNullOrWhiteSpace(required.Version) || required.ApiVersion<1 || required.Sha256==null || !System.Text.RegularExpressions.Regex.IsMatch(required.Sha256,@"\A[A-F0-9]{64}\z") || !extensionAction || !effect.Template!.StartsWith("Ext."+required.Id+".",StringComparison.Ordinal)){
                        errors.Add($"「{card.Name}」的扩展动作 {effect.Template} 缺少有效的依赖信息，请由工坊重新添加该动作。");continue;
                    }
                    _templates.TryGetValue(effect.Template!,out var installed);
                    if(installed?.Extension!=required){
                        if(!allowUnavailableExtensions)errors.Add(installed?.Extension is {} actual
                            ? $"扩展 {required.Id} 不匹配：方案需要 {required.Version} / API {required.ApiVersion} / {required.Sha256[..12]}，本机为 {actual.Version} / API {actual.ApiVersion} / {actual.Sha256[..12]}。请安装相同的扩展文件。"
                            : $"缺少扩展 {required.Id} {required.Version}（API {required.ApiVersion}），或该扩展未提供动作 {effect.Template}。请安装方案作者使用的扩展 Mod。");
                        continue;
                    }
                }
                if (effect.Template is null || !_templates.TryGetValue(effect.Template, out var spec)) { errors.Add($"{p}: unsupported template {effect.Template}."); continue; }
                if(spec.Extension!=effect.Extension){errors.Add($"{p}: 动作 {effect.Template} 的扩展依赖不一致。");continue;}
                if (spec.Timing != effect.Timing || !spec.Targets.Contains(effect.Target)) errors.Add($"{p}: unsupported timing or target.");
                if (effect.Numbers is null) { errors.Add($"{p}: null parameters."); continue; }
                foreach (var unknown in effect.Numbers.Keys.Except(spec.Parameters.Select(x => x.Name))) errors.Add($"{p}: unknown parameter {unknown}.");
                var location = $"「{card.Name}」第 {card.Effects.IndexOf(effect)+1} 个动作（{spec.Id}）";
                foreach (var param in spec.Parameters)
                    if (!effect.Numbers.TryGetValue(param.Name, out var number) || number is null) errors.Add($"{p}: missing parameter {param.Name}.");
                    else CheckNumber(number, param, effect.FromLevel, Min(effect.ThroughLevel, card.MaximumUpgradeLevel), location, errors);
            }
            foreach (var level in levels.Where(x => x >= 0 && (card.MaximumUpgradeLevel is null || x <= card.MaximumUpgradeLevel)))
            {
                var targets = card.Effects.Where(x => x is not null && x.Timing == EffectTiming.OnPlay && x.ActiveAt(level))
                    .Select(x => x.Target).Where(x => x is EffectTarget.SelectedEnemy or EffectTarget.SelectedAlly).Distinct();
                if (targets.Count() > 1) errors.Add($"{p}: conflicting manual targets at upgrade {level}.");
            }
            foreach (var tag in card.Tags) if (tag is not ("Wah" or "Cho" or "Ki" or "Shoot" or "Strike" or "Defend" or "Minion" or "OstyAttack" or "Shiv" or "Hang" or "Soul" or "SovereignBlade" or "Sadness")) errors.Add($"{p}: unknown tag {tag}.");
            foreach (var keyword in card.Keywords) if (!ValidKeyword(keyword)) errors.Add($"{p}: unknown keyword {keyword}.");
            foreach (var change in card.KeywordChanges)
                if (change is null || !ValidKeyword(change.Keyword) || change.FromLevel < 0 || card.MaximumUpgradeLevel is int max && change.FromLevel > max)
                    errors.Add($"{p}: invalid keyword change.");
        }
        return errors;
    }

    private static bool ValidKeyword(string k) => k is "Exhaust" or "Ethereal" or "Innate" or "Unplayable" or "Retain" or "Sly" or "Eternal";
    private static int? Min(int? a, int? b) => a is null ? b : b is null ? a : Math.Min(a.Value,b.Value);
    private static void CheckNumber(LevelNumber n, NumberParameter p, int start, int? end, string card, List<string> errors)
    {
        string field = p.Name switch { "amount"=>"数值", "hits"=>"次数", "count"=>"数量", "cost"=>"费用", "starCost"=>"星能费用", _=>p.Name };
        if (n.Minimum > n.Maximum) { errors.Add($"{card}的「{field}」下限 {n.Minimum} 高于上限 {n.Maximum}。"); return; }
        int first=Math.Max(0,start), last=Math.Max(0,end??int.MaxValue);
        if(first>last)return;
        bool Outside(int level)
        {
            try { var value=n.At(level);return value<p.Minimum || value>p.Maximum; }
            catch(OverflowException){ return true; }
        }
        if(Outside(first)||Outside(last)){
            int lo=first,hi=Outside(first)?first:last;
            // The clamped linear value is monotone after its first valid level.
            while(lo<hi){int mid=lo+(hi-lo)/2;if(Outside(mid))hi=mid;else lo=mid+1;}
            string actual;
            try{actual=n.At(lo).ToString();}catch(OverflowException){actual="超出可计算范围";}
            string suggestion=end is null && n.PerLevel!=0
                ? (n.PerLevel>0?$"可在此参数的「上限」填写 {p.Maximum}，或限制升级次数。":$"可在此参数的「下限」填写 {p.Minimum}，或限制升级次数。")
                :"请调整基值、每级变化或参数上下限。";
            errors.Add($"{card}的「{field}」在{(lo==0?"基础等级":$"升级到 +{lo} 时")}为 {actual}，允许 {p.Minimum}～{p.Maximum}（基值 {n.Base}，每级变化 {n.PerLevel}）。{suggestion}");
        }else if(p.Integer && new decimal?[]{n.Base,n.PerLevel,n.Minimum,n.Maximum}.Where(v=>v.HasValue).Any(v=>decimal.Truncate(v!.Value*p.DisplayScale)!=v.Value*p.DisplayScale)){
            errors.Add($"{card}的「{field}」必须为整数。请检查基值、每级变化和上下限。");
        }
    }
}


