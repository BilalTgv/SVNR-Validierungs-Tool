// Echtzeit-Validierung für das SVNR-Formular.
// Bei jeder Eingabe werden die Formulardaten (kurz verzögert) an /Home/Live geschickt.
// Die eigentliche Prüflogik liegt nur auf dem Server (SvnrValidator) – hier wird nur angezeigt.
(function () {
    "use strict";

    const formular = document.getElementById("svnr-formular");
    if (!formular) {
        return;
    }

    const svnrFeld = document.getElementById("Svnr");
    const datumFeld = document.getElementById("Geburtsdatum");
    const schritte = document.querySelectorAll("#live-schritte .pruefschritt");
    const gesamt = document.getElementById("live-gesamt");
    const liveUrl = "/Home/Live";

    let zeitgeber = null;
    let laufendeAnfrage = null;

    // Felder, in die der Benutzer seit dem Laden der Seite getippt hat.
    const bearbeiteteFelder = new Set();

    // Setzt die Bootstrap-Klassen und den Hinweistext unter einem Eingabefeld.
    function feldAnzeigen(feld, status, meldung) {
        const hinweis = document.querySelector(`[data-live-hinweis="${feld.id.toLowerCase()}"]`);
        const serverFehler = feld.parentElement.querySelector(".invalid-feedback");

        // Eine Fehlermeldung vom Server bleibt stehen, bis der Benutzer das Feld ändert.
        if (!bearbeiteteFelder.has(feld) && serverFehler && serverFehler.textContent.trim() !== "") {
            return;
        }

        feld.classList.toggle("is-valid", status === "ok");
        feld.classList.toggle("is-invalid", status === "fehler");
        feld.setAttribute("aria-invalid", status === "fehler" ? "true" : "false");

        hinweis.textContent = meldung;
        hinweis.classList.toggle("text-danger", status === "fehler");
        hinweis.classList.toggle("text-success", status === "ok");

        // Alte Fehlermeldung vom Server ausblenden, sobald live geprüft wird.
        if (serverFehler) {
            serverFehler.textContent = "";
        }
    }

    function ergebnisAnzeigen(daten) {
        feldAnzeigen(svnrFeld, daten.svnrStatus, daten.svnrMeldung);
        feldAnzeigen(datumFeld, daten.geburtsdatumStatus, daten.geburtsdatumMeldung);

        daten.schritte.forEach((schritt, index) => {
            const element = schritte[index];
            element.dataset.status = schritt.status;
            element.querySelector(".pruefschritt-meldung").textContent = schritt.meldung;
        });

        const alleBestanden = daten.schritte.every(s => s.status === "bestanden");
        const einerFehlgeschlagen = daten.schritte.some(s => s.status === "fehlgeschlagen");

        gesamt.classList.remove("alert-secondary", "alert-success", "alert-danger");
        if (alleBestanden) {
            gesamt.classList.add("alert-success");
            gesamt.textContent = "✓ Die SVNR ist gültig. Jetzt speichern, um den QR-Code zu erzeugen.";
        } else if (einerFehlgeschlagen || daten.svnrStatus === "fehler" || daten.geburtsdatumStatus === "fehler") {
            gesamt.classList.add("alert-danger");
            gesamt.textContent = "✗ Die Eingabe ist ungültig.";
        } else {
            gesamt.classList.add("alert-secondary");
            gesamt.textContent = "Noch keine vollständige Eingabe.";
        }
    }

    async function pruefen() {
        // Eine noch laufende, ältere Anfrage abbrechen.
        if (laufendeAnfrage) {
            laufendeAnfrage.abort();
        }
        laufendeAnfrage = new AbortController();

        try {
            // FormData enthält auch das Anti-Forgery-Token des Formulars.
            const antwort = await fetch(liveUrl, {
                method: "POST",
                body: new FormData(formular),
                signal: laufendeAnfrage.signal
            });

            if (antwort.ok) {
                ergebnisAnzeigen(await antwort.json());
            }
        } catch (fehler) {
            if (fehler.name !== "AbortError") {
                console.error("Live-Validierung fehlgeschlagen:", fehler);
            }
        }
    }

    // Kurz warten, bis der Benutzer eine Tipppause macht (Debounce).
    function verzoegertPruefen() {
        clearTimeout(zeitgeber);
        zeitgeber = setTimeout(pruefen, 250);
    }

    // Beim Tippen des Geburtsdatums die Punkte automatisch ergänzen (01 → 01. → 01.01.)
    // Beim Löschen wird nichts ergänzt, damit man Punkte auch entfernen kann.
    datumFeld.addEventListener("input", (ereignis) => {
        if (!ereignis.inputType || !ereignis.inputType.startsWith("insert")) {
            return;
        }

        const wert = datumFeld.value;

        if (/^\d{2}$|^\d{2}\.\d{2}$/.test(wert)) {
            datumFeld.value = wert + ".";
        } else if (/^\d{3,8}$/.test(wert)) {
            // Nur Ziffern eingegeben/eingefügt, z. B. "01011980" → "01.01.1980"
            const teile = [wert.slice(0, 2), wert.slice(2, 4), wert.slice(4)].filter(t => t.length > 0);
            datumFeld.value = teile.join(".") + (wert.length === 4 ? "." : "");
        }
    });

    [svnrFeld, datumFeld].forEach(feld => {
        feld.addEventListener("input", () => {
            bearbeiteteFelder.add(feld);
            verzoegertPruefen();
        });
    });

    // Falls das Formular mit Werten neu geladen wurde (z. B. nach einem Fehler), sofort prüfen.
    if (svnrFeld.value || datumFeld.value) {
        pruefen();
    }
})();
