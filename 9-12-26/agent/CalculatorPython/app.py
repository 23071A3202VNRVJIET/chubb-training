import re
from decimal import Decimal, InvalidOperation

from flask import Flask, render_template, request

app = Flask(__name__)


@app.route("/")
def index():
    return render_template("index.html")


@app.route("/calculate", methods=["POST"])
def calculate():
    data = request.get_json(silent=True) or {}
    expression = str(data.get("expression", ""))

    if not expression or any(character not in "0123456789+-*/." for character in expression):
        return {"error": "Invalid expression"}, 400

    parts = expression.replace("+", " ").replace("-", " ").replace("*", " ").replace("/", " ").split()
    if any(part.count(".") > 1 for part in parts):
        return {"error": "Invalid expression"}, 400

    try:
        result = eval_expression(expression)
        if not result.is_finite():
            return {"error": "Invalid result"}, 400

        result_text = format(result.normalize(), "f")
        if result_text == "-0":
            result_text = "0"
        return {"result": result_text}
    except ZeroDivisionError:
        return {"error": "Cannot divide by zero"}, 400
    except (ArithmeticError, InvalidOperation, ValueError):
        return {"error": "Invalid expression"}, 400


def eval_expression(expression: str) -> Decimal:
    tokens = re.findall(r"\d+(?:\.\d*)?|\.\d+|[+\-*/]", expression)
    if not tokens or tokens[0] in "+-*/" or tokens[-1] in "+-*/":
        raise ValueError
    if "".join(tokens) != expression:
        raise ValueError

    values = []
    low_priority_operators = []
    current = Decimal(tokens[0])

    for index in range(1, len(tokens), 2):
        operator = tokens[index]
        number = Decimal(tokens[index + 1])

        if operator == "*":
            current *= number
        elif operator == "/":
            if number == 0:
                raise ZeroDivisionError
            current /= number
        elif operator in "+-":
            values.append(current)
            low_priority_operators.append(operator)
            current = number

    values.append(current)
    result = values[0]
    for operator, number in zip(low_priority_operators, values[1:]):
        if operator == "+":
            result += number
        elif operator == "-":
            result -= number

    return result


if __name__ == "__main__":
    app.run(debug=True)
