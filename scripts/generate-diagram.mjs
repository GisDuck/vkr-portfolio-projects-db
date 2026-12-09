import {readFileSync,writeFileSync} from "node:fs";
function convert(src){
const tables=[];const relations=[];let table=null,section="",checks=[];
const positions={users:[0,1],oauth_identity:[0,0],user_role:[0,2],consent_record:[0,3],category:[2,0],university:[1,0],supervisor:[3,0],tag:[4,0],project:[2,1],project_participant:[1,1],asset:[3,1],project_content_block:[3,2],project_tag:[4,1],favorite_project:[1,2],profile_section:[1,3],profile_section_project:[2,3]};
const colors=["#175e7a","#175e7a","#38795b","#8c5d34","#7662a0"];
for(const raw of src.split(/\r?\n/)){const l=raw.trim();if(!l)continue;let m;
if(m=l.match(/^Table "([^"]+)" \{$/)){const name=m[1],p=positions[name];if(!p)throw Error("Missing position "+name);table={id:name,name,x:40+p[0]*360,y:40+p[1]*680,width:280,fields:[],indices:[],uniqueConstraints:[],comment:"",color:colors[p[0]],locked:false,collapsed:false};tables.push(table);section="";continue}
if(table){
if(l==="Indexes {"||l==="Checks {"){section=l.split(" ")[0];checks=[];continue}
if(l==="}"){if(section==="Checks"){const exp=checks.join("\n").match(/`([\s\S]*?)`/g)||[];table.comment=exp.map(x=>"CHECK ("+x.slice(1,-1)+")").join("\n");}if(section){section="";continue}table=null;continue}
if(section==="Checks"){checks.push(l);continue}
if(section==="Indexes"){m=l.match(/^\(([^)]+)\)(?: \[(.*)\])?$/);if(!m)throw Error(l);const fields=m[1].split(",").map(s=>s.trim()),a=m[2]||"";if(a==="pk"){for(const f of fields){const field=table.fields.find(x=>x.name===f);if(!field)throw Error(f);field.primary=true;field.notNull=true}}else{const name=a.match(/name: "([^"]+)"/)?.[1]||"idx_"+table.name+"_"+fields.join("_");if(/\bunique\b/.test(a))table.uniqueConstraints.push({id:table.uniqueConstraints.length,name,fields});else table.indices.push({id:table.indices.length,name,fields,unique:false})}continue}
m=l.match(/^"([^"]+)" ([A-Z]+)(?:\((\d+)\))?(?: \[(.*)\])?$/);if(!m)throw Error("Unknown field "+l);const [,name,type,size,attributes=""]=m;const check=attributes.match(/check: `([^`]+)`/)?.[1]||"";const def=attributes.match(/default: (`[^`]+`|'[^']*'|[^,\]]+)/)?.[1]||"";const pk=/(?:^|, )pk(?:,|$)/.test(attributes);table.fields.push({id:table.name+"."+name,name,type,...(size?{size:Number(size)}:{}),default:def.startsWith("`")?def.slice(1,-1):def.startsWith("'")?def.slice(1,-1):def,check,primary:pk,unique:/(?:^|, )unique(?:,|$)/.test(attributes),notNull:pk||attributes.includes("not null"),increment:attributes.includes("increment")&&!type.endsWith("SERIAL"),comment:check?"CHECK ("+check+")":""});continue}
m=l.match(/^Ref(?: "([^"]+)")?:"([^"]+)"\."([^"]+)" [<?]+ "([^"]+)"\."([^"]+)" \[delete: ([^\]]+)\]$/);if(!m)throw Error("Unknown reference "+l);const [,name,parent,parentField,child,childField,del]=m;const start=child+"."+childField,end=parent+"."+parentField;relations.push({id:"fk_"+child+"_"+childField,name:name||"fk_"+child+"_"+childField,startTableId:child,startFieldId:start,endTableId:parent,endFieldId:end,fields:[{startFieldId:start,endFieldId:end}],cardinality:"many_to_one",updateConstraint:"No action",deleteConstraint:del[0].toUpperCase()+del.slice(1)});
}
if(table||tables.length!==16||relations.length!==24)throw Error("Unexpected schema counts "+tables.length+" "+relations.length);
for(const r of relations){for(const [t,f] of [[r.startTableId,r.startFieldId],[r.endTableId,r.endFieldId]])if(!tables.find(x=>x.id===t)?.fields.some(x=>x.id===f))throw Error("Broken FK "+f)}
return {title:"Portfolio Projects — PostgreSQL",database:"postgresql",tables,relationships:relations,notes:[],subjectAreas:[],types:[],enums:[],views:[],sqlHeader:"",transform:{pan:{x:20,y:20},zoom:0.5}};
}
const diagram=convert(readFileSync("schema.dbml","utf8"));
writeFileSync("schema.drawdb.json",JSON.stringify(diagram,null,2)+"\n");
console.log(diagram.tables.length+" tables, "+diagram.relationships.length+" foreign keys");
