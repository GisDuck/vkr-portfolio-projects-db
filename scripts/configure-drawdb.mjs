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
      setLayout((prev) => ({ ...prev, readOnly: true, allowViewChanges: true }));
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

// Permit view-only interaction without modifying the published database model.
replace("src/components/EditorCanvas/Canvas.jsx","    if (layout.readOnly) return;\n\n    if (linking) {","    if (layout.readOnly && !layout.allowViewChanges) return;\n\n    if (linking) {\n      if (layout.readOnly) return;");
replace("src/components/EditorCanvas/Canvas.jsx","    if (linking) handleLinking();","    if (linking && !layout.readOnly) handleLinking();");
replace("src/components/EditorCanvas/Table.jsx","    if (layout.readOnly) return;\n\n    const collapsed","    if (layout.readOnly && !layout.allowViewChanges) return;\n\n    const collapsed");
replace("src/components/EditorCanvas/Table.jsx","disabled={layout.readOnly}\n                      onClick={lockUnlockTable}","disabled={layout.readOnly && !layout.allowViewChanges}\n                      onClick={lockUnlockTable}");
replace("src/components/EditorCanvas/Table.jsx","disabled={layout.readOnly}\n                      aria-label={","disabled={layout.readOnly && !layout.allowViewChanges}\n                      aria-label={");
replace("src/components/EditorCanvas/Table.jsx","{!layout.readOnly && !tableData.locked && (","{(!layout.readOnly || layout.allowViewChanges) && !tableData.locked && (");
replace("src/components/EditorCanvas/Table.jsx","                if (!e.isPrimary) return;\n\n                handleGripField();","                if (!e.isPrimary || layout.readOnly) return;\n\n                handleGripField();");
replace("src/components/EditorHeader/ControlPanel.jsx","const autoArrangeTables = async (engineId) => {\n    if (layout.readOnly) return;","const autoArrangeTables = async (engineId) => {\n    if (layout.readOnly && !layout.allowViewChanges) return;");
replace("src/components/EditorHeader/ControlPanel.jsx","function: () => autoArrangeTables(engine.id),\n          disabled: layout.readOnly,","function: () => autoArrangeTables(engine.id),\n          disabled: layout.readOnly && !layout.allowViewChanges,");
replace("src/components/EditorHeader/ControlPanel.jsx","position={isRtl(i18n.language) ? \"bottomRight\" : \"bottomLeft\"}\n            disabled={layout.readOnly}\n            render={","position={isRtl(i18n.language) ? \"bottomRight\" : \"bottomLeft\"}\n            disabled={layout.readOnly && !layout.allowViewChanges}\n            render={");
replace("src/components/EditorHeader/ControlPanel.jsx","disabled={layout.readOnly}\n              title={t(\"auto_arrange\")}","disabled={layout.readOnly && !layout.allowViewChanges}\n              title={t(\"auto_arrange\")}");
replace("src/components/EditorHeader/ControlPanel.jsx","delete_diagram: {\n        warning:","delete_diagram: {\n        disabled: layout.readOnly,\n        warning:");
replace("src/context/DiagramContext.jsx","import { Action, DB, ObjectType, defaultBlue } from \"../data/constants\";","import { Action, DB, ObjectType, defaultBlue } from \"../data/constants\";\nimport { useMatch } from \"react-router-dom\";\nimport publishedSchema from \"../published-schema.json\";");
replace("src/context/DiagramContext.jsx","  const [tables, setTables] = useState([]);\n  const [relationships, setRelationships] = useState([]);","  const [tables, setTablesRaw] = useState([]);\n  const [relationships, setRelationshipsRaw] = useState([]);\n  const published = Boolean(useMatch(\"/\"));\n  // The published diagram's structural data is immutable. Only display properties can change.\n  const setTables = useCallback((next) => {\n    setTablesRaw((prev) => {\n      if (!published) return typeof next === \"function\" ? next(prev) : next;\n      const proposed = typeof next === \"function\" ? next(prev) : next;\n      const byId = new Map(proposed.map((table) => [table.id, table]));\n      const oldById = new Map(prev.map((table) => [table.id, table]));\n      return publishedSchema.tables.map((base) => {\n        const display = byId.get(base.id) ?? oldById.get(base.id) ?? base;\n        const table = { ...base };\n        for (const key of [\"x\", \"y\", \"width\", \"hidden\", \"collapsed\", \"locked\"]) {\n          if (display[key] !== undefined) table[key] = display[key];\n        }\n        return table;\n      });\n    });\n  }, [published]);\n  const setRelationships = useCallback((next) => {\n    if (published) {\n      setRelationshipsRaw(publishedSchema.relationships);\n    } else {\n      setRelationshipsRaw(next);\n    }\n  }, [published]);");
replace("src/context/DiagramContext.jsx","    [setDatabase, setSqlHeader],","    [setDatabase, setSqlHeader, setTables, setRelationships],");
