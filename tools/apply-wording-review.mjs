// Development-only importer. The game ships generated templates, never review instructions.
import fs from 'node:fs';
import path from 'node:path';
import {fileURLToPath} from 'node:url';
const root=path.resolve(path.dirname(fileURLToPath(import.meta.url)),'..');
const targets={'自身':'Self','指定敌人':'SelectedEnemy','所有敌人':'AllEnemies','随机敌人':'RandomEnemy','指定队友':'SelectedAlly','所有玩家':'AllAllies'};
const rows=fs.readFileSync(path.join(root,'动作效果名称与显示文案审核表.md'),'utf8').split(/\r?\n/).filter(l=>l.startsWith('| ')).map(l=>l.split('|').slice(1,-1).map(s=>s.trim())).filter(p=>p.length===7&&targets[p[1]]&&p[6]);
const names={},entries=[],manual=new Map();
const set=(id,text)=>manual.set(id,text);
// Explicit parameter bindings for repeated sample numbers, hidden modes and Chinese counts.
set('ApplyEnnui','在你的回合开始时，在你的手牌中加入{sadness}张悲伤并额外抽{amount}张牌。');
set('BlockPerMelody','获得{amount}点格挡。\n你每有一种旋律，额外获得{perMelody}点格挡。');
set('DamagePerGeneratedSadness','造成{amount}点伤害。\n你每在这场战斗中生成过一张悲伤，造成的伤害就增加{perCard}。');
set('ApplyLegacyMythicForm','在你的回合开始时，将{amount:one}张随机塔罗牌加入你的手牌。');
set('ApplySelf.MythicFormPower','在你的回合开始时，将{amount:one}张随机塔罗牌加入你的手牌。');
set('ApplySelf.HoningPower','箭矢造成{amount:percentDamage}。');
set('ApplySelf.LegacyQuietus','本回合，你的下一次射击造成{amount:two}倍伤害，但箭矢会被摧毁。');
set('ApplySelf.QuietusPower','本回合，你的下一次射击造成{amount:two}倍伤害。');
set('ApplySelf.LegacyTune','在你的回合结束时，如果你拥有叽 旋律，则你下{amount:one}张打出的牌⚡耗能为0。');
set('ApplySelf.TunePower','每当你获得叽 旋律时，升级你手牌中的随机{amount:one}张牌。');
set('DamageMultiplyIfImpaled','造成{amount}点伤害。\n对处于扎穿状态的敌人造成{multiplier:double}伤害。');
set('DamagePerMelodyHits','造成{amount}点伤害{hits:repeat}。\n你每拥有一种旋律，就额外命中{perMelody:one}次。');
set('DrawPerMelody','{amount:baseDraw}抽你的旋律种类数{perMelody:times}张牌。');
set('EvokeFront','激发你最右侧的充能球{count:two}次。');
set('ExhaustShotsCreateTheShot','消耗你的所有发射牌，生成全力射击{upgrade:upgrade}。');
for(const id of ['GenerateFreeFoolShoot','GenerateFreeShoot'])set(id,'在你的手牌中加入{count:one}张随机的发射牌，{count:these}在本回合可以免费打出。');
set('History101.SwordSageHits','君王之剑现在会额外命中{amount:one}次。');
set('History109.ChoosePower','从{count}张{upgradeMode:upgraded}能力牌中选择1张加入你的手牌。这张牌在本回合可以免费打出。');
set('History113.SootDiscard','在你的弃牌堆中加入{count:one}张煤灰。');
set('Legacy099.BeaconOfHope','每当你在你的回合获得格挡时，其他玩家获得相应一半的格挡。{amount:stacks}');
set('Legacy099.Begone','选择你手牌中的{count:one}张牌，将其变化为仆从俯冲{upgradeMode:upgrade}。');
set('Legacy099.Charge','选择你抽牌堆中的{count}张牌，将其变化为仆从打击{upgradeMode:upgrade}。');
for(const id of ['Legacy099.Discovery','Legacy099.DiscoveryOnce'])set(id,'从{count}张随机牌中选择1张加入你的手牌。这张牌在本回合的耗能为0⚡。');
for(const id of ['Legacy099.DrumOfBattle','Legacy099.ExhaustDrawTop'])set(id,(id.endsWith('DrumOfBattle')?'在你的回合开始时，':'')+'消耗你的抽牌堆顶部的{count:topCards}。');
set('Legacy099.EarlyMayhem','在你的回合开始时，打出你抽牌堆顶部的{amount:topCards}。');
set('Legacy099.EvokeAll','激发所有充能球{count:repeat}。');
set('Legacy099.Sacrifice','如果奥斯提存活，则他死去，然后你获得等量于其{multiplier:double}最大生命值的格挡。');
set('Legacy099.Seance','将你抽牌堆中的{count:one}张牌变化为灵魂{upgradeMode:upgrade}。');
set('Legacy099.SingleTargetTagTeam','其他玩家的下一张攻击牌将在该名敌人身上额外生效{amount:one}次。');
set('Legacy099.SoulToDraw','将{count:one}张灵魂{upgradeMode:upgrade}放入你的抽牌堆中。');
set('Legacy099.Stoke','消耗所有手牌。\n然后抽相同数量{count:times}张牌。');
set('Legacy099.SwordSage','君王之剑的耗能加{amount}。君王之剑现在会额外命中{amount:one}次。');
set('Legacy099.Tank','承受{multiplier:double}来自敌人的伤害。\n敌人的伤害对盟友减半。');
set('Legacy099.TeamFlanking','一名敌人在本回合受到的来自其他玩家的伤害{amount:flip}。');
set('Legacy099.TeamTracking','对虚弱状态的敌人，造成的攻击伤害{amount:percentFlip}。');
set('Legacy099.TeamTrashToTreasure','每当你生成状态牌的时候，随机生成{amount:one}个充能球。');
set('RetainHandAfterWahOrCho','如果你拥有哇 旋律或啾 旋律，则{amount:turns}保留你的手牌。');
set('Role.Amnesia.0','本回合，少抽{AmnesiaPower:twice}张牌并失去{AmnesiaPower}点能量。');
set('Role.Claw.0','造成{Damage}点伤害。\n本场战斗中，你所有牌上的爪击动作伤害增加{Increase}点。');
set('Role.CompileDriver.1','你每有一种不同的充能球，就抽{CalculationExtra:one}张牌。{CalculationBase:extraDraw}');
set('Role.Normality.0','你在本回合不能打出超过{CalculationBase}张牌。');
set('Role.Radiate.0','你在本回合每获得一点★，此牌就对所有敌人造成{Damage}点伤害{CalculationExtra:one}次。{CalculationBase:extraHits}');
set('Role.HelixDrill.0','在本回合中，这张牌以外使用的每个⚡，都会使此牌造成{Damage}点伤害{CalculationExtra:one}次。{CalculationBase:extraHits}');
set('Role.Jackpot.1','将{Cards}张随机{upgradeMode:upgraded}0⚡的牌加入你的手牌。');
set('Role.RocketPunch.0','造成{Damage}点伤害。\n抽{Cards}张牌。\n每当你生成状态牌时，此牌的耗能将在下一次打出前减少1⚡。');
set('ShootArrow','发射一支箭矢造成{amount}点伤害{hits:repeat}。');
set('ShootPerFlorescenceExhaust','发射一支箭矢造成{amount:baseDamage}{perCard}×被怒放消耗的牌数点伤害。');
set('ShootPerMelody','发射一支箭矢造成{amount}点伤害{hits:repeat}。\n你每拥有一种旋律，就额外命中{perMelody:one}次。');
set('TopDeckFromDiscard','将你弃牌堆中的{count:one}张牌放到你的抽牌堆顶。');
set('TransformHandToTheShot','选择你手牌中的{count:one}张牌，将其变化为全力射击{upgrade:upgrade}。');
set('TransformSadnessToSelf','将你手牌中的{count:one}张随机悲伤变化为这张牌。');
// Single-amount powers: only the granted amount is variable, not trigger thresholds.
const powerRules={
 BlackHole:'每当你花费或获得★时，对所有敌人造成{amount}点伤害。',
 Aggression:'在你的回合开始时，将你弃牌堆的{amount:one}张随机攻击牌放入你的手牌并将其升级。',
 Blur:'你的{amount:nextTurns}开始时格挡不会消失。',
 Burst:'在这个回合，你打出的下{amount:one}张技能牌会被额外打出一次。',
 Calamity:'每当你打出一张攻击牌时，将{amount:one}张随机攻击牌添加到你的手牌。',
 ConsumingShadow:'在你的回合结束时，激发你最左侧的充能球{amount:repeat}。',
 CreativeAi:'在你的回合开始时，将{amount:one}张随机能力牌加入你的手牌。',
 EchoForm:'你每回合打出的{amount:firstCards}牌会被打出两次。',
 Feral:'你每回合打出的{amount:firstCards}耗能为0⚡的攻击牌，会放回你的手牌。',
 ForbiddenGrimoire:'在战斗结束时，你可以从你的牌组中选{amount:one}张牌移除。',
 FreeAttack:'你打出的下{amount:one}张攻击牌耗能变为0⚡。',
 FreePower:'你打出的下{amount:one}张能力牌耗能变为0⚡。',
 FreeSkill:'你的下{amount:one}张技能牌耗能变为0⚡。',
 HelloWorld:'在你的回合开始时，将{amount:one}张随机普通牌加入你的手牌。',
 Juggling:'将你在每回合打出的第三张攻击牌的{amount:copies}加入你的手牌。',
 Loop:'在你的回合开始时，触发你最右侧的一个充能球的被动能力{amount:repeat}。',
 NecroMastery:'每当奥斯提失去生命值时，所有敌人失去{amount:equal}生命值。',
 Nostalgia:'每回合{amount:firstPlays}打出攻击或技能牌时，将其置于你的抽牌堆顶端。',
 Rebound:'将你在本回合打出的下{amount:one}张牌放置到你的抽牌堆顶部。',
 Reflect:'{amount:turns}将你格挡掉的攻击伤害反弹给攻击者。',
 RetainHand:'{amount:turns}保留你的手牌。',
 RollingBoulder:'在你的回合开始时，对所有敌人造成{amount}点伤害，然后将该伤害增加5点。',
 Shadowmeld:'本回合你获得的格挡值翻倍{amount:repeat}。',
 ShadowStep:'在下个回合，你所有的攻击伤害翻倍{amount:repeat}。',
 SignalBoost:'你的下{amount:one}张能力牌会额外打出一次。',
 Soulbound:'选择一名盟友。\n每当你生成一张灵魂时，将{amount:one}张灵魂添加到其抽牌堆。',
 Stratagem:'每当你的抽牌堆打乱洗牌时，选择{amount:one}张牌放入你的手牌。',
 TagTeam:'其他玩家的下一张攻击牌将在该名敌人身上额外生效{amount:one}次。',
 TrashToTreasure:'每当你生成状态牌的时候，随机生成{amount:one}个充能球。',
 Tyranny:'在你的回合开始时，抽{amount:one}张牌，并从你的手牌中消耗1张牌。',
 Underworld:'每当其他玩家在本回合造成攻击伤害时，给予敌人{amount:same}的灾厄。',
 Unmovable:'翻倍你每回合{amount:firstTimes}从卡牌中获得的格挡。',
 Veilpiercer:'你打出的下{amount:one}张虚无牌耗能变为0⚡。'
};
const errors=[];
for(const p of rows){
 const [id,target,,face,,sample,note]=p;
 const parameters=Object.fromEntries([...sample.matchAll(/([A-Za-z][A-Za-z0-9_]*)=(-?\d+(?:\.\d+)?)/g)].map(m=>[m[1],Number(m[2])]));
 const name=note.match(/效果名改为：(.+?)(?:；|$)/)?.[1]?.replace(/（避免.*$/,'');
 if(name)names[id]=name;
 // Its historical and current versions use different base hit counts and share a runtime formatter.
 if(id==='Role.MyShinies.0')continue;
 let body=note.match(/(?:卡面改为|卡面后半句同步与原版一致)：([\s\S]*)/)?.[1]?.replace(/。（[\s\S]*$/,'。').replaceAll('<br>','\n');
 if(!body){if(!name&&!id.endsWith('ScienceRider')&&id!=='Role.MadScience.1')errors.push(id+': unparsed note');continue;}
 // The original review described the 0.114 debuff. The installed 0.115 power expires after one shot.
 if(id==='Apply.DislikeYouPower')body=body.replace('在本回合从射击中','从下一次射击中');
 // Only used by the Chinese editor. The actual card reads COMPOST.description from the game.
 if(id==='ApplySelf.CompostPower')body=body.replace('有敌人死亡','有生物死亡');
 let text=manual.get(id);
 if(id.startsWith('RolePower.')&&powerRules[id.slice(10,-5)]){
   const prefix=body.match(/^使.+?获得以下效果：/)?.[0]??'';
   text=prefix+powerRules[id.slice(10,-5)];
 }
 if(!text){
   text=body;
   // Bind resource gains before resolving numeric examples.
   const energy=id==='DamageImpaledGainEnergy'?'energy':Object.hasOwn(parameters,'Energy')?'Energy':'amount';
   const stars=Object.hasOwn(parameters,'Stars')?'Stars':'amount';
   text=text.replace(/获得⚡+/g,m=>Object.hasOwn(parameters,energy)?'获得{'+energy+'}点能量':m);
   text=text.replace(/获得★+/g,m=>Object.hasOwn(parameters,stars)?'获得{'+stars+'}点星能':m);
   text=text.replace(/-?\d+(?:\.\d+)?/g,(value,offset,whole)=>{
     if(whole.lastIndexOf('{',offset)>whole.lastIndexOf('}',offset))return value;
     const keys=Object.keys(parameters).filter(k=>parameters[k]===Number(value)&&!['upgrade','upgradeMode','legacy099','CalculationExtra'].includes(k));
     if(keys.length===1)return '{'+keys[0]+'}';
     if(keys.length>1)errors.push(id+': ambiguous '+value+' => '+keys.join(','));
     return value;
   });
 }
 if(id==='RolePower.FlankingPower')text=text.replace(/翻倍|变为\{amount\}倍/g,'{amount:flip}');
 if(id==='RolePower.KnockdownPower')text=text.replace(/变为两倍|变为\{amount\}倍/g,'变为{amount:two}倍');
 // Remaining symbols are semantic/fixed icons (cost 0, energy thresholds, etc.).
 text=text.replaceAll('⚡','{energyIcon}').replaceAll('★','{starIcon}');
 const used=new Set([...text.matchAll(/\{([A-Za-z][A-Za-z0-9_]*)(?::[^}]+)?\}/g)].map(m=>m[1]));
 const hidden=Object.fromEntries(Object.entries(parameters).filter(([k])=>!used.has(k)));
 if(id==='Role.CompileDriver.1')delete hidden.Damage;
 if(id==='Role.Normality.0')delete hidden.CalculationExtra;
 if(id==='History113.ScalingDagger'){delete hidden.perUpgrade;delete hidden.acceleration;}
 entries.push({id,target:targets[target],text,hidden,parameters,expected:body});
}
if(errors.length){console.log(errors.join('\n'));process.exitCode=1;}
const q=JSON.stringify;
const generated='// Generated from 动作效果名称与显示文案审核表.md by tools/apply-wording-review.mjs.\nnamespace BetterCards.Modular;\ninternal static partial class ApprovedModuleText {\n'+
'internal static readonly Dictionary<string,string> Names=new(){\n'+Object.entries(names).map(([id,name])=>'['+q(id)+']='+q(name)+',').join('\n')+'\n};\n'+
'internal static readonly Dictionary<string,Entry> Entries=new(){\n'+entries.map(e=>'['+q(e.id+'|'+e.target)+']=new('+q(e.text)+',new(){'+Object.entries(e.hidden).map(([k,v])=>'['+q(k)+']='+v+'m').join(',')+'}),').join('\n')+'\n};\n}\n';
fs.writeFileSync(path.join(root,'src/BetterCards/Modular/ApprovedModuleText.g.cs'),generated);
fs.mkdirSync(path.join(root,'reference/checks'),{recursive:true});
fs.writeFileSync(path.join(root,'reference/checks/approved-wording.json'),JSON.stringify(entries,null,2));
console.log(`${rows.length} annotations; ${entries.length} text templates; ${Object.keys(names).length} titles.`);
