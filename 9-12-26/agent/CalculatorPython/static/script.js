const expressionElement = document.querySelector("#expression");
const resultElement = document.querySelector("#result");
const keys = document.querySelector(".keys");

let expression = "";
let justCalculated = false;

function formatExpression(value) {
  return value.replaceAll("*", " × ").replaceAll("/", " ÷ ").replaceAll("+", " + ").replaceAll("-", " − ");
}

function appendValue(value) {
  if (justCalculated && /[0-9.]/.test(value)) expression = "";
  justCalculated = false;

  if (/[+\-*/]/.test(value)) {
    if (!expression) return;
    if (/[+\-*/]$/.test(expression)) expression = expression.slice(0, -1) + value;
    else expression += value;
  } else if (value === ".") {
    const current = expression.split(/[+\-*/]/).at(-1);
    if (!current.includes(".")) expression += expression && /[+\-*/]$/.test(expression) ? "0." : ".";
  } else {
    expression += value;
  }

  expressionElement.textContent = formatExpression(expression);
  if (!expression) resultElement.textContent = "0";
}

async function calculate() {
  if (!expression) return;
  const finalExpression = expression.replace(/[+\-*/]$/, "");

  try {
    const response = await fetch("/calculate", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ expression: finalExpression })
    });
    const data = await response.json();
    if (!response.ok) throw new Error(data.error);

    resultElement.textContent = data.result;
    expressionElement.textContent = `${formatExpression(finalExpression)} =`;
    expression = data.result;
    justCalculated = true;
  } catch (error) {
    resultElement.textContent = error.message || "Error";
    expression = "";
    justCalculated = true;
  }
}

function clear() {
  expression = "";
  justCalculated = false;
  expressionElement.textContent = "";
  resultElement.textContent = "0";
}

function deleteLast() {
  if (justCalculated) return clear();
  expression = expression.slice(0, -1);
  expressionElement.textContent = formatExpression(expression);
  if (!expression) resultElement.textContent = "0";
}

async function applyPercent() {
  if (!expression) return;
  await calculate();
  if (resultElement.textContent !== "Error") {
    expression = String(Number(expression) / 100);
    resultElement.textContent = expression;
  }
}

keys.addEventListener("click", (event) => {
  const button = event.target.closest("button");
  if (!button) return;
  if (button.dataset.value) appendValue(button.dataset.value);
  else if (button.dataset.action === "clear") clear();
  else if (button.dataset.action === "delete") deleteLast();
  else if (button.dataset.action === "percent") applyPercent();
  else if (button.dataset.action === "equals") calculate();
});

document.addEventListener("keydown", (event) => {
  if (/^[0-9+\-*/.]$/.test(event.key)) appendValue(event.key);
  else if (event.key === "Enter" || event.key === "=") {
    event.preventDefault();
    calculate();
  } else if (event.key === "Backspace") deleteLast();
  else if (event.key === "Escape") clear();
  else if (event.key === "%") applyPercent();
});
