import {readFileSync,writeFileSync,copyFileSync} from "node:fs";
const root=process.argv[2] || "drawdb";
function replace(path,from,to){const file=root+"/"+path;const s=readFileSync(file,"utf8");if(!s.includes(from))throw Error("Upstream patch failed: "+path+" "+from);writeFileSync(file,s.replace(from,to));}
copyFileSync("schema.drawdb.json",root+"/src/published-schema.json");
copyFileSync("schema.drawdb.json",root+"/public/schema.drawdb.json");
copyFileSync("schema.dbml",root+"/public/schema.dbml");
replace("src/App.jsx","BrowserRouter","HashRouter");
replace("src/App.jsx","<BrowserRouter>","<HashRouter>");
replace("src/App.jsx","</BrowserRouter>","</HashRouter>");
replace("src/App.jsx",'<Route path="/" element={<LandingPage />} />','<Route path="/" element={<Editor />} />');
replace("src/components/Workspace.jsx",'import ControlPanel from "./EditorHeader/ControlPanel";','import ControlPanel from "./EditorHeader/ControlPanel";\nimport publishedSchema from "../published-schema.json";');
replace("src/components/Workspace.jsx",'const isTemplate = useMatch("/editor/templates/:id");','const isTemplate = useMatch("/editor/templates/:id");\n  const isPublishedSchema = useMatch("/");');
replace("src/components/Workspace.jsx",'    const shareId = searchParams.get("shareId");',`    if (isPublishedSchema) {
      setDiagramSource(null);
      setShowSelectDbModal(false);
      setLayout((prev) => ({ ...prev, readOnly: true }));
      applyDiagramState({
        ...publishedSchema,
        name: publishedSchema.title,
        gistId: "",
        references: publishedSchema.relationships,
        areas: publishedSchema.subjectAreas,
        pan: { x: 20, y: 20 },
        zoom: Math.min(0.8, Math.max(0.15, (window.innerWidth - 400) / 1850), Math.max(0.15, (window.innerHeight - 110) / 2400)),
      });
      setUndoStack([]);
      setRedoStack([]);
      setSaveState(State.NONE);
      return;
    }

    const shareId = searchParams.get("shareId");`);
replace("src/components/Workspace.jsx",'    isTemplate,\n    loadedDiagramId,\n    cloudOnly,','    isTemplate,\n    isPublishedSchema,\n    loadedDiagramId,\n    cloudOnly,');
replace("index.html",'<script src="/config.js"></script>','<script src="./config.js"></script>');
