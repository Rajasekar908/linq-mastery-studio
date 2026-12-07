let editor = null;
let currentTopic = null;
let allTopics = [];
let revealedHintIndex = 0;
let seedDataCache = null;
let serverProgress = {
    completedTopicIds: [],
    lastVisitedTopicId: null,
    solutions: {}
};
let storageMode = "browser"; // "browser" (per-user localStorage) or "disk" (local user_progress.json)
let currentLang = localStorage.getItem("linq_mastery_lang") || "en"; // "en" or "thanglish"
let autoSaveTimer = null;
let isPopulatingEditor = false;

// -------------------------------------------------------------------------------------------------
// Progress Tracking (Per-user localStorage + optional local disk sync + Export/Import)
// -------------------------------------------------------------------------------------------------
function loadLocalProgress() {
    const progress = {
        completedTopicIds: [],
        lastVisitedTopicId: null,
        solutions: {}
    };

    try {
        const completed = JSON.parse(localStorage.getItem("linq_mastery_progress") || "[]");
        if (Array.isArray(completed)) progress.completedTopicIds = completed;
        progress.lastVisitedTopicId = localStorage.getItem("linq_mastery_last_topic") || null;

        for (let i = 0; i < localStorage.length; i++) {
            const key = localStorage.key(i);
            if (key && key.startsWith("linq_mastery_code_")) {
                const topicId = key.substring("linq_mastery_code_".length);
                progress.solutions[topicId] = localStorage.getItem(key) || "";
            }
        }
    } catch (err) {
        console.warn("Could not read localStorage progress:", err);
    }

    return progress;
}

function saveProgressToLocalStorage() {
    try {
        localStorage.setItem("linq_mastery_progress", JSON.stringify(serverProgress.completedTopicIds || []));
        if (serverProgress.lastVisitedTopicId) {
            localStorage.setItem("linq_mastery_last_topic", serverProgress.lastVisitedTopicId);
        }
        if (serverProgress.solutions) {
            for (const [topicId, code] of Object.entries(serverProgress.solutions)) {
                localStorage.setItem("linq_mastery_code_" + topicId, code);
            }
        }
    } catch (err) {
        console.warn("Could not write to localStorage:", err);
    }
}

function updateSaveIndicator(state, customText) {
    const diskPill = document.getElementById("diskSaveIndicator");
    const diskText = document.getElementById("diskSaveText");
    if (!diskPill || !diskText) return;

    if (state === "saving") {
        diskPill.className = "disk-pill saving";
        diskText.textContent = customText || (storageMode === "disk" ? "Saving to disk..." : "Saving locally...");
    } else if (state === "saved") {
        diskPill.className = "disk-pill saved";
        diskText.textContent = customText || (storageMode === "disk" ? "Saved to disk" : "Saved in browser");
    } else {
        diskPill.className = "disk-pill";
        diskText.textContent = customText || "Saved locally";
    }
}

async function loadServerProgress() {
    // Always load browser localStorage first
    serverProgress = loadLocalProgress();

    try {
        const cfgRes = await fetch("/api/config");
        if (cfgRes.ok) {
            const cfg = await cfgRes.json();
            storageMode = cfg.storageMode || "browser";
        }
    } catch {
        storageMode = "browser";
    }

    if (storageMode === "disk") {
        try {
            const res = await fetch("/api/progress");
            if (res.ok) {
                const diskData = await res.json();
                if (diskData && Array.isArray(diskData.completedTopicIds)) {
                    serverProgress = diskData;
                    if (!serverProgress.solutions) serverProgress.solutions = {};
                    saveProgressToLocalStorage();
                }
            }
        } catch (err) {
            console.warn("Failed to load progress from server disk, using localStorage:", err);
        }
    }

    updateSaveIndicator("saved");
}

function getCompletedTopics() {
    return serverProgress.completedTopicIds || [];
}

function markTopicCompleted(topicId) {
    if (!serverProgress.completedTopicIds.includes(topicId)) {
        serverProgress.completedTopicIds.push(topicId);
        saveProgressToLocalStorage();
        updateProgressDisplay();
        updateTopicDropdown();
    }
    updateCompleteButton();
}

function updateCompleteButton() {
    const btn = document.getElementById("btnToggleComplete");
    if (!btn || !currentTopic) return;
    const isDone = getCompletedTopics().includes(currentTopic.id);
    btn.classList.toggle("completed", isDone);
    btn.textContent = isDone ? "✓ Completed" : "○ Mark Complete";
}

async function toggleTopicCompleted() {
    if (!currentTopic) return;
    const topicId = currentTopic.id;
    const isCurrentlyDone = getCompletedTopics().includes(topicId);
    const nextDone = !isCurrentlyDone;

    if (nextDone) {
        if (!serverProgress.completedTopicIds.includes(topicId)) {
            serverProgress.completedTopicIds.push(topicId);
        }
    } else {
        serverProgress.completedTopicIds = serverProgress.completedTopicIds.filter(id => id !== topicId);
    }

    saveProgressToLocalStorage();
    updateProgressDisplay();
    updateTopicDropdown();
    updateCompleteButton();

    if (storageMode === "disk") {
        try {
            await fetch("/api/progress/toggle", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({ topicId, completed: nextDone })
            });
            updateSaveIndicator("saved", "Saved to disk");
        } catch (err) {
            console.warn("Failed to sync completion toggle to disk:", err);
        }
    }
}

function getSavedUserCode(topicId) {
    if (serverProgress.solutions && serverProgress.solutions[topicId]) {
        return serverProgress.solutions[topicId];
    }
    return localStorage.getItem("linq_mastery_code_" + topicId);
}

function triggerAutoSave(topicId, code) {
    if (!serverProgress.solutions) serverProgress.solutions = {};
    serverProgress.solutions[topicId] = code;
    serverProgress.lastVisitedTopicId = topicId;

    saveProgressToLocalStorage();

    if (storageMode !== "disk") {
        updateSaveIndicator("saved", "Saved in browser");
        return;
    }

    updateSaveIndicator("saving", "Saving to disk...");

    clearTimeout(autoSaveTimer);
    autoSaveTimer = setTimeout(async () => {
        try {
            await fetch("/api/progress/save", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({ topicId, code })
            });
            updateSaveIndicator("saved", "Saved to disk");
        } catch (err) {
            console.error("Auto-save to disk failed:", err);
            updateSaveIndicator("offline", "Saved in browser");
        }
    }, 800);
}

function exportProgressFile() {
    const payload = {
        app: "LinqMastery",
        version: 1,
        exportedAt: new Date().toISOString(),
        completedTopicIds: serverProgress.completedTopicIds || [],
        lastVisitedTopicId: serverProgress.lastVisitedTopicId || (currentTopic ? currentTopic.id : null),
        solutions: serverProgress.solutions || {}
    };

    const blob = new Blob([JSON.stringify(payload, null, 2)], { type: "application/json" });
    const url = URL.createObjectURL(blob);
    const a = document.createElement("a");
    a.href = url;
    a.download = "linq-mastery-progress.json";
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
    URL.revokeObjectURL(url);
}

async function importProgressFile(file) {
    if (!file) return;
    try {
        const text = await file.text();
        const parsed = JSON.parse(text);

        if (!parsed || typeof parsed !== "object" || !Array.isArray(parsed.completedTopicIds)) {
            alert("Invalid progress backup file.");
            return;
        }

        serverProgress = {
            completedTopicIds: parsed.completedTopicIds,
            lastVisitedTopicId: parsed.lastVisitedTopicId || null,
            solutions: parsed.solutions && typeof parsed.solutions === "object" ? parsed.solutions : {}
        };

        saveProgressToLocalStorage();
        updateProgressDisplay();
        updateTopicDropdown();

        if (storageMode === "disk") {
            for (const [topicId, code] of Object.entries(serverProgress.solutions)) {
                await fetch("/api/progress/save", {
                    method: "POST",
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify({ topicId, code })
                });
            }
        }

        const targetId = serverProgress.lastVisitedTopicId || (currentTopic && currentTopic.id);
        if (targetId) {
            await selectTopic(targetId);
        } else if (currentTopic && editor) {
            populateEditorWithTopic(currentTopic);
        }

        updateSaveIndicator("saved", "Backup imported!");
        alert(`Restored ${serverProgress.completedTopicIds.length} completed topic(s) and saved solutions!`);
    } catch (err) {
        alert("Failed to import progress file: " + err.message);
    }
}

// -------------------------------------------------------------------------------------------------
// Initialize Application
// -------------------------------------------------------------------------------------------------
document.addEventListener("DOMContentLoaded", async () => {
    initTheme();
    initLanguage();
    initResizer();
    initTabs();
    initMonaco();
    await loadServerProgress();
    await loadTopics();
    loadModelsAndData();
    setupEventListeners();
});

// -------------------------------------------------------------------------------------------------
// Monaco Editor Setup (100% offline local bundle)
// -------------------------------------------------------------------------------------------------
function initMonaco() {
    require.config({ paths: { vs: 'vendor/monaco-editor/min/vs' } });
    require(['vs/editor/editor.main'], function () {
        const isDark = document.documentElement.getAttribute("data-theme") === "dark";

        editor = monaco.editor.create(document.getElementById('monacoEditorContainer'), {
            value: "// Loading topic...",
            language: 'csharp',
            theme: isDark ? 'vs-dark' : 'vs',
            automaticLayout: true,
            fontSize: 13,
            fontFamily: "'Fira Code', Consolas, 'Courier New', monospace",
            minimap: { enabled: false },
            scrollBeyondLastLine: false,
            roundedSelection: true,
            renderLineHighlight: "all",
            lineNumbersMinChars: 3,
            tabSize: 4,
            insertSpaces: true
        });

        // Add keyboard shortcut: Ctrl+Enter (or Cmd+Enter) to Run
        editor.addCommand(monaco.KeyMod.CtrlCmd | monaco.KeyCode.Enter, function () {
            runCode();
        });

        // Auto-save on typing (debounced)
        editor.onDidChangeModelContent(() => {
            if (!isPopulatingEditor && currentTopic) {
                const val = editor.getValue();
                triggerAutoSave(currentTopic.id, val);
            }
        });

        // If a topic is already loaded, populate it
        if (currentTopic) {
            populateEditorWithTopic(currentTopic);
        }
    });
}

// -------------------------------------------------------------------------------------------------
// Topic Loading & Navigation
// -------------------------------------------------------------------------------------------------
async function loadTopics() {
    try {
        const res = await fetch("/api/topics");
        allTopics = await res.json();
        updateTopicDropdown();
        updateProgressDisplay();

        // Load last visited topic from disk, or first topic
        const initialTopicId = serverProgress.lastVisitedTopicId 
            || localStorage.getItem("linq_mastery_last_topic") 
            || (allTopics[0] && allTopics[0].id);

        if (initialTopicId) {
            await selectTopic(initialTopicId);
        }
    } catch (err) {
        console.error("Failed to load topics:", err);
    }
}

function updateTopicDropdown() {
    const dropdown = document.getElementById("topicDropdown");
    dropdown.innerHTML = "";

    const completed = getCompletedTopics();

    // Group by category
    const categories = {};
    allTopics.forEach(t => {
        if (!categories[t.category]) categories[t.category] = [];
        categories[t.category].push(t);
    });

    for (const [catName, topics] of Object.entries(categories)) {
        const optgroup = document.createElement("optgroup");
        optgroup.label = catName;

        topics.forEach(t => {
            const opt = document.createElement("option");
            opt.value = t.id;
            const isDone = completed.includes(t.id);
            opt.textContent = `${isDone ? "✓ " : ""}${t.title}`;
            optgroup.appendChild(opt);
        });

        dropdown.appendChild(optgroup);
    }

    if (currentTopic) {
        dropdown.value = currentTopic.id;
    }
}

function updateProgressDisplay() {
    const completed = getCompletedTopics();
    const count = completed.length;
    const total = allTopics.length;
    document.getElementById("progressText").textContent = `${count} / ${total} Completed`;
}

async function selectTopic(topicId) {
    try {
        const res = await fetch(`/api/topics/${topicId}`);
        if (!res.ok) throw new Error("Topic not found");
        currentTopic = await res.json();

        serverProgress.lastVisitedTopicId = currentTopic.id;
        saveProgressToLocalStorage();
        document.getElementById("topicDropdown").value = currentTopic.id;

        // Render topic details
        document.getElementById("topicCategory").textContent = currentTopic.category;
        document.getElementById("topicDifficulty").textContent = currentTopic.difficulty;
        document.getElementById("topicTitle").textContent = currentTopic.title;
        document.getElementById("topicParameters").textContent = currentTopic.availableDataDescription || "";

        // Reset hints
        revealedHintIndex = 0;
        renderTopicLanguageContent();
        updateCompleteButton();

        // Populate editor
        if (editor) {
            populateEditorWithTopic(currentTopic);
        }

        // Reset results UI
        resetResultsUI();
    } catch (err) {
        console.error("Failed to fetch topic:", err);
    }
}

function populateEditorWithTopic(topic) {
    const saved = getSavedUserCode(topic.id);
    const code = saved || topic.starterCode;
    isPopulatingEditor = true;
    try {
        editor.setValue(code);
    } finally {
        isPopulatingEditor = false;
    }
}

// -------------------------------------------------------------------------------------------------
// Code Execution & Evaluation
// -------------------------------------------------------------------------------------------------
async function runCode() {
    if (!editor || !currentTopic) return;

    const userCode = editor.getValue();
    triggerAutoSave(currentTopic.id, userCode);

    const btnRun = document.getElementById("btnRunCode");
    btnRun.disabled = true;
    btnRun.innerHTML = `⏳ Running...`;

    // Reset results state
    setResultStatus("running", "Compiling & executing in memory with Roslyn...", "...");

    try {
        const res = await fetch("/api/evaluate", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({
                topicId: currentTopic.id,
                code: userCode
            })
        });

        const data = await res.json();
        handleEvaluationResult(data, userCode);
    } catch (err) {
        setResultStatus("error", `Network or server error: ${err.message}`, 0);
    } finally {
        btnRun.disabled = false;
        btnRun.innerHTML = `▶ Run & Test <kbd>Ctrl+Enter</kbd>`;
    }
}

function handleEvaluationResult(data, userCode) {
    const timeMs = data.executionTimeMs || 0;

    // 1. Check Compilation Errors
    if (!data.compiledSuccessfully) {
        setResultStatus("error", data.message, timeMs);
        showDiagnostics(data.diagnostics);
        hideRuntimeError();
        hideOutputComparison();
        return;
    }

    hideDiagnostics();

    // 2. Check Runtime Exception
    if (data.runtimeError) {
        setResultStatus("error", data.message, timeMs);
        showRuntimeError(data.runtimeError);
        hideOutputComparison();
        return;
    }

    hideRuntimeError();

    // 3. Execution comparison
    if (data.success) {
        setResultStatus("success", data.message, timeMs);
        markTopicCompleted(currentTopic.id);
    } else {
        setResultStatus("warning", data.message, timeMs);
    }

    showOutputComparison(data.userOutput, data.expectedOutput);
}

function setResultStatus(type, message, timeMs) {
    const icon = document.getElementById("statusIcon");
    const msg = document.getElementById("statusMessage");
    const time = document.getElementById("executionTime");

    time.textContent = `${timeMs} ms`;
    msg.textContent = message;

    if (type === "success") {
        icon.textContent = "✅";
        msg.style.color = "var(--accent-green)";
    } else if (type === "error") {
        icon.textContent = "❌";
        msg.style.color = "var(--accent-red)";
    } else if (type === "warning") {
        icon.textContent = "⚠️";
        msg.style.color = "var(--accent-amber)";
    } else if (type === "running") {
        icon.textContent = "⏳";
        msg.style.color = "var(--accent-purple-light)";
    } else {
        icon.textContent = "⚪";
        msg.style.color = "var(--text-secondary)";
    }
}

function resetResultsUI() {
    setResultStatus("ready", "Ready to run. Write your method and click Run & Test.", 0);
    hideDiagnostics();
    hideRuntimeError();
    hideOutputComparison();
}

function showDiagnostics(diagnostics) {
    const card = document.getElementById("diagnosticsCard");
    const list = document.getElementById("diagnosticsList");
    list.innerHTML = "";

    if (!diagnostics || diagnostics.length === 0) {
        card.classList.add("hidden");
        return;
    }

    card.classList.remove("hidden");
    diagnostics.forEach(d => {
        const li = document.createElement("li");
        li.textContent = `Line ${d.line}, Col ${d.column} [${d.id}]: ${d.message}`;
        li.title = "Click to jump to line in editor";
        li.onclick = () => {
            if (editor) {
                editor.revealLineInCenter(d.line);
                editor.setPosition({ lineNumber: d.line, column: d.column });
                editor.focus();
            }
        };
        list.appendChild(li);
    });
}

function hideDiagnostics() {
    document.getElementById("diagnosticsCard").classList.add("hidden");
}

function showRuntimeError(errorText) {
    const card = document.getElementById("runtimeErrorCard");
    const content = document.getElementById("runtimeErrorContent");
    content.textContent = errorText;
    card.classList.remove("hidden");
}

function hideRuntimeError() {
    document.getElementById("runtimeErrorCard").classList.add("hidden");
}

function showOutputComparison(userOutput, expectedOutput) {
    const card = document.getElementById("outputComparisonCard");
    card.classList.remove("hidden");

    const userCount = Array.isArray(userOutput) ? userOutput.length : (userOutput != null ? 1 : 0);
    const expectedCount = Array.isArray(expectedOutput) ? expectedOutput.length : (expectedOutput != null ? 1 : 0);

    document.getElementById("userCount").textContent = userCount;
    document.getElementById("expectedCount").textContent = expectedCount;

    // Render individual and split tables
    renderOutputToContainer(userOutput, "userTableContainer");
    renderOutputToContainer(expectedOutput, "expectedTableContainer");
    renderOutputToContainer(userOutput, "splitUserTableContainer");
    renderOutputToContainer(expectedOutput, "splitExpectedTableContainer");
}

function hideOutputComparison() {
    document.getElementById("outputComparisonCard").classList.add("hidden");
}

function renderOutputToContainer(data, containerId) {
    const container = document.getElementById(containerId);
    if (!container) return;
    container.innerHTML = "";

    if (data === null || data === undefined) {
        container.innerHTML = `<div class="empty-state">No items returned (null).</div>`;
        return;
    }

    // Scalar result (e.g. decimal, number, string)
    if (typeof data !== "object") {
        container.innerHTML = `<div style="padding: 12px;"><span class="scalar-result">${data}</span></div>`;
        return;
    }

    // Array / Collection
    if (Array.isArray(data)) {
        if (data.length === 0) {
            container.innerHTML = `<div class="empty-state">Empty sequence (0 items).</div>`;
            return;
        }

        // Check if array of primitives
        if (typeof data[0] !== "object" || data[0] === null) {
            const table = document.createElement("table");
            table.className = "data-table";
            table.innerHTML = `<thead><tr><th>Index</th><th>Value</th></tr></thead><tbody></tbody>`;
            const tbody = table.querySelector("tbody");
            data.forEach((val, idx) => {
                const tr = document.createElement("tr");
                tr.innerHTML = `<td>${idx}</td><td>${val}</td>`;
                tbody.appendChild(tr);
            });
            container.appendChild(table);
            return;
        }

        // Array of objects
        const columns = Object.keys(data[0]);
        const table = document.createElement("table");
        table.className = "data-table";

        let theadHtml = "<thead><tr>";
        columns.forEach(col => { theadHtml += `<th>${col}</th>`; });
        theadHtml += "</tr></thead>";

        let tbodyHtml = "<tbody>";
        data.forEach(item => {
            tbodyHtml += "<tr>";
            columns.forEach(col => {
                const val = item ? item[col] : "";
                tbodyHtml += `<td>${formatCellValue(val)}</td>`;
            });
            tbodyHtml += "</tr>";
        });
        tbodyHtml += "</tbody>";

        table.innerHTML = theadHtml + tbodyHtml;
        container.appendChild(table);
        return;
    }

    // Single object
    const table = document.createElement("table");
    table.className = "data-table";
    let tbodyHtml = "<tbody>";
    for (const [key, val] of Object.entries(data)) {
        tbodyHtml += `<tr><th>${key}</th><td>${formatCellValue(val)}</td></tr>`;
    }
    tbodyHtml += "</tbody>";
    table.innerHTML = tbodyHtml;
    container.appendChild(table);
}

function formatCellValue(val) {
    if (val === null || val === undefined) return `<span style="color:var(--text-muted)">null</span>`;
    if (typeof val === "boolean") return val ? "true" : "false";
    if (typeof val === "object") return JSON.stringify(val);
    return val.toString();
}

// -------------------------------------------------------------------------------------------------
// Models and Seed Data Explorer
// -------------------------------------------------------------------------------------------------
async function loadModelsAndData() {
    try {
        const [modelsRes, seedRes] = await Promise.all([
            fetch("/api/models"),
            fetch("/api/seed-data")
        ]);

        const models = await modelsRes.json();
        seedDataCache = await seedRes.json();

        // Render models schema
        const modelsContainer = document.getElementById("modelsContainer");
        modelsContainer.innerHTML = "";
        models.forEach(m => {
            const card = document.createElement("div");
            card.className = "model-card";
            let fieldsHtml = "";
            m.fields.forEach(f => {
                fieldsHtml += `<div class="field-item"><span class="field-name">${f.name}:</span> <span class="field-type">${f.type}</span></div>`;
            });
            card.innerHTML = `
                <h4>class ${m.name}</h4>
                <p style="font-size: 0.8rem; color: var(--text-secondary);">${m.description}</p>
                <div class="model-fields">${fieldsHtml}</div>
            `;
            modelsContainer.appendChild(card);
        });

        // Initial seed table render
        renderSeedTable();
    } catch (err) {
        console.error("Failed to load models/seed data:", err);
    }
}

function renderSeedTable() {
    if (!seedDataCache) return;
    const select = document.getElementById("seedTableSelect");
    const tableName = select.value;
    const data = seedDataCache[tableName] || [];
    renderOutputToContainer(data, "seedTableContainer");
}

// -------------------------------------------------------------------------------------------------
// UI Event Listeners
// -------------------------------------------------------------------------------------------------
function setupEventListeners() {
    // Topic dropdown change
    document.getElementById("topicDropdown").addEventListener("change", (e) => {
        selectTopic(e.target.value);
    });

    // Prev / Next Topic
    document.getElementById("btnPrevTopic").addEventListener("click", () => {
        navigateTopic(-1);
    });

    document.getElementById("btnNextTopic").addEventListener("click", () => {
        navigateTopic(1);
    });

    // Run Code
    document.getElementById("btnRunCode").addEventListener("click", runCode);

    // Reset Code
    document.getElementById("btnResetCode").addEventListener("click", () => {
        if (!currentTopic || !editor) return;
        if (confirm("Reset editor back to initial starter code?")) {
            editor.setValue(currentTopic.starterCode);
            triggerAutoSave(currentTopic.id, currentTopic.starterCode);
        }
    });

    // Show Solution
    document.getElementById("btnShowSolution").addEventListener("click", () => {
        if (!currentTopic || !editor) return;
        if (confirm("Do you want to insert the reference solution into the editor?")) {
            editor.setValue(currentTopic.solutionCode);
            triggerAutoSave(currentTopic.id, currentTopic.solutionCode);
        }
    });

    // Reveal Hint
    document.getElementById("btnGetHint").addEventListener("click", () => {
        const hints = getActiveHints();
        if (revealedHintIndex < hints.length) {
            revealedHintIndex++;
            updateHintsUI();
        }
    });

    // Seed Table Select
    document.getElementById("seedTableSelect").addEventListener("change", renderSeedTable);

    // Export / Import Progress JSON
    document.getElementById("btnExportProgress").addEventListener("click", exportProgressFile);
    document.getElementById("btnToggleComplete").addEventListener("click", toggleTopicCompleted);

    document.getElementById("btnImportProgress").addEventListener("click", () => {
        document.getElementById("importProgressFile").click();
    });

    document.getElementById("importProgressFile").addEventListener("change", async (e) => {
        const file = e.target.files && e.target.files[0];
        if (file) {
            await importProgressFile(file);
            e.target.value = "";
        }
    });

    // Comparison tabs
    document.querySelectorAll(".comp-tab").forEach(tab => {
        tab.addEventListener("click", (e) => {
            document.querySelectorAll(".comp-tab").forEach(t => t.classList.remove("active"));
            document.querySelectorAll(".comp-view").forEach(v => v.classList.remove("active"));

            tab.classList.add("active");
            const targetId = tab.getAttribute("data-comp");
            if (targetId === "userOutput") document.getElementById("userOutputView").classList.add("active");
            if (targetId === "expectedOutput") document.getElementById("expectedOutputView").classList.add("active");
            if (targetId === "splitView") document.getElementById("splitView").classList.add("active");
        });
    });
}

function getActiveHints() {
    if (!currentTopic) return [];
    if (currentLang === "thanglish" && Array.isArray(currentTopic.hintsThanglish) && currentTopic.hintsThanglish.length > 0) {
        return currentTopic.hintsThanglish;
    }
    return currentTopic.hints || [];
}

function renderTopicLanguageContent() {
    if (!currentTopic) return;

    const isThanglish = currentLang === "thanglish";
    const summary = (isThanglish && currentTopic.summaryThanglish) ? currentTopic.summaryThanglish : currentTopic.summary;
    const theory = (isThanglish && currentTopic.theoryMarkdownThanglish) ? currentTopic.theoryMarkdownThanglish : currentTopic.theoryMarkdown;
    const problem = (isThanglish && currentTopic.problemMarkdownThanglish) ? currentTopic.problemMarkdownThanglish : currentTopic.problemMarkdown;

    document.getElementById("topicSummary").textContent = summary || "";
    document.getElementById("topicTheory").innerHTML = marked.parse(theory || "");
    document.getElementById("topicProblem").innerHTML = marked.parse(problem || "");

    updateHintsUI();
}

function updateHintsUI() {
    const hints = getActiveHints();
    const total = hints.length;
    document.getElementById("hintCount").textContent = `${revealedHintIndex}/${total}`;

    const container = document.getElementById("hintsContainer");
    container.innerHTML = "";

    for (let i = 0; i < revealedHintIndex && i < total; i++) {
        const box = document.createElement("div");
        box.className = "hint-box";
        const hintHtml = typeof marked.parseInline === "function" ? marked.parseInline(hints[i]) : hints[i];
        box.innerHTML = `<strong>Hint ${i + 1}:</strong> ${hintHtml}`;
        container.appendChild(box);
    }
}

function initLanguage() {
    const select = document.getElementById("langSelect");
    if (!select) return;

    select.value = currentLang === "thanglish" ? "thanglish" : "en";

    select.addEventListener("change", (e) => {
        currentLang = e.target.value === "thanglish" ? "thanglish" : "en";
        localStorage.setItem("linq_mastery_lang", currentLang);
        renderTopicLanguageContent();
    });
}

function navigateTopic(direction) {
    if (!currentTopic || allTopics.length === 0) return;
    const currentIndex = allTopics.findIndex(t => t.id === currentTopic.id);
    const nextIndex = currentIndex + direction;

    if (nextIndex >= 0 && nextIndex < allTopics.length) {
        selectTopic(allTopics[nextIndex].id);
    }
}

// -------------------------------------------------------------------------------------------------
// Tabs & Resizer & Theme Helpers
// -------------------------------------------------------------------------------------------------
function initTabs() {
    document.querySelectorAll(".nav-tab").forEach(btn => {
        btn.addEventListener("click", () => {
            document.querySelectorAll(".nav-tab").forEach(b => b.classList.remove("active"));
            document.querySelectorAll(".tab-pane").forEach(p => p.classList.remove("active"));

            btn.classList.add("active");
            const tabId = btn.getAttribute("data-tab");
            document.getElementById(tabId).classList.add("active");
        });
    });
}

function updateThemeButton(theme) {
    const icon = document.getElementById("themeToggleIcon");
    const text = document.getElementById("themeToggleText");
    const btn = document.getElementById("themeToggle");
    if (!icon || !text || !btn) return;

    if (theme === "dark") {
        icon.textContent = "☀️";
        text.textContent = "Light";
        btn.title = "Switch to Light theme";
    } else {
        icon.textContent = "🌙";
        text.textContent = "Dark";
        btn.title = "Switch to Dark theme";
    }
}

function initTheme() {
    const savedTheme = localStorage.getItem("linq_mastery_theme") || "dark";
    document.documentElement.setAttribute("data-theme", savedTheme);
    updateThemeButton(savedTheme);

    document.getElementById("themeToggle").addEventListener("click", () => {
        const current = document.documentElement.getAttribute("data-theme");
        const next = current === "dark" ? "light" : "dark";
        document.documentElement.setAttribute("data-theme", next);
        localStorage.setItem("linq_mastery_theme", next);
        updateThemeButton(next);

        if (editor) {
            monaco.editor.setTheme(next === "dark" ? "vs-dark" : "vs");
        }
    });
}

function initResizer() {
    const resizer = document.getElementById("resizer");
    const leftPanel = document.getElementById("instructionsPanel");

    let isDragging = false;

    resizer.addEventListener("mousedown", (e) => {
        isDragging = true;
        resizer.classList.add("dragging");
        document.body.style.cursor = "col-resize";
        document.body.style.userSelect = "none";
    });

    document.addEventListener("mousemove", (e) => {
        if (!isDragging) return;
        const totalWidth = document.body.clientWidth;
        const newWidth = (e.clientX / totalWidth) * 100;
        if (newWidth > 20 && newWidth < 80) {
            leftPanel.style.width = `${newWidth}%`;
        }
    });

    document.addEventListener("mouseup", () => {
        if (isDragging) {
            isDragging = false;
            resizer.classList.remove("dragging");
            document.body.style.cursor = "default";
            document.body.style.userSelect = "auto";
        }
    });
}
