let proveraUToku = false;

async function proveriSlobodnaMesta() {
    const polja = document.querySelectorAll("[data-slobodno]");
    if (polja.length === 0 || document.hidden || proveraUToku) return;

    proveraUToku = true;
    try {
        const odgovor = await fetch("/api/utakmice/v1/slobodno", {
            cache: "no-store",
            signal: AbortSignal.timeout(4000)
        });
        if (odgovor.status === 401 || odgovor.redirected) {
            location.href = "/prijava";
            return;
        }
        if (!odgovor.ok) return;

        const utakmice = await odgovor.json();
        for (const u of utakmice) {
            const polje = document.querySelector(`[data-slobodno="${u.id}"]`);
            if (!polje) continue;
            polje.textContent = u.slobodno > 0
                ? `Slobodno: ${u.slobodno} / ${polje.dataset.ukupno}`
                : "Nema slobodnih mesta";
        }
    } catch {
    } finally {
        proveraUToku = false;
    }
}

setInterval(proveriSlobodnaMesta, 5000);
