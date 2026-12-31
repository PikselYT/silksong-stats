// Bez JavaScriptu strona pokazuje pasek zdrowia i wartości dla ostatniego poziomu igły.
document.documentElement.classList.add("js");

function wybor(grupa, akcja) {
  const guziki = [...document.querySelectorAll(grupa + " button")];
  guziki.forEach((g, i) => {
    g.addEventListener("click", () => {
      guziki.forEach(x => x.setAttribute("aria-pressed", String(x === g)));
      akcja(g, i);
    });
    g.addEventListener("keydown", e => {
      const krok = { ArrowDown: 1, ArrowRight: 1, ArrowUp: -1, ArrowLeft: -1 }[e.key];
      if (!krok) return;
      e.preventDefault();
      const n = guziki[(i + krok + guziki.length) % guziki.length];
      n.focus(); n.click();
    });
  });
}

const kadr = document.getElementById("wrog");
wybor(".tryby", g => { kadr.src = g.dataset.obraz; kadr.alt = g.dataset.alt; });
document.querySelectorAll(".tryby button").forEach(g => { new Image().src = g.dataset.obraz; });

const wiersze = [...document.querySelectorAll(".karty dd")];
wybor(".igly", (g, poziom) => wiersze.forEach(w =>
  w.querySelectorAll("span").forEach((s, i) => s.classList.toggle("teraz", i === poziom))));

document.querySelectorAll("[data-jezyk]").forEach(a => a.addEventListener("click", () => {
  try { localStorage.setItem("jezyk", a.dataset.jezyk); } catch (e) {}
}));
