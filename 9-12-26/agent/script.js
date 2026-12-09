const expressionElement = document.querySelector("#expression");
const resultElement = document.querySelector("#result");
const keys = document.querySelector(".keys");

let expression = "";
let justCalculated = false;

function formatExpression(value) {
  return value
    .replaceAll("*", " × ")
    .replaceAll("/", " ÷ ")
    .replaceAll("+", " + ")
    .replaceAll("-", " − ");
}

function updateDisplay() {
  expressionElement.textContent = formatExpression(expression);
  if (!expression) {
    resultElement.textContent = "0";
  }
}

function appendValue(value) {
  if (justCalculated && /[0-9.]/.test(value)) {
    expression = "";
  }
  justCalculated = false;

  if (/[+\-*/]/.test(value)) {
    if (!expression) return;
    if (/[+\-*/]$/.test(expression)) {
      expression = expression.slice(0, -1) + value;
    } else {
      expression += value;
    }
  } else if (value === ".") {
    const parts = expression.split(/[+\-*/]/);
    if (!parts.at(-1).includes(".")) {
      expression += expression && /[+\-*/]$/.test(expression) ? "0." : ".";
    }
  } else {
    expression += value;
  }

  updateDisplay();
}

function calculate() {
  if (!expression) return;

  const finalExpression = expression.replace(/[+\-*/]$/, "");
  if (!finalExpression) return;

  try {
    if (!/^[0-9+\-*/.]+$/.test(finalExpression)) {
      throw new Error("Invalid expression");
    }

    const result = Function(`"use strict"; return (${finalExpression})`)();
    if (!Number.isFinite(result)) throw new Error("Cannot divide by zero");

    const rounded = Math.round((result + Number.EPSILON) * 1e10) / 1e10;
    resultElement.textContent = String(rounded);
    expressionElement.textContent = `${formatExpression(finalExpression)} =`;
    expression = String(rounded);
    justCalculated = true;
  } catch (error) {
    resultElement.textContent = "Error";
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
  if (justCalculated) {
    clear();
    return;
  }
  expression = expression.slice(0, -1);
  updateDisplay();
}

function applyPercent() {
  if (!expression) return;

  try {
    const result = Function(`"use strict"; return (${expression})`)();
    if (!Number.isFinite(result)) throw new Error("Invalid percent");
    const percent = Math.round((result / 100 + Number.EPSILON) * 1e10) / 1e10;
    expression = String(percent);
    resultElement.textContent = expression;
    expressionElement.textContent = "Percent";
    justCalculated = true;
  } catch {
    resultElement.textContent = "Error";
  }
}

keys.addEventListener("click", (event) => {
  const button = event.target.closest("button");
  if (!button) return;

  if (button.dataset.value) {
    appendValue(button.dataset.value);
  } else if (button.dataset.action === "clear") {
    clear();
  } else if (button.dataset.action === "delete") {
    deleteLast();
  } else if (button.dataset.action === "percent") {
    applyPercent();
  } else if (button.dataset.action === "equals") {
    calculate();
  }
});

document.addEventListener("keydown", (event) => {
  if (/^[0-9+\-*/.]$/.test(event.key)) {
    appendValue(event.key);
  } else if (event.key === "Enter" || event.key === "=") {
    event.preventDefault();
    calculate();
  } else if (event.key === "Backspace") {
    deleteLast();
  } else if (event.key === "Escape") {
    clear();
  } else if (event.key === "%") {
    applyPercent();
  }
});
